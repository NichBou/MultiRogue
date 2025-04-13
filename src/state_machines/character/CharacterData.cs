using Godot;

namespace MultiRogue.state_machines.character;

public partial class CharacterData : Node2D
{
    [Export] public AnimationTree AnimationTree { get; set; } = null!;
    [Export] public CharacterBody2D CharacterBody { get; set; } = null!;
    [Export] public CharacterInputComponent InputComponent { get; set; } = null!;

    public AnimationNodeStateMachinePlayback AnimationStateMachine { get; set; } = null!;

    public override void _Ready()
    {
        AnimationStateMachine = (AnimationNodeStateMachinePlayback)AnimationTree.Get("parameters/playback");
    }
}