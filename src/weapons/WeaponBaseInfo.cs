using Godot;

namespace MultiRogue.weapons;

[GlobalClass]
public sealed partial class WeaponBaseInfo : WeaponInfo
{
    [Export] public int BaseDamage { get; set; }
}