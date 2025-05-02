using System;
using Godot;
using Weapon = MultiRogue.weapons.interfaces.Weapon;

namespace MultiRogue.character;

public partial class WeaponHolder : Node2D
{
    [Export] public PackedScene DefaultWeapon { get; set; } = null!;

    public override void _Process(double delta)
    {
        if (!IsMultiplayerAuthority())
            return;
        
        UpdateRotation();
        UpdateScale();
    }

    private void UpdateRotation()
    {
        var mouseVector = GetGlobalMousePosition() - GlobalPosition;
        
        Rotation = mouseVector.Angle();
    }

    private void UpdateScale()
    {
        var scaleFactor = GetGlobalMousePosition().X > GlobalPosition.X ? 1 : -1;
        
        Scale = new Vector2(Scale.X, Math.Abs(Scale.Y) * scaleFactor);
    }
    
    public Weapon SpawnWeapon()
    {
        var weapon = DefaultWeapon.Instantiate<Weapon>();
        AddChild(weapon);
        return weapon;
    }
}