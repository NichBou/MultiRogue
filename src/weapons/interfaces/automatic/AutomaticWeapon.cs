using Godot;

namespace MultiRogue.weapons.interfaces.automatic;

/// <summary>
/// Base class for weapons with an automatic primary attack
/// </summary>
public abstract partial class AutomaticWeapon : Weapon, IHasAutomaticPrimaryAttack
{
    public abstract override IAutomaticWeaponInfo? Info { get; }
    
    protected ulong LastTimeShot;

    protected AutomaticWeapon()
    {
        ResetCooldown();
    }
    
    public virtual void PrimaryAttack()
    {
        if (CheckCooldown())
        {
            return;
        }
        
        LastTimeShot = Time.GetTicksMsec();
    }

    protected virtual bool CheckCooldown()
    {
        return LastTimeShot + (ulong)Info!.CooldownInMilliseconds > Time.GetTicksMsec();
    }

    private void ResetCooldown()
    {
        LastTimeShot -= (ulong)Info!.CooldownInMilliseconds + 1;
    }
}