using Godot;

namespace MultiRogue.state_machines.character;

public partial class CharacterMoveInputComponent : MoveInputComponent
{
    public override Vector2 GetInputVector()
    {
        return Input.GetVector("left", "right", "up", "down");
    }
}