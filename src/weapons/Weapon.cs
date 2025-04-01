using System.Collections.Generic;
using Godot;

namespace MultiRogue.weapons;

public abstract partial class Weapon : Node2D
{
    public abstract List<CollisionObject2D> Attack();
}