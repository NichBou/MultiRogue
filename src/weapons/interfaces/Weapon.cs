using Godot;

namespace MultiRogue.weapons.interfaces;

public abstract partial class Weapon : Node2D
{
    public abstract IWeaponInfo? Info { get; }

    public override void _EnterTree()
    {
        if (Info == null) 
            GD.PrintErr($"'{nameof(Info)}' on object '{Name}' is null");
    }
}