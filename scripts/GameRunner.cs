using System;
using System.Collections.Generic;
using System.Linq;
using AntFarmer.Gen;
using AntFarmer.Sim;
using AntFarmer.Sim.Ai;
using AntFarmer.Sim.Ai.Commander;
using AntFarmer.Tools;
using AntFarmer.View;
using Godot;

namespace AntFarmer;

public enum MapSource
{
    File,
    Generated,
}

public enum MapPreset
{
    Open,
    Caves,
    Highlands,
    Contested,
}

/// <summary>
/// Main scene: runs the simulation on a fixed clock and draws it. Everything is on the HUD's toolbar and
/// inspector; the keys are shortcuts: R restarts, Space pauses, F cycles the fog view, L shows the legend,
/// Esc clears the selection, N makes a new generated map, 1-4 pick the preset.
/// </summary>
public partial class GameRunner : Node
{

    [ExportGroup("Map")]
    [Export] public MapSource MapSource { get; set; } = MapSource.File;

    [Export(PropertyHint.File, "*.txt")]
    public string MapPath { get; set; } = "res://maps/arena.txt";

    [Export] public MapPreset MapPreset { get; set; } = MapPreset.Open;

    [Export] public int MapSeed { get; set; } = 1;

    [Export] public bool RepairMap { get; set; } = true;

    [ExportGroup("")]

    [Export] public MapView MapView { get; set; }
    [Export] public AntView AntView { get; set; }
    [Export] public Hud Hud { get; set; }

    // Drawn above the ants: off, Red's view, or Blue's view.
    [Export] public FogView FogView { get; set; }
    private Team? _startFogTeam;
    private bool _startLegend;
    private string _startSelect;
    private float _startZoom;
    [Export] public MapCamera Camera { get; set; }

    [ExportGroup("Match")]
    [Export] public int Seed { get; set; } = 1;

    [Export] public bool RandomizeSeed { get; set; }

    [Export] public float MatchSeconds { get; set; } = 600f;

    [Export] public int StartFood { get; set; } = 10;

    [ExportGroup("Starting ants")]
    [Export] public int StartWorkers { get; set; } = 0;
    [Export] public int StartGeneralists { get; set; } = 4;
    [Export] public int StartSoldiers { get; set; } = 0;
    [Export] public int StartAutonomous { get; set; } = 0;
    [Export] public int StartFlyers { get; set; } = 0;
    [Export] public int StartBreakers { get; set; } = 0;
    [Export] public int StartBombers { get; set; } = 0;
    [ExportGroup("")]

    [Export] public float AntSpeed { get; set; } = 5f;

    // Game seconds per real second.
    [Export(PropertyHint.Range, "0,20,0.25")]
    public float SimSpeed { get; set; } = 1f;

    [ExportGroup("AI")]
    [Export] public ControllerKind RedController { get; set; } = ControllerKind.Commander;
    [Export] public ControllerKind BlueController { get; set; } = ControllerKind.Baseline;

    // Used when a side's controller is Manual.
    [Export] public Stance RedStance { get; set; } = Stance.Expand;
    [Export] public Stance BlueStance { get; set; } = Stance.Expand;

    [Export] public bool LogRoleChanges { get; set; } = true;

    // Keep learning: a Commander keeps the stance weights its side learned in earlier matches (restart, new
    // map), instead of starting from 100. Off by default; also switched from the toolbar.
    [Export] public bool KeepLearning { get; set; }

    [ExportGroup("View")]
    [Export(PropertyHint.Range, "0.5,1,0.01")]
    public float CameraFill { get; set; } = 0.95f;

    public MapData Map { get; private set; }
    public Simulation Sim { get; private set; }

    private double _tickTimer;
    private int _lastFoodRemaining;
    private bool _paused;
    private string _mapName;

    // What the inspector shows: an ant, or with no ant a colony. With an ant, the colony is the ant's.
    private Ant _selectedAnt;
    private Team? _selectedColony;

    // Set from the command line to save one screenshot and quit.
    private string _screenshotPath;
    private float _screenshotAt;
    private bool _screenshotTaken;

    public override void _Ready()
    {
        RenderingServer.SetDefaultClearColor(new Color(0.08f, 0.07f, 0.06f));

        ReadCommandLine();
        ConnectHud();
        Camera.Clicked += OnMapClicked;
        LoadMap();
        StartMatch();
        SetFogTeam(_startFogTeam);
        Hud.ShowLegend = _startLegend;
        FitCameraToMap();
        SelectFromCommandLine();
    }

    private void ConnectHud()
    {
        Hud.PauseToggled += TogglePause;
        Hud.RestartPressed += StartMatch;
        Hud.SpeedChosen += speed => SimSpeed = speed;
        Hud.FogChosen += SetFogTeam;
        Hud.MapChosen += ChooseMap;
        Hud.NewMapPressed += NewMap;
        Hud.FitViewPressed += () => Camera.FitMap();
        Hud.KeepLearningToggled += on => KeepLearning = on;
        Hud.AntPicked += Select;
        Hud.ColonyPicked += SelectColony;
        Hud.SelectionCleared += () => Select(null);
        Hud.FollowToggled += on => Camera.FollowTarget = on ? FollowSelected : null;
        Hud.GoToSelection += GoToSelection;
    }

    // Keeps the HUD and the map's highlights in step with the game.
    public override void _Process(double delta)
    {
        Hud.SimSpeed = SimSpeed;
        Hud.KeepLearning = KeepLearning;
        Hud.Following = Camera.IsFollowing;
        AntView.Hovered = Hud.HoveredAnt;
    }

    private readonly Dictionary<Team, StanceWeights> _learned = new();

    private ITeamController MakeController(Team team, ControllerKind kind)
    {
        if (kind != ControllerKind.Commander)
            return Controllers.Create(kind);

        if (!KeepLearning || !_learned.TryGetValue(team, out var weights))
            _learned[team] = weights = new StanceWeights();
        return new CommanderController { Weights = weights };
    }

    private void StartMatch()
    {
        var settings = new MatchSettings
        {
            Seed = RandomizeSeed ? (int)(Time.GetTicksUsec() % int.MaxValue) : Seed,
            MatchSeconds = MatchSeconds,
            StartFood = StartFood,
            StartAnts = new()
            {
                [AntType.Worker] = StartWorkers,
                [AntType.Generalist] = StartGeneralists,
                [AntType.Soldier] = StartSoldiers,
                [AntType.Autonomous] = StartAutonomous,
                [AntType.Flyer] = StartFlyers,
                [AntType.Breaker] = StartBreakers,
                [AntType.Bomber] = StartBombers,
            },
            AntSpeed = AntSpeed,
        };

        Sim = new Simulation(Map, settings);
        Sim.SetController(Team.Red, MakeController(Team.Red, RedController));
        Sim.SetController(Team.Blue, MakeController(Team.Blue, BlueController));
        if (Sim.Controller(Team.Red) is ManualController redManual)
            redManual.Stance = RedStance;
        if (Sim.Controller(Team.Blue) is ManualController blueManual)
            blueManual.Stance = BlueStance;
        Sim.MatchEnded += OnMatchEnded;
        if (LogRoleChanges)
        {
            Sim.RoleChanged += (sim, ant, reason) => LogRole(sim, ant, $"-> {ant.Order}", reason);
            Sim.AntBuilt += (sim, ant) => LogRole(sim, ant, $"built ({sim.FoodBank[ant.Team]} food left)", null);
            Sim.StanceChanged += (sim, team, stance, reason) =>
                GD.Print($"  t={sim.ElapsedSeconds:0.0}s  {team} stance -> {stance}" + (reason == null ? "" : $"  ({reason})"));
            Sim.BuildQueued += (sim, team, type, reason) =>
                GD.Print($"  t={sim.ElapsedSeconds:0.0}s  {team} queued a {type.ToString().ToLower()}" +
                         (reason == null ? "" : $"  ({reason})"));
        }
        _tickTimer = 0;
        _lastFoodRemaining = Sim.FoodRemaining;
        _paused = false;

        MapView.DefendLeash = Sim.DefendLeash;
        MapView.SetMap(Map, Sim.Food);
        AntView.SetSimulation(Sim);
        AntView.TickBlend = 1f;
        FogView.SetSimulation(Sim);
        Hud.SetSimulation(Sim);
        Hud.Paused = false;
        Hud.MapName = _mapName;
        Select(null);

        GD.Print($"Match started: seed {settings.Seed}, {settings.TicksPerSecond} ticks/s, " +
                 $"{settings.MatchSeconds}s limit, nest HP {settings.NestHp}, " +
                 $"{settings.StartFood} food + {string.Join(", ", settings.StartAnts.Where(p => p.Value > 0).Select(p => $"{p.Value} {p.Key.ToString().ToLower()}"))} per side, piles of {Sim.PileSize} regrowing after {Sim.RegrowSeconds:0.0}s (up to {Sim.RegrowSeconds * settings.NearNestRegrowFactor:0.0}s near a nest), defender area {Sim.DefendLeash:0.0} cells. " +
                 $"Red: {Sim.Controller(Team.Red).Name}, Blue: {Sim.Controller(Team.Blue).Name}.");
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Sim == null || Sim.IsOver || _paused)
            return;

        // Leftover time carries over, so the tick rate stays exact on average.
        double tickLength = 1.0 / Sim.Settings.TicksPerSecond;
        _tickTimer += delta * SimSpeed;
        while (_tickTimer >= tickLength && !Sim.IsOver)
        {
            _tickTimer -= tickLength;
            Sim.Step();

            if (!Sim.IsOver && Sim.Tick % (Sim.Settings.TicksPerSecond * 10) == 0)
                GD.Print($"  t={Sim.ElapsedSeconds:0}s  nest HP red {Sim.NestHp[Team.Red]:0.#} blue {Sim.NestHp[Team.Blue]:0.#}  " +
                         $"ants red {Sim.AliveCount(Team.Red)} blue {Sim.AliveCount(Team.Blue)}  " +
                         $"food red {Sim.FoodBank[Team.Red]} blue {Sim.FoodBank[Team.Blue]}");
        }

        AntView.TickBlend = Sim.IsOver ? 1f : (float)(_tickTimer / tickLength);

        if (_screenshotPath != null && !_screenshotTaken && (Sim.ElapsedSeconds >= _screenshotAt || Sim.IsOver))
        {
            _screenshotTaken = true;
            SelectFromCommandLine();
            SaveScreenshotAndQuit();
        }

        if (Sim.FoodRemaining != _lastFoodRemaining)
        {
            _lastFoodRemaining = Sim.FoodRemaining;
            MapView.RedrawFood();
        }
    }

    private void SetFogTeam(Team? team)
    {
        FogView.Team = team;
        AntView.FogTeam = team;
        Hud.FogTeam = team;
    }

    private void TogglePause()
    {
        _paused = !_paused;
        Hud.Paused = _paused;
    }

    // Choice 0 is the map file; the others are the generator presets in order.
    private void ChooseMap(int choice)
    {
        if (choice == 0)
        {
            MapSource = MapSource.File;
        }
        else
        {
            MapSource = MapSource.Generated;
            MapPreset = (MapPreset)(choice - 1);
        }

        ReloadMap();
    }

    // The next seed of the current preset, or the first generated map if a map file is playing.
    private void NewMap()
    {
        if (MapSource == MapSource.Generated)
            MapSeed++;
        MapSource = MapSource.Generated;
        ReloadMap();
    }

    // Keyboard shortcuts for the toolbar. Mouse clicks on the map come from the camera.
    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is not InputEventKey { Pressed: true, Echo: false } key)
            return;

        switch (key.Keycode)
        {
            case Key.R:
                StartMatch();
                break;
            case Key.Space:
                TogglePause();
                break;
            case Key.F:
                SetFogTeam(FogView.Team switch { null => Team.Red, Team.Red => Team.Blue, _ => null });
                break;
            case Key.L:
                Hud.ShowLegend = !Hud.ShowLegend;
                break;
            case Key.Escape:
                Select(null);
                break;
            case Key.N:
                NewMap();
                break;
            case >= Key.Key1 and <= Key.Key4:
                ChooseMap((int)(key.Keycode - Key.Key1) + 1);
                break;
        }
    }

    // A click on the map selects the ant under the mouse, or else the colony whose nest it's on, or else nothing.
    // Ants crowd their own nest, so on a nest the click has to land on an ant's body to pick it; elsewhere
    // anything within a cell counts.
    private void OnMapClicked(Vector2 world)
    {
        Vector2 local = MapView.ToLocal(world);
        Team? nest = NestAt(local);
        if (AntAt(local, nest == null ? 1f : 0.45f) is Ant ant)
            Select(ant);
        else if (nest is Team team)
            SelectColony(team);
        else
            Select(null);
    }

    // The living, visible ant nearest this point on the map, within this many cells of its drawn body's edge
    // (measured as for a Soldier-sized ant, so a big Breaker can be clicked anywhere on its body).
    private Ant AntAt(Vector2 local, float within)
    {
        Vector2 grid = local / MapView.TileSize - new Vector2(0.5f, 0.5f);
        Ant nearest = null;
        float best = within;
        foreach (Ant ant in Sim.Ants)
        {
            if (ant.IsDead || (FogView.Team is Team fog && ant.Team != fog && !Sim.Knowledge(fog).IsVisible(ant)))
                continue;

            float extra = Mathf.Max(0f, AntShapes.Size(ant.Type) - AntShapes.Size(AntType.Soldier));
            float distance = AntView.DrawnPosition(ant).DistanceTo(grid) - extra;
            if (distance < best)
            {
                best = distance;
                nearest = ant;
            }
        }

        return nearest;
    }

    // The team whose nest covers this point, counting the cells right around it.
    private Team? NestAt(Vector2 local)
    {
        var cell = (Vector2I)(local / MapView.TileSize).Floor();
        foreach ((Team team, var cells) in Map.Nests)
        {
            if (cells.Any(c => Math.Abs(c.X - cell.X) <= 1 && Math.Abs(c.Y - cell.Y) <= 1))
                return team;
        }

        return null;
    }

    // "select=3" picks ant 3; "select=blue:flyer" picks the first living blue flyer; "select=red" shows the
    // red colony. Tried again at screenshot time, since that ant may not exist at the start. "zoom=3" then
    // zooms in that much on the selection, following it if it's an ant.
    private void SelectFromCommandLine()
    {
        if (_startSelect == null || AntView.Selected is { IsDead: false })
            return;

        bool wantsColony = !int.TryParse(_startSelect, out int id) && !_startSelect.Contains(':');
        if (wantsColony && _selectedColony != null)
            return;

        if (int.TryParse(_startSelect, out id))
        {
            Select(Sim.AntById(id));
        }
        else
        {
            string[] parts = _startSelect.Split(':');
            Team team = Enum.Parse<Team>(parts[0], ignoreCase: true);
            if (parts.Length > 1)
            {
                AntType type = Enum.Parse<AntType>(parts[1], ignoreCase: true);
                Select(Sim.Ants.FirstOrDefault(a => a.Team == team && !a.IsDead && a.Type == type));
            }
            else
            {
                SelectColony(team);
            }
        }

        if (_startZoom > 0f && (_selectedAnt != null || _selectedColony != null))
        {
            Camera.Zoom *= _startZoom;
            _startZoom = 0f;
            GoToSelection();
            if (_selectedAnt != null)
                Camera.FollowTarget = FollowSelected;
        }
    }

    private void Select(Ant ant)
    {
        if (ant == null || ant != _selectedAnt)
            Camera.FollowTarget = null;
        _selectedAnt = ant;
        _selectedColony = ant?.Team;
        ShowSelection();
    }

    private void SelectColony(Team team)
    {
        Camera.FollowTarget = null;
        _selectedAnt = null;
        _selectedColony = team;
        ShowSelection();
    }

    private void ShowSelection()
    {
        AntView.Selected = _selectedAnt;
        AntView.SelectedNest = _selectedAnt == null ? _selectedColony : null;
        Hud.SelectedAnt = _selectedAnt;
        Hud.SelectedColony = _selectedColony;

        // The inspector covers the left of the screen; keep the map and the selection clear of it.
        Camera.LeftInset = _selectedColony == null ? 0f : Hud.InspectorWidth + 20f;
        if (SelectionPosition() is Vector2 position)
            Camera.EnsureVisible(position);
    }

    // Where the selected ant is, or else the selected colony's nest, in world coordinates.
    private Vector2? SelectionPosition()
    {
        if (FollowSelected() is Vector2 antPosition)
            return antPosition;
        if (_selectedColony is not Team team)
            return null;

        var cells = Map.Nests[team];
        Vector2 center = cells.Aggregate(Vector2.Zero, (sum, c) => sum + MapView.GridToWorld(c)) / cells.Count;
        return MapView.ToGlobal(center);
    }

    private Vector2? FollowSelected() =>
        _selectedAnt is { IsDead: false } ant ? AntView.ToGlobal(MapView.GridToWorld(AntView.DrawnPosition(ant))) : null;

    // Centers the selection in the part of the screen the inspector doesn't cover.
    private void GoToSelection()
    {
        if (SelectionPosition() is Vector2 position)
            Camera.CenterOn(position - new Vector2(Camera.LeftInset / 2f / Camera.Zoom.X, 0));
    }

    private void ReloadMap()
    {
        LoadMap();
        StartMatch();
        FitCameraToMap();
    }

    private void LoadMap()
    {
        if (MapSource == MapSource.File)
        {
            Map = MapLoader.LoadFile(MapPath);
            _mapName = MapPath.GetFile().GetBaseName();
        }
        else
        {
            Map = GenerateMap();
        }

        Hud.MapChoice = MapSource == MapSource.File ? 0 : (int)MapPreset + 1;

        PrintMapSummary();
    }

    // Generate, check, and reject: a map that fails the validity check is thrown away and the next seed is tried.
    private MapData GenerateMap()
    {
        (MapData map, int seed) = GeneratedMaps.Generate(MapPreset, MapSeed, RepairMap,
            (rejected, problems) => GD.Print($"Rejected {MapPreset} seed {rejected}: {string.Join("; ", problems)}"));
        MapSeed = seed;
        if (map != null)
        {
            _mapName = $"{MapPreset} {MapSeed}{(RepairMap ? "" : " raw")}";
            return map;
        }

        GD.PrintErr($"No valid {MapPreset} map in {GeneratedMaps.MaxAttempts} seeds; using {MapPath}.");
        _mapName = MapPath.GetFile().GetBaseName();
        return MapLoader.LoadFile(MapPath);
    }

    // Replaces every starting count, for example "generalist:4,flyer:1". Types not listed start at 0.
    private void ReadStartingAnts(string value)
    {
        var counts = value.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(entry => entry.Split(':'))
            .ToDictionary(p => Enum.Parse<AntType>(p[0], ignoreCase: true), p => int.Parse(p[1]));

        StartWorkers = counts.GetValueOrDefault(AntType.Worker);
        StartGeneralists = counts.GetValueOrDefault(AntType.Generalist);
        StartSoldiers = counts.GetValueOrDefault(AntType.Soldier);
        StartAutonomous = counts.GetValueOrDefault(AntType.Autonomous);
        StartFlyers = counts.GetValueOrDefault(AntType.Flyer);
        StartBreakers = counts.GetValueOrDefault(AntType.Breaker);
        StartBombers = counts.GetValueOrDefault(AntType.Bomber);
    }

    // Options after "--": map=Caves:7, raw, seed=12, ants=generalist:4,flyer:1, red=Commander, blue=Turtle,
    // red_stance=assault, fog=red, legend, select=3 (or red, or red:flyer), zoom=3, sim_speed=4, shot=path.png, shot_at=30.
    private void ReadCommandLine()
    {
        foreach (string arg in OS.GetCmdlineUserArgs())
        {
            string[] parts = arg.Split('=', 2);
            string value = parts.Length > 1 ? parts[1] : "";
            switch (parts[0])
            {
                case "map":
                    string[] map = value.Split(':');
                    MapSource = MapSource.Generated;
                    MapPreset = Enum.Parse<MapPreset>(map[0], ignoreCase: true);
                    if (map.Length > 1)
                        MapSeed = int.Parse(map[1]);
                    break;
                case "map_file":
                    MapSource = MapSource.File;
                    MapPath = value;
                    break;
                case "raw":
                    RepairMap = false;
                    break;
                case "seed":
                    Seed = int.Parse(value);
                    RandomizeSeed = false;
                    break;
                case "red":
                    RedController = Enum.Parse<ControllerKind>(value, ignoreCase: true);
                    break;
                case "blue":
                    BlueController = Enum.Parse<ControllerKind>(value, ignoreCase: true);
                    break;
                case "red_stance":
                    RedController = ControllerKind.Manual;
                    RedStance = Enum.Parse<Stance>(value, ignoreCase: true);
                    break;
                case "blue_stance":
                    BlueController = ControllerKind.Manual;
                    BlueStance = Enum.Parse<Stance>(value, ignoreCase: true);
                    break;
                case "ants":
                    ReadStartingAnts(value);
                    break;
                case "fog":
                    _startFogTeam = Enum.Parse<Team>(value, ignoreCase: true);
                    break;
                case "legend":
                    _startLegend = true;
                    break;
                case "keep_learning":
                    KeepLearning = true;
                    break;
                case "select":
                    _startSelect = value;
                    break;
                case "zoom":
                    _startZoom = float.Parse(value, System.Globalization.CultureInfo.InvariantCulture);
                    break;
                case "sim_speed":
                    SimSpeed = float.Parse(value, System.Globalization.CultureInfo.InvariantCulture);
                    break;
                case "shot":
                    _screenshotPath = value;
                    break;
                case "shot_at":
                    _screenshotAt = float.Parse(value, System.Globalization.CultureInfo.InvariantCulture);
                    break;
            }
        }
    }

    private async void SaveScreenshotAndQuit()
    {
        // Wait for the current frame to finish drawing so the image has this tick on it.
        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        Image image = GetViewport().GetTexture().GetImage();
        image.SavePng(_screenshotPath);
        GD.Print($"Saved screenshot to {_screenshotPath}");
        GetTree().Quit();
    }

    private static void LogRole(Simulation sim, Ant ant, string what, string reason)
    {
        string why = reason == null ? "" : $"  ({reason})";
        GD.Print($"  t={sim.ElapsedSeconds:0.0}s  {ant.Team} {ant.Type.ToString().ToLower()} {ant.Id} {what}{why}");
    }

    private void OnMatchEnded(Simulation sim)
    {
        string result = sim.Winner is Team winner ? $"{winner} wins" : "Draw";
        string how = sim.EndReason == MatchEnd.NestDestroyed ? "nest destroyed" : "time up";
        GD.Print($"Match over at t={sim.ElapsedSeconds:0.0}s: {result}, {how} " +
                 $"(nest HP red {sim.NestHp[Team.Red]:0.#}, blue {sim.NestHp[Team.Blue]:0.#}; " +
                 $"ants left red {sim.AliveCount(Team.Red)}, blue {sim.AliveCount(Team.Blue)}; " +
                 $"food red {sim.Deliveries[Team.Red]}, blue {sim.Deliveries[Team.Blue]}; " +
                 $"kills red {sim.Kills[Team.Red]}, blue {sim.Kills[Team.Blue]}; " +
                 $"role changes red {sim.RoleChanges[Team.Red]}, blue {sim.RoleChanges[Team.Blue]}).");

        foreach (Team team in new[] { Team.Red, Team.Blue })
        {
            if (sim.Controller(team) is not CommanderController commander)
                continue;

            foreach (CommanderController.Round e in commander.History)
                GD.Print($"  {team} round {e.Number}: {e.Stance} {e.Start:0}-{e.End:0}s, gain {e.Gain:0.#}, " +
                         $"fitness {e.Fitness:0.00}{(e.Judged ? "" : " (not scored)")}{(e.Note == null ? "" : $", {e.Note}")}");
            GD.Print($"  {team} stance weights: {commander.Weights}");
        }
    }

    // Fit the map between the HUD's top bar and the toolbar.
    private void FitCameraToMap()
    {
        if (Camera == null || Map == null)
            return;

        Camera.ShowMap(new Rect2(MapView.Position, MapView.WorldSize), Hud.BarHeight, Hud.BottomMargin, CameraFill);
    }

    private void PrintMapSummary()
    {
        int rockCells = 0;
        int hillCells = 0;
        for (int y = 0; y < Map.Height; y++)
        {
            for (int x = 0; x < Map.Width; x++)
            {
                if (Map[x, y].Terrain == Terrain.Rock) rockCells++;
                else if (Map[x, y].Height > 0) hillCells++;
            }
        }

        GD.Print($"Loaded {_mapName}: {Map.Width}x{Map.Height}, " +
                 $"{rockCells} rock cells, {hillCells} hill cells, " +
                 $"{Map.Food.Count} food sources, " +
                 $"red nest {Map.Nests[Team.Red].Count} cells, blue nest {Map.Nests[Team.Blue].Count} cells.");
    }
}
