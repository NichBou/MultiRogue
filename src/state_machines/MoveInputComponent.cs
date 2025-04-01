using Godot;

namespace MultiRogue.state_machines;

public abstract partial class MoveInputComponent : Node2D
{
    public abstract Vector2 GetInputVector();
}