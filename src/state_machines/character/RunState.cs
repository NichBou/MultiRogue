using Godot;

namespace MultiRogue.state_machines.character;

public partial class RunState : StateMachineState
{
    [Export] public float RunSpeed { get; set; } = 90.0f;
    [Export] public CharacterData Data { get; set; } = null!;
    
    private Vector2 _inputVector;

    public override StateMachineState? OnEnter()
    {
        Data.AnimationStateMachine.Travel("move");
        return null;
    }
    
    public override StateMachineState? OnProcess(double delta)
    {
        _inputVector = Data.InputComponent.MoveInput;

        UpdateAnimationBlendPosition();

        return _inputVector.Length() < 0.1 ? DefaultState : null;
    }

    public override StateMachineState? OnProcessPhysicsAuthority(double delta)
    {
        Data.CharacterBody.Velocity = _inputVector * RunSpeed;
        Data.CharacterBody.MoveAndSlide();

        return null;
    }

    private void UpdateAnimationBlendPosition()
    {
        var mouseVector = GetGlobalMousePosition() - GlobalPosition;
        var blendPosition = mouseVector.Dot(_inputVector);
        
        Data.AnimationTree.Set("parameters/move/blend_position", blendPosition);
    }
}