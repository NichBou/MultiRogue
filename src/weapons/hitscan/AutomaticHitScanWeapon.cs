using Godot;

namespace MultiRogue.weapons.hitscan;

public partial class AutomaticHitScanWeapon : HitScanWeapon, IHasAutomaticPrimaryAttack
{
    [Export] public AutomaticWeaponInfo AutomaticPrimaryInfo { get; set; } = null!;
    
    protected ulong LastTimeShot;
    
    protected AutomaticHitScanWeapon()
    {
        ResetCooldown();
    }
    
    public override void PrimaryAttack()
    {
        if (CheckCooldown())
        {
            return;
        }
        
        LastTimeShot = Time.GetTicksMsec();
        
        base.PrimaryAttack();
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