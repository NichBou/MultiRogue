extends Node

var peer = ENetMultiplayerPeer.new()
const PLAYER = preload("res://scenes/character/character.tscn")
@onready var player_spawnpoint = get_tree().get_nodes_in_group("player_spawnpoints")[0]


func create_server():
	peer.create_server(25565)
	multiplayer.multiplayer_peer = peer
	
	multiplayer.peer_connected.connect(
		func(peer_id):
			spawn_player(peer_id)
	)
	
	spawn_player(multiplayer.get_unique_id())

func create_client():
	peer.create_client("localhost", 25565)
	multiplayer.multiplayer_peer = peer

func spawn_player(id):
	var player = PLAYER.instantiate()
	player.name = str(id)
	player_spawnpoint.add_child(player)
