using System;
using Godot;

namespace MultiRogue.StateMachines;

public partial class StateMachine : Node2D
{
    [Export] public StateMachineState InitialState { get; set; } = null!;

    private StateMachineState _currentState = null!;

    public override void _Ready()
    {
        // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
        if (InitialState is null)
        {
            GD.PrintErr("Initial State is not set!");
            throw new ArgumentNullException(nameof(InitialState));
        }

        _currentState = InitialState;
        _currentState.Enter();
    }

    public override void _Process(double delta)
    {
        CheckStateResult(_currentState.Process(delta));
    }

    public override void _PhysicsProcess(double delta)
    {
        CheckStateResult(_currentState.Process_Physics(delta));
    }

    private void CheckStateResult(StateMachineState? result)
    {
        if (result is null)
        {
            return;
        }
        
        TransitionToState(result);
    }

    private void TransitionToState(StateMachineState newState)
    {
        _currentState.Exit();
        _currentState = newState;
        _currentState.Enter();
    }
}