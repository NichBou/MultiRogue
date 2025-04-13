using Godot;

namespace MultiRogue.state_machines;

public abstract partial class StateMachineState : Node2D
{
	public virtual StateMachine StateMachine { get; set; } = null!;
	public virtual StateMachineState DefaultState { get; set; } = null!;
	
	public void Init(StateMachine stateMachine, StateMachineState defaultState)
	{
		StateMachine = stateMachine;
		DefaultState = defaultState;
		
		OnInit();
	}

	public virtual void OnInit() { }
	public virtual StateMachineState? OnEnter() => null;
	public virtual void OnExit() { }

	/// <summary>
	/// Gets called every frame
	/// </summary>
	public virtual StateMachineState? OnProcess(double delta) => null;
	
	/// <summary>
	/// Gets called every physics step
	/// </summary>
	public virtual StateMachineState? OnPhysicsProcess(double delta) => null;
	
	/// <summary>
	/// Gets called every frame, if it has multiplayer authority
	/// </summary>
	public virtual StateMachineState? OnProcessAuthority(double delta) => null;
	
	/// <summary>
	/// Gets called every physics step, if it has multiplayer authority
	/// </summary>
	public virtual StateMachineState? OnProcessPhysicsAuthority(double delta) => null;
	
	/// <summary>
	/// Gets called every frame, if it does not have multiplayer authority
	/// </summary>
	public virtual StateMachineState? OnProcessPuppet(double delta) => null;
	
	/// <summary>
	/// Gets called every physics step, if it does not have multiplayer authority
	/// </summary>
	public virtual StateMachineState? OnProcessPhysicsPuppet(double delta) => null;
}
