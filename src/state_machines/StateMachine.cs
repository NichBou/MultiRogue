using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace MultiRogue.state_machines;

public partial class StateMachine : Node2D
{
	[Export] public StateMachineState InitialState { get; set; } = null!;
	[Export] public StateMachineState DefaultState { get; set; } = null!;

	private List<StateMachineState> _states = [];
	private int _currentStateIndex;

	private StateMachineState CurrentState => _states[_currentStateIndex];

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

		_currentStateIndex = GetIndexOfState(InitialState);
		CurrentState.OnEnter();
	}

	public override void _Process(double delta)
	{
		var resultState = CurrentState.OnProcess(delta);
		
		if (IsMultiplayerAuthority())
		{
			resultState = CurrentState.OnProcessAuthority(delta) ?? resultState;
		}
		else
		{
			resultState = CurrentState.OnProcessPuppet(delta) ?? resultState;
		}
		
		CheckStateResult(resultState);
	}

	public override void _PhysicsProcess(double delta)
	{
		var resultState = CurrentState.OnPhysicsProcess(delta);
		
		if (IsMultiplayerAuthority())
		{
			resultState = CurrentState.OnProcessPhysicsAuthority(delta) ?? resultState;
		}
		else
		{
			resultState = CurrentState.OnProcessPhysicsPuppet(delta) ?? resultState;
		}
		
		CheckStateResult(resultState);
	}

	private void CheckStateResult(StateMachineState? result)
	{
		if (result is null)
		{
			return;
		}
		
		TransitionToState(result);
	}

	private int GetIndexOfState(StateMachineState state) => _states.IndexOf(state);
	
	private void TransitionToState(int index)
	{
		CurrentState.OnExit();
		_currentStateIndex = index;
		CurrentState.OnEnter();
	}
	
	private void TransitionToState(StateMachineState state) => TransitionToState(GetIndexOfState(state));

	private void LoadChildrenStates()
	{
		_states = GetChildren().OfType<StateMachineState>().ToList();
		
		_states.ForEach(x => x.Init(this, DefaultState));
	}
}
