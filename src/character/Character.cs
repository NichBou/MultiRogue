using Godot;
using MultiRogue.weapons;
using MultiRogue.weapons.interfaces;
using MultiRogue.weapons.interfaces.automatic;
using Weapon = MultiRogue.weapons.interfaces.Weapon;

namespace MultiRogue.character;

public partial class Character : CharacterBody2D
{
	[Export] public WeaponHolder WeaponHolder { get; set; } = null!;

	private Weapon? _currentWeapon;

	public override void _Process(double delta)
	{
		SetSpriteFlipPosition();
		ProcessInputForWeapon();
	}

	public override void _Ready()
	{
		_currentWeapon = WeaponHolder.SpawnWeapon();
	}

	private void SetSpriteFlipPosition()
	{
		GetNode<AnimatedSprite2D>("AnimatedSprite2D").FlipH = GetGlobalMousePosition().X < GetGlobalPosition().X;
	}
	
	private void ProcessInputForWeapon()
	{
		if (_currentWeapon == null) 
			return;
		
		ProcessPrimaryAttackInput();
	}

	private void ProcessPrimaryAttackInput()
	{
		switch (_currentWeapon)
		{
			case IHasAutomaticPrimaryAttack autoWeapon when Input.IsActionPressed("primary_attack"):
				autoWeapon.PrimaryAttack();
				return;
			
			case IHasPrimaryAttack weapon when Input.IsActionJustPressed("primary_attack"):
				weapon.PrimaryAttack();
				return;
		}
	}
}
