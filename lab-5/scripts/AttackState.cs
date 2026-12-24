using Godot;
using System;
[GlobalClass]
// Атака: удары по цели с перезарядкой.
public partial class AttackState : State
{
    [Export] public float Damage { get; set; } = 10f;
    [Export] public double CooldownSeconds { get; set; } = 1.0;
    [Export] public float ExitDistance { get; set; } = 2.3f;
    [Export] public float RetreatHpFraction { get; set; } = 0.35f;

    private double _cooldown;

    public override void Enter()
    {
        base.Enter();
        _cooldown = CooldownSeconds / 2; // небольшой замах перед первым ударом
    }

    public override void Process(double delta)
    {
        if (TryDie()) return;
        if (Enemy.Health.Fraction <= RetreatHpFraction)
        {
            Machine.ChangeState<RetreatState>();
            return;
        }
        if (Enemy.DistanceToTarget > ExitDistance)
        {
            Machine.ChangeState<ChaseState>();
            return;
        }

        _cooldown -= delta;
        if (_cooldown <= 0)
        {
            Enemy.Target.Health.TakeDamage(Damage);
            _cooldown = CooldownSeconds;
        }
    }
}