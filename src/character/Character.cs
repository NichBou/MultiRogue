using Godot;
using MultiRogue.weapons;
using MultiRogue.weapons.hitscan.modern_pistol;

namespace MultiRogue.character;

public partial class Character : CharacterBody2D
{
    [Export] public WeaponHolder WeaponHolder { get; set; } = null!;

    private Weapon? _currentWeapon;

    public override void _Process(double delta)
    {
        SetSpriteFlipPosition();
    }

    public override void _Ready()
    {
        _currentWeapon = WeaponHolder.SpawnWeapon();
    }

    private void SetSpriteFlipPosition()
    {
        GetNode<AnimatedSprite2D>("AnimatedSprite2D").FlipH = GetGlobalMousePosition().X < GetGlobalPosition().X;
    }

    public override void _Input(InputEvent @event)
    {
        if (!@event.IsAction("Attack") || !@event.IsPressed()) 
            return;

        if (_currentWeapon == null) 
            return;
        
        var result = _currentWeapon.Attack();

        foreach (var collisionObject2D in result)
        {
            GD.Print("HIT " + collisionObject2D.Name);
        }
    }
}