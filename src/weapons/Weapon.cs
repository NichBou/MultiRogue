using Godot;

namespace MultiRogue.weapons;

public abstract partial class Weapon : Node2D
{
    [Export]
    public WeaponBaseInfo? BaseInfo { get; set; }

    public override void _EnterTree()
    {
        if (BaseInfo == null) 
            GD.PrintErr($"'{nameof(BaseInfo)}' on object '{Name}' is null");
    }
}