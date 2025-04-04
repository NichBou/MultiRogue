using Godot;

namespace MultiRogue.weapons.interfaces.hitscan.automatic;

public abstract partial class AutomaticHitScanWeapon : HitScanWeapon
{
    public abstract override IAutomaticHitScanWeaponInfo? Info { get; }

    protected ulong LastTimeShot;

    public override void _EnterTree()
    {
        base._EnterTree();
        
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
        return LastTimeShot + (ulong)Info!.CooldownInMilliseconds > Time.GetTicksMsec();
    }

    private void ResetCooldown()
    {
        LastTimeShot -= (ulong)Info!.CooldownInMilliseconds + 1;
    }
}