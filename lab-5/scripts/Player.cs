using Godot;
using System;
// Игрок
public partial class Player : CharacterBody3D
{
    [Export] public float Speed { get; set; } = 6f;
    [Export] public float AttackDamage { get; set; } = 20f;
    [Export] public float AttackRange { get; set; } = 2.5f;
    [Export] public double AttackCooldownSeconds { get; set; } = 0.5;
    [Export] public float ArenaHalfSize { get; set; } = 14f;
    [Export] public Enemy Target { get; set; }

    public Health Health { get; private set; }

    private double _cooldown;
    private Vector3 _spawnPoint;
    private Label3D _label;

    public override void _Ready()
    {
        Health = GetNode<Health>("Health");
        _label = GetNode<Label3D>("Label3D");
        _spawnPoint = GlobalPosition;
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector3 direction = new(
            Axis(Key.A, Key.Left, Key.D, Key.Right),
            0f,
            Axis(Key.W, Key.Up, Key.S, Key.Down));

        Velocity = direction.Normalized() * Speed;
        MoveAndSlide();
        GlobalPosition = GlobalPosition.Clamp(
            new Vector3(-ArenaHalfSize, _spawnPoint.Y, -ArenaHalfSize),
            new Vector3(ArenaHalfSize, _spawnPoint.Y, ArenaHalfSize));

        _cooldown -= delta;
        if (Input.IsPhysicalKeyPressed(Key.Space) && _cooldown <= 0)
        {
            Attack();
        }

        // Упрощённое возрождение игрока.
        if (Health.IsDead)
        {
            GlobalPosition = _spawnPoint;
            Health.Restore();
        }

        _label.Text = $"Игрок HP: {Health.Current:0}";
    }

    private void Attack()
    {
        _cooldown = AttackCooldownSeconds;
        if (GlobalPosition.DistanceTo(Target.GlobalPosition) <= AttackRange)
        {
            Target.Health.TakeDamage(AttackDamage);
        }
    }

    private static float Axis(Key negative, Key negativeAlt, Key positive, Key positiveAlt)
    {
        float value = 0f;
        if (Input.IsPhysicalKeyPressed(negative) || Input.IsPhysicalKeyPressed(negativeAlt)) value -= 1f;
        if (Input.IsPhysicalKeyPressed(positive) || Input.IsPhysicalKeyPressed(positiveAlt)) value += 1f;
        return value;
    }
}