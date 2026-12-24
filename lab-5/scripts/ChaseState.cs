using Godot;
using System;
[GlobalClass]
// Преследование цели.
public partial class ChaseState : State
{
    [Export] public float Speed { get; set; } = 4f;
    [Export] public float AttackDistance { get; set; } = 1.8f;
    [Export] public float LoseRadius { get; set; } = 10f;
    [Export] public float RetreatHpFraction { get; set; } = 0.35f;

    public override void Process(double delta)
    {
        if (TryDie()) return;
        if (Enemy.Health.Fraction <= RetreatHpFraction) Machine.ChangeState<RetreatState>();
        else if (Enemy.DistanceToTarget <= AttackDistance) Machine.ChangeState<AttackState>();
        else if (Enemy.DistanceToTarget > LoseRadius) Machine.ChangeState<PatrolState>();
        else Enemy.MoveTowards(Enemy.Target.GlobalPosition, Speed);
    }
}