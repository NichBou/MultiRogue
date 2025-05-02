using System;
using Godot;
using MultiRogue.weapons.interfaces;
using MultiRogue.weapons.interfaces.automatic;
using Weapon = MultiRogue.weapons.interfaces.Weapon;

namespace MultiRogue.character;

public partial class PlayerCharacter : CharacterBody2D
{
	[Export] public WeaponHolder WeaponHolder { get; set; } = null!;

	private Weapon? _currentWeapon;
	
	public override void _Process(double delta)
	{
		if (!IsMultiplayerAuthority())
		{
			return;
		}

		SetCameraTarget();
		SetSpriteFlipPosition();
		ProcessInputForWeapon();
	}

	public override void _EnterTree()
	{
		SetMultiplayerAuthority(Convert.ToInt32(Name.ToString()));
	}

	public override void _Ready()
	{
		_currentWeapon = WeaponHolder.SpawnWeapon();
	}

	private void SetCameraTarget()
	{
		var camera = GetTree().GetNodesInGroup("topdown_camera")[0];
		camera.Call("set_target", this);
	}
	
	private void SetSpriteFlipPosition()
	{
		GetNode<AnimatedSprite2D>("AnimatedSprite2D").FlipH = GetGlobalMousePosition().X < GetGlobalPosition().X;
	}
	
	/// <summary>
	/// Checks player inputs and triggers possible 
	/// </summary>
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
