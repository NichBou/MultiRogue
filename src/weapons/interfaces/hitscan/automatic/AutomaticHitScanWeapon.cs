using Godot;
using MultiRogue.weapons.interfaces.automatic;

namespace MultiRogue.weapons.interfaces.hitscan.automatic;

public abstract partial class AutomaticHitScanWeapon : HitScanWeapon, IHasAutomaticPrimaryAttack
{
	public abstract override IAutomaticHitScanWeaponInfo? Info { get; }
	IAutomaticWeaponInfo? IHasAutomaticPrimaryAttack.Info => Info;
	
	protected ulong LastTimeShot;

	public override void _EnterTree()
	{
		base._EnterTree();
		CancelCooldown();
	}

	public override void PrimaryAttack()
	{
		ResetCooldown();
		base.PrimaryAttack();
	}

	protected virtual bool HasCooldown()
	{
		var timePassed = Time.GetTicksMsec() - LastTimeShot;
		return timePassed < (ulong)Info!.CooldownInMilliseconds;
	}

	protected virtual void ResetCooldown()
	{
		LastTimeShot = Time.GetTicksMsec();
	}

	private void CancelCooldown()
	{
		LastTimeShot -= (ulong)Info!.CooldownInMilliseconds + 1;
	}
}
