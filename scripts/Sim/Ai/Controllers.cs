using AntFarmer.Sim.Ai.Strategy;

namespace AntFarmer.Sim.Ai;

public enum ControllerKind
{
    Baseline,
    Rush,
    Economy,
    Turtle,
    Strategist,
}

public static class Controllers
{
    public static ITeamController Create(ControllerKind kind) => kind switch
    {
        ControllerKind.Rush => ScriptedController.Rush(),
        ControllerKind.Economy => ScriptedController.Economy(),
        ControllerKind.Turtle => ScriptedController.Turtle(),
        ControllerKind.Strategist => new StrategistController(),
        _ => ScriptedController.Baseline(),
    };

    public static ITeamController Create(string name) => name switch
    {
        "Rush" => ScriptedController.Rush(),
        "Economy" => ScriptedController.Economy(),
        "Turtle" => ScriptedController.Turtle(),
        "Strategist" => new StrategistController(),
        "Baseline" => ScriptedController.Baseline(),
        _ => throw new System.ArgumentException($"Unknown controller {name}"),
    };
}
