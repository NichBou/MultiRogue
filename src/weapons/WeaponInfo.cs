using Godot;

namespace MultiRogue.weapons;

public partial class WeaponInfo : Resource
{
    [Export] public int BaseDamage { get; set; }
}