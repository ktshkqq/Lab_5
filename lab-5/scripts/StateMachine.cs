using Godot;
using System;
using System.Collections.Generic;
[GlobalClass]
// Context: хранит текущее состояние и переключает его ПО ЗАПРОСУ самих состояний.
public partial class StateMachine : Node
{
    [Export] public Enemy Entity { get; set; }
    [Export] public State InitialState { get; set; }

    public State CurrentState { get; private set; }

    private readonly Dictionary<Type, State> _states = new();

    public override void _Ready()
    {
        foreach (Node child in GetChildren())
        {
            if (child is State state)
            {
                state.Initialize(this);
                _states[state.GetType()] = state;
            }
        }
        // Ждём, пока сущность выполнит свой _Ready.
        Callable.From(Start).CallDeferred();
    }

    public override void _PhysicsProcess(double delta) => CurrentState?.Process(delta);

    public void ChangeState<T>() where T : State
    {
        CurrentState?.Exit();
        CurrentState = _states[typeof(T)];
        CurrentState.Enter();
        GD.Print($"Состояние: {CurrentState.Name}");
    }

    private void Start()
    {
        CurrentState = InitialState;
        CurrentState.Enter();
    }
}