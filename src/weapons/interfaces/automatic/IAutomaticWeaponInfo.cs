namespace MultiRogue.weapons.interfaces.automatic;

public interface IAutomaticWeaponInfo : IWeaponInfo
{
    int CooldownInMilliseconds { get; }
}