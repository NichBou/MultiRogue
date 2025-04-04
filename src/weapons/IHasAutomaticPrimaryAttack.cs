using Godot;

namespace MultiRogue.weapons;

/// <summary>
/// Interface for weapons with an automatic primary attack (shoot when holding down button)
/// </summary>
public interface IHasAutomaticPrimaryAttack : IHasPrimaryAttack
{
    AutomaticWeaponInfo? AutomaticPrimaryInfo { get; set; }
}