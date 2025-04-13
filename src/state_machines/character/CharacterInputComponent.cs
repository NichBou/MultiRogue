using Godot;

namespace MultiRogue.state_machines.character;

public partial class CharacterInputComponent : Node2D
{
    private Vector2 _moveInput;

    [Export] public Vector2 MoveInput
    {
        get => IsMultiplayerAuthority() ? GetMoveInput() :  _moveInput;
        set => _moveInput = value;
    }
    
    private static Vector2 GetMoveInput() => Input.GetVector("left", "right", "up", "down");
}