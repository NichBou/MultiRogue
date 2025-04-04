using Godot;

namespace MultiRogue.weapons.hitscan;

public partial class AutomaticHitScanWeapon : HitScanWeapon, IHasAutomaticPrimaryAttack
{
    [Export] public AutomaticWeaponInfo? AutomaticPrimaryInfo { get; set; }
    
    protected ulong LastTimeShot;

    public override void _EnterTree()
    {
        base._EnterTree();

        if (AutomaticPrimaryInfo == null) 
            GD.PrintErr($"'{nameof(AutomaticPrimaryInfo)}' on object '{Name}' is null");
        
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
        return LastTimeShot + (ulong)AutomaticPrimaryInfo!.CooldownInMilliseconds > Time.GetTicksMsec();
    }

    private void ResetCooldown()
    {
        LastTimeShot -= (ulong)AutomaticPrimaryInfo!.CooldownInMilliseconds + 1;
    }
}