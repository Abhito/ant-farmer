using AntFarmer.Sim.Ai.Commander;

namespace AntFarmer.Sim.Ai;

public enum ControllerKind
{
    Baseline,
    Rush,
    Economy,
    Turtle,
    Raider,
    Commander,
    Manual,
}

public static class Controllers
{
    public static ITeamController Create(ControllerKind kind) => Create(kind.ToString());

    public static ITeamController Create(string name) => name switch
    {
        "Rush" => ScriptedController.Rush(),
        "Economy" => ScriptedController.Economy(),
        "Turtle" => ScriptedController.Turtle(),
        "Raider" => ScriptedController.Raider(),
        "Commander" => new CommanderController(),
        "Manual" => new ManualController(),
        "Baseline" => ScriptedController.Baseline(),
        _ => throw new System.ArgumentException($"Unknown controller {name}"),
    };
}
