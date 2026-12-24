using Godot;
using System;
//Базовый класс состояния
public abstract partial class State : Node
{
    [Export]
    public Color StateColor {get; set;} = Colors.White;
    protected StateMachine Machine {get;private set;}
    protected Enemy Enemy => Machine.Entity;
    public void Initialize(StateMachine machine) => Machine = machine;
    // Вызывается один раз при входе в состояние
    public virtual void Enter() => Enemy.SetAppearance(Name, StateColor);
    // Вызывается каждый физический кадр
    public abstract void Process(double delta);
    // Вызывается один раз при выходе из состояния
    public virtual void Exit() => Enemy.Stop();
    // Общая для «живых» состояний проверка смерти.
    protected bool TryDie()
    {
        if (!Enemy.Health.IsDead) return false;
        Machine.ChangeState<DeadState>();
        return true;
    }
}
