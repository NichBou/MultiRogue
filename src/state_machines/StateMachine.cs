using System;
using System.Linq;
using Godot;

namespace MultiRogue.state_machines;

public partial class StateMachine : Node2D
{
	[Export] public StateMachineState InitialState { get; set; } = null!;
	[Export] public StateMachineState DefaultState { get; set; } = null!;
	[Export] public MoveInputComponent MoveInputComponent { get; set; } = null!;
	[Export] public AnimationTree AnimationTree { get; set; } = null!;
	[Export] public CharacterBody2D CharacterBody { get; set; } = null!;
	
	private StateMachineState _currentState = null!;

	public override void _Ready()
	{
		// ReSharper disable once CondistionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
		if (InitialState is null)
		{
			GD.PrintErr("Initial State is not set!");
			throw new ArgumentNullException(nameof(InitialState));
		}
		
		// ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
		if (DefaultState is null)
		{
			GD.PrintErr("Default State is not set!");
			throw new ArgumentNullException(nameof(DefaultState));
		}

		LoadChildrenStates();
		
		
		_currentState = InitialState;
		_currentState.OnEnter();
	}

	public override void _Process(double delta)
	{
		CheckStateResult(_currentState.OnProcess(delta));
	}

	public override void _PhysicsProcess(double delta)
	{
		CheckStateResult(_currentState.OnProcessPhysics(delta));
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
		_currentState.OnExit();
		_currentState = newState;
		_currentState.OnEnter();
	}

	private void LoadChildrenStates()
	{
		foreach (var state in GetChildren().OfType<StateMachineState>())
		{
			state.Init(
				this, 
				MoveInputComponent, 
				DefaultState, 
				CharacterBody,
				AnimationTree,
				(AnimationNodeStateMachinePlayback)AnimationTree.Get("parameters/playback"));
		}
	}
}
