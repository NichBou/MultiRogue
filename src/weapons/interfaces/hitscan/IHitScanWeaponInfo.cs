namespace MultiRogue.weapons.interfaces.hitscan;

public interface IHitScanWeaponInfo : IWeaponInfo
{
    bool ShapeHitsMultipleObjects { get; }
}