using System.Collections.Generic;
using Godot;

namespace MultiRogue.weapons.hitscan.modern_pistol;

public partial class ModernPistol : AutomaticHitScanWeapon
{
	[Export]
	public Timer LaserTimer { get; set; } = null!;
	
	[Export]
	public PackedScene LaserParticles { get; set; } = null!;
	
	public override void PrimaryAttack()
	{
		SpawnLaserParticles();
		
		base.PrimaryAttack();
	}

	private void SpawnLaserParticles()
	{
		var particles = LaserParticles.Instantiate<Node2D>();
		
		var offsetNode = GetNode<Node2D>("Offset");
		particles.GlobalPosition = offsetNode.GlobalPosition;
		particles.GlobalRotation = offsetNode.GlobalRotation;
		
		GetTree().GetRoot().AddChild(particles);
	}
}
