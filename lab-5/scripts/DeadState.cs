using Godot;
using System;
[GlobalClass]
// Смерть: через несколько секунд враг возрождается.
public partial class DeadState : State
{
    [Export] public double RespawnSeconds { get; set; } = 3.0;

    private double _timeLeft;

    public override void Enter()
    {
        base.Enter();
        _timeLeft = RespawnSeconds;
    }

    public override void Process(double delta)
    {
        _timeLeft -= delta;
        if (_timeLeft > 0) return;

        Enemy.GlobalPosition = Enemy.SpawnPoint;
        Enemy.Health.Restore();
        Machine.ChangeState<PatrolState>();
    }
}