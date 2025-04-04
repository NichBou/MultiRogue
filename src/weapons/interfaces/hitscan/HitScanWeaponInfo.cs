using Godot;

namespace MultiRogue.weapons.interfaces.hitscan;

[GlobalClass]
public partial class HitScanWeaponInfo : WeaponInfo, IHitScanWeaponInfo
{
    [Export] public virtual bool ShapeHitsMultipleObjects { get; set; } = true;
}