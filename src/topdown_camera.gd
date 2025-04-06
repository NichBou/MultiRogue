extends Node2D

@export var target: Node2D
const mouse_affect_strength: float = 0.15
const smoothing_speed: float = 0.07

func _process(_delta: float) -> void:
	if target:
		var global_mouse_pos = get_global_mouse_position()
		var desired_position: Vector2 = target.global_position.lerp(global_mouse_pos, mouse_affect_strength)
		
		self.position = desired_position

func set_target(new_target):
	target = new_target
