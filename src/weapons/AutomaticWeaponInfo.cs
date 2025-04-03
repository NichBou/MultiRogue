using Godot;

namespace MultiRogue.weapons;

[GlobalClass]
public sealed partial class AutomaticWeaponInfo : WeaponInfo
{
    [Export] public int CooldownInMilliseconds { get; set; }
}