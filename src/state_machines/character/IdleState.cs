using Godot;

namespace MultiRogue.state_machines.character;

public partial class IdleState : StateMachineState
{
    [Export] public StateMachineState RunState { get; set; } = null!;
    [Export] public CharacterData Data { get; set; } = null!;

    public override void OnInit()
    {
        // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
        if (RunState is null)
        {
            GD.PrintErr("Initial State is not set!");
        }
    }

    public override StateMachineState? OnEnter()
    {
        Data.AnimationStateMachine.Travel("idle");
        return null;
    }

    public override StateMachineState? OnProcess(double delta)
    {
        var inputVectorLength = Data.InputComponent.MoveInput.Length();
        return inputVectorLength > 0.1 ? RunState : null;
    }
}