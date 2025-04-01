using Godot;
using MultiRogue.weapons.hitscan.modern_pistol;

namespace MultiRogue;

public partial class Character : CharacterBody2D
{
    public override void _Process(double delta)
    {
        SetSpriteFlipPosition();
    }

    private void SetSpriteFlipPosition()
    {
        GetNode<AnimatedSprite2D>("AnimatedSprite2D").FlipH = GetGlobalMousePosition().X < GetGlobalPosition().X;
    }

    public override void _Input(InputEvent @event)
    {
        if (!@event.IsAction("Attack")) return;
        
        GD.Print("ATTACK");
        
        var result = GetNode<ModernPistol>("WeaponPivot/WeaponHolder/ModernPistol").Attack();

        foreach (var collisionObject2D in result)
        {
            GD.Print("HIT " + collisionObject2D.Name);
        }
    }
}