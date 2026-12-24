using Godot;
using System;
// Сущность под управлением машины состояний.
// Умеет двигаться и менять вид
public partial class Enemy : CharacterBody3D
{
    [Export] public Player Target { get; set; }
    [Export] public float ArenaHalfSize { get; set; } = 14f;

    public Health Health { get; private set; }
    public float DistanceToTarget => GlobalPosition.DistanceTo(Target.GlobalPosition);
    public Vector3 SpawnPoint { get; private set; }

    private MeshInstance3D _mesh;
    private Label3D _label;
    private readonly StandardMaterial3D _material = new();
    private string _stateName = "";

    public override void _Ready()
    {
        Health = GetNode<Health>("Health");
        _mesh = GetNode<MeshInstance3D>("Mesh");
        _label = GetNode<Label3D>("Label3D");
        _mesh.MaterialOverride = _material;
        SpawnPoint = GlobalPosition;
    }

    public override void _Process(double delta) =>
        _label.Text = $"{_stateName}\nHP: {Health.Current:0}";

    // Движение к точке по горизонтали.
    public void MoveTowards(Vector3 point, float speed) => Move(point - GlobalPosition, speed);

    // Движение прочь от точки.
    public void MoveAway(Vector3 point, float speed) => Move(GlobalPosition - point, speed);

    public void Stop() => Velocity = Vector3.Zero;

    // Визуальное отличие состояний: цвет и подпись.
    public void SetAppearance(string stateName, Color color)
    {
        _stateName = stateName;
        _material.AlbedoColor = color;
    }

    private void Move(Vector3 direction, float speed)
    {
        direction.Y = 0f;
        Velocity = direction.Normalized() * speed;
        MoveAndSlide();
        GlobalPosition = GlobalPosition.Clamp(
            new Vector3(-ArenaHalfSize, SpawnPoint.Y, -ArenaHalfSize),
            new Vector3(ArenaHalfSize, SpawnPoint.Y, ArenaHalfSize));
    }
}