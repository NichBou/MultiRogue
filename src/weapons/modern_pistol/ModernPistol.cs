using Godot;
using MultiRogue.weapons.interfaces.hitscan.automatic;

namespace MultiRogue.weapons.modern_pistol;

public partial class ModernPistol : AutomaticHitScanWeapon
{
	[Export]
	public Timer? LaserTimer { get; set; }
	
	[Export]
	public PackedScene? LaserParticles { get; set; }
	
	[Export]
	public AutomaticHitScanWeaponInfo? WeaponInfo { get; set; }
	public override IAutomaticHitScanWeaponInfo? Info => WeaponInfo;

	public override void _EnterTree()
	{
		base._EnterTree();
		
		if (LaserTimer == null) 
			GD.PrintErr($"'{nameof(LaserTimer)}' on object '{Name}' is null");

		if (LaserParticles == null) 
			GD.PrintErr($"'{nameof(LaserParticles)}' on object '{Name}' is null");
	}

	public override void PrimaryAttack()
	{
		if (HasCooldown())
		{
			return;
		}
		
		SpawnLaserParticles();
		base.PrimaryAttack();
	}

	private void SpawnLaserParticles()
	{
		var particles = LaserParticles!.Instantiate<Node2D>();
		
		var offsetNode = GetNode<Node2D>("Offset");
		particles.GlobalPosition = offsetNode.GlobalPosition;
		particles.GlobalRotation = offsetNode.GlobalRotation;
		
		GetTree().GetRoot().AddChild(particles);
	}
}
