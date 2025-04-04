using Godot;

namespace MultiRogue.weapons.interfaces;

[GlobalClass]
public partial class WeaponInfo : Resource, IWeaponInfo
{
    [Export] public virtual int BaseDamage { get; set; } = 10;
}