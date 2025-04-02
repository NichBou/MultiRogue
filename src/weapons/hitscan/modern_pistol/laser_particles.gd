extends Node2D

func _ready():
	$CpuParticles2D.emitting = true
	$CpuParticles2D.finished.connect(on_finished.bind())

func on_finished():
	queue_free()
