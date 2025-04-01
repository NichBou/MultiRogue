extends Node2D


func _process(_delta: float) -> void:
	update_rotation()
	update_scale()

func update_rotation() -> void:
	var mouse_vector = get_global_mouse_position() - global_position
	
	rotation = mouse_vector.angle()

func update_scale() -> void:
	scale = Vector2(scale.x, 1 if get_global_mouse_position().x > global_position.x else -1)
