using Godot;

namespace MultiRogue.state_machines;

public abstract partial class StateMachineState : Node2D
{
	protected StateMachine StateMachine { get; private set; } = null!;
	protected MoveInputComponent MoveInput { get; private set; } = null!;
	protected StateMachineState DefaultState { get; private set; } = null!;
	protected CharacterBody2D CharacterBody { get; private set; } = null!;
	protected AnimationTree AnimationTree { get; private set; } = null!;
	protected AnimationNodeStateMachinePlayback AnimationStateMachine { get; private set; } = null!;
	
	public void Init(
		StateMachine stateMachine, 
		MoveInputComponent moveInput, 
		StateMachineState defaultState, 
		CharacterBody2D characterBody,
		AnimationTree animationTree,
		AnimationNodeStateMachinePlayback animStateMachine)
	{
		StateMachine = stateMachine;
		MoveInput = moveInput;
		DefaultState = defaultState;
		CharacterBody = characterBody;
		AnimationTree = animationTree;
		AnimationStateMachine = animStateMachine;
		
		OnInit();
	}

	public virtual void OnInit() { }
	public virtual StateMachineState? OnEnter() => null;
	public virtual void OnExit() { }

	public virtual StateMachineState? OnProcess(double delta) => null;
	public virtual StateMachineState? OnProcessPhysics(double delta) => null;
}
