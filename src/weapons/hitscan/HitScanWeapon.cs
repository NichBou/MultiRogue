using System.Collections.Generic;
using Godot;

namespace MultiRogue.weapons.hitscan;

public partial class HitScanWeapon : Weapon, IHasPrimaryAttack
{
    [Export]
    public HitScanWeaponInfo? HitScanInfo { get; set; }
    
    [Export]
    public RayCast2D[] Rays { get; set; } = [];
    
    [Export]
    public ShapeCast2D[] Shapes { get; set; } = [];

    public override void _EnterTree()
    {
        base._EnterTree();
        
        if (HitScanInfo == null) 
            GD.PrintErr($"'{nameof(HitScanInfo)}' on object '{Name}' is null");
    }

    public virtual void PrimaryAttack()
    {
        var result = new List<CollisionObject2D>();

        foreach (var ray in Rays)
        {
            CastRay(ray, ref result);
        }

        foreach (var shape in Shapes)
        {
            CastShape(shape, ref result);
        }
    }

    private static void CastRay(RayCast2D ray, ref List<CollisionObject2D> collisions)
    {
        var collider = (CollisionObject2D?)ray.GetCollider();
            
        if (collider == null)
            return;
        
        collisions.Add(collider);
    }

    private void CastShape(ShapeCast2D shape, ref List<CollisionObject2D> collisions)
    {
        if (!HitScanInfo!.ShapeHitsMultipleObjects)
        {
            var collider = (CollisionObject2D?)shape.GetCollider(0);
            
            if (collider == null)
                return;
        
            collisions.Add(collider);
            return;
        }
        
        for (var i = 0; i < shape.GetCollisionCount(); i++)
        {
            collisions.Add((CollisionObject2D)shape.GetCollider(i));
        }
    }
}