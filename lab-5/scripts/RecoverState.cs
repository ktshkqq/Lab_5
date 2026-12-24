using Godot;
using System;
[GlobalClass]
// Восстановление здоровья на месте.
public partial class RecoverState : State
{
    [Export] public float HealPerSecond { get; set; } = 15f;
    [Export] public float ResumeHpFraction { get; set; } = 0.8f;
    [Export] public float DangerDistance { get; set; } = 3f;
    [Export] public float ChaseRadius { get; set; } = 7f;
    [Export] public double MinDurationSeconds { get; set; } = 1.5;

    private double _elapsed;

    public override void Enter()
    {
        base.Enter();
        _elapsed = 0;
    }

    public override void Process(double delta)
    {
        if (TryDie()) return;
        _elapsed += delta;
        Enemy.Health.Heal(HealPerSecond * (float)delta);

        if (Enemy.Health.Fraction >= ResumeHpFraction)
        {
            if (Enemy.DistanceToTarget <= ChaseRadius) Machine.ChangeState<ChaseState>();
            else Machine.ChangeState<PatrolState>();
        }
        else if (_elapsed >= MinDurationSeconds && Enemy.DistanceToTarget <= DangerDistance)
        {
            Machine.ChangeState<RetreatState>();
        }
    }
}