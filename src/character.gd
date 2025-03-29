extends CharacterBody2D

const SPEED: float = 90.0
const WALK_BACKWARDS_ANGLE: float = deg_to_rad(90)

@onready var animation_tree = $AnimationTree
var input_vector: Vector2

func _process(_delta: float) -> void:
	input_vector = Input.get_vector("left", "right", "up", "down")
	
	var blend_vector = Vector2(get_camera_blend_position(), get_velocity_blend_value())
	animation_tree.set("parameters/blend_position", blend_vector)
	
	set_sprite_flip_position()

func _physics_process(_delta: float) -> void:
	velocity = input_vector * SPEED
	move_and_slide()


func get_velocity_blend_value() -> float:
	return clamp(velocity.length() / SPEED, 0, 1)

func get_camera_blend_position() -> float:
	var mouse_vector: Vector2 = get_global_mouse_position() - global_position
	var is_mouse_facing_walk_direction: bool = abs(input_vector.angle_to(mouse_vector)) > WALK_BACKWARDS_ANGLE
	
	return -1 if is_mouse_facing_walk_direction else 1

func set_sprite_flip_position() -> void:
	$AnimatedSprite2D.flip_h = get_global_mouse_position().x < global_position.x
