using Godot;
using System;
[GlobalClass]
// Отступление: убегаем, пока не окажемся далеко или не выйдет время.
public partial class RetreatState : State
{
    [Export] public float Speed { get; set; } = 4.5f;
    [Export] public float SafeDistance { get; set; } = 9f;
    [Export] public double MaxDurationSeconds { get; set; } = 3.0;

    private double _timeLeft;

    public override void Enter()
    {
        base.Enter();
        _timeLeft = MaxDurationSeconds;
    }

    public override void Process(double delta)
    {
        if (TryDie()) return;
        _timeLeft -= delta;
        // Таймер не даёт застрять, если враг зажат в углу.
        if (Enemy.DistanceToTarget >= SafeDistance || _timeLeft <= 0)
        {
            Machine.ChangeState<RecoverState>();
            return;
        }
        Enemy.MoveAway(Enemy.Target.GlobalPosition, Speed);
    }
}