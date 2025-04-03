using Godot;

namespace MultiRogue.weapons;

/// <summary>
/// Base class for weapons with an automatic primary attack
/// </summary>
public abstract partial class AutomaticPrimaryWeapon : Weapon, IHasAutomaticPrimaryAttack
{
    [Export] public AutomaticWeaponInfo AutomaticPrimaryInfo { get; set; } = null!;
    
    protected ulong LastTimeShot;

    protected AutomaticPrimaryWeapon()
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
        return LastTimeShot + (ulong)AutomaticPrimaryInfo.CooldownInMilliseconds > Time.GetTicksMsec();
    }

    private void ResetCooldown()
    {
        LastTimeShot -= (ulong)AutomaticPrimaryInfo.CooldownInMilliseconds + 1;
    }
}