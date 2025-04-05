extends Control

@export var player_spawn: Node2D

var peer = ENetMultiplayerPeer.new()
const PLAYER = preload("res://scenes/character/character.tscn")

func _on_host_pressed() -> void:
	MultiplayerManager.create_server()

func _on_join_pressed() -> void:
	MultiplayerManager.create_client()
