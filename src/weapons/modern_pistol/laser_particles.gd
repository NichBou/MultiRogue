extends Node2D

func _ready():
	$KillTimer.timeout.connect(kill.bind())
	
	$AnimationPlayer.connect("animation_finished", on_anim_finished)
	$AnimationPlayer.play("move")

func on_anim_finished(_anim_name):
	$Path2D/PathFollow2D/CpuParticles2D.emitting = false
	$KillTimer.start()

func kill():
	queue_free()
