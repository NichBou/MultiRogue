using Godot;

namespace MultiRogue.weapons.interfaces.automatic;

[GlobalClass]
public partial class AutomaticWeaponInfo : WeaponInfo, IAutomaticWeaponInfo
{
    [Export] public virtual int CooldownInMilliseconds { get; set; } = 100;
}