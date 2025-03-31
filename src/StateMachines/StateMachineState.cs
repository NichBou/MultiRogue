using Godot;

namespace MultiRogue.StateMachines;

public abstract partial class StateMachineState : Node2D
{
	public virtual StateMachineState? Enter() => null;
	public virtual void Exit() { }

	public virtual StateMachineState? Process(double delta) => null;
	public virtual StateMachineState? Process_Physics(double delta) => null;
}
