using System.Collections.Generic;
using Godot;

namespace MultiRogue.weapons.hitscan.modern_pistol;

public partial class ModernPistol : HitScanWeapon
{
    [Export]
    public Timer LaserTimer { get; set; } = null!;
    
    [Export]
    public Line2D LaserLine { get; set; } = null!;

    public override List<CollisionObject2D> Attack()
    {
        ShowLaser();
        
        return base.Attack();
    }

    public override void _Ready()
    {
        LaserTimer.Timeout += HideLaser;
    }

    private void ShowLaser()
    {
        LaserTimer.Start();
        LaserLine.Visible = true;
    }

    private void HideLaser()
    {
        LaserLine.Visible = false;
    }
}
