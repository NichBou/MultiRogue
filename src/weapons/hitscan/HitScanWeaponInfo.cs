using Godot;

namespace MultiRogue.weapons.hitscan;

[GlobalClass]
public partial class HitScanWeaponInfo : WeaponInfo
{
    [Export] public bool ShapeHitsMultipleObjects { get; set; } = true;
}