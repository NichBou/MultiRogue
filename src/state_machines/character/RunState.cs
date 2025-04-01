using Godot;

namespace MultiRogue.state_machines.character;

public partial class RunState : StateMachineState
{
    [Export] public float RunSpeed { get; set; } = 90.0f;
    
    private Vector2 _inputVector;

    public override StateMachineState? OnEnter()
    {
        AnimationStateMachine.Travel("move");
        return null;
    }
    
    public override StateMachineState? OnProcess(double delta)
    {
        _inputVector = MoveInput.GetInputVector();

        UpdateAnimationBlendPosition();

        return _inputVector.Length() < 0.1 ? DefaultState : null;
    }

    public override StateMachineState? OnProcessPhysics(double delta)
    {
        CharacterBody.Velocity = _inputVector * RunSpeed;
        CharacterBody.MoveAndSlide();

        return null;
    }

    private void UpdateAnimationBlendPosition()
    {
        var mouseVector = GetGlobalMousePosition() - GlobalPosition;
        var blendPosition = mouseVector.Dot(_inputVector);
        
        AnimationTree.Set("parameters/move/blend_position", blendPosition);
    }
}