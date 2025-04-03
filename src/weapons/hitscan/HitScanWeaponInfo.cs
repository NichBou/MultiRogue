using Godot;

namespace MultiRogue.weapons.hitscan;

[GlobalClass]
public sealed partial class HitScanWeaponInfo : WeaponInfo
{
    [Export] public bool ShapeHitsMultipleObjects { get; set; } = true;
}