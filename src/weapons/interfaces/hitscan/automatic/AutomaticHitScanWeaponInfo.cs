using Godot;

namespace MultiRogue.weapons.interfaces.hitscan.automatic;

[GlobalClass]
public partial class AutomaticHitScanWeaponInfo : HitScanWeaponInfo, IAutomaticHitScanWeaponInfo
{
    [Export] public virtual int CooldownInMilliseconds { get; set; } = 100;
}