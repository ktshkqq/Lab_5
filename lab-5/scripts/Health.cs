using Godot;

// Компонент здоровья: только хранит и изменяет HP.
[GlobalClass]
public partial class Health : Node
{
    [Export] public float MaxHp { get; set; } = 100f;

    public float Current { get; private set; }
    public float Fraction => Current / MaxHp;
    public bool IsDead => Current <= 0f;

    public override void _Ready() => Restore();

    public void TakeDamage(float amount) => Current = Mathf.Max(Current - amount, 0f);
    public void Heal(float amount) => Current = Mathf.Min(Current + amount, MaxHp);
    public void Restore() => Current = MaxHp;
}