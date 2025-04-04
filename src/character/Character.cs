using Godot;
using MultiRogue.weapons;
using MultiRogue.weapons.interfaces;
using Weapon = MultiRogue.weapons.interfaces.Weapon;

namespace MultiRogue.character;

public partial class Character : CharacterBody2D
{
	[Export] public WeaponHolder WeaponHolder { get; set; } = null!;

	private Weapon? _currentWeapon;

	public override void _Process(double delta)
	{
		SetSpriteFlipPosition();
	}

	public override void _Ready()
	{
		_currentWeapon = WeaponHolder.SpawnWeapon();
	}

	private void SetSpriteFlipPosition()
	{
		GetNode<AnimatedSprite2D>("AnimatedSprite2D").FlipH = GetGlobalMousePosition().X < GetGlobalPosition().X;
	}

	public override void _Input(InputEvent @event)
	{
		ProcessInputForWeapon(@event);
	}

	private void ProcessInputForWeapon(InputEvent @event)
	{
		if (_currentWeapon == null) 
			return;
		
		if (!@event.IsPressed())
			return;

		if (@event.IsAction("PrimaryAttack") && _currentWeapon is IHasPrimaryAttack weapon)
		{
			weapon.PrimaryAttack();
		}
	}
}
