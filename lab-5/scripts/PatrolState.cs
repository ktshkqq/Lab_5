using Godot;
using System;
[GlobalClass]
// Патрулирование по кругу из точек вокруг места появления.
public partial class PatrolState : State
{
    [Export] public float Speed { get; set; } = 2.5f;
    [Export] public float PatrolRadius { get; set; } = 4f;
    [Export] public float DetectionRadius { get; set; } = 7f;

    private static readonly Vector3[] Directions =
        { Vector3.Right, Vector3.Back, Vector3.Left, Vector3.Forward };
    private int _index;

    public override void Process(double delta)
    {
        if (TryDie()) return;
        if (Enemy.DistanceToTarget <= DetectionRadius)
        {
            Machine.ChangeState<ChaseState>();
            return;
        }

        Vector3 point = Enemy.SpawnPoint + Directions[_index] * PatrolRadius;
        Enemy.MoveTowards(point, Speed);
        if (Enemy.GlobalPosition.DistanceTo(point) < 0.3f)
        {
            _index = (_index + 1) % Directions.Length;
        }
    }
}