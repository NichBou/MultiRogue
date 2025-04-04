namespace MultiRogue.weapons.interfaces.automatic;

/// <summary>
/// Interface for weapons with an automatic primary attack (shoot when holding down button)
/// </summary>
public interface IHasAutomaticPrimaryAttack : IHasPrimaryAttack
{
    IAutomaticWeaponInfo? Info { get; }
}