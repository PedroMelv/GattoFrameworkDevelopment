using System;
using System.Collections.Generic;
using UnityEngine;

public class StateMachine<T> where T : IState
{
    private T _currentState;
    public T CurrentState => _currentState;


    private Dictionary<IState, List<StateTransition>> _transitions = new();
    private List<StateTransition> anyTransitions = new();

    public StateMachine(T initialState)
    {
        _currentState = initialState;
        if (_currentState != null)
        {
            _currentState.Enter();
        }
    }

    public void ChangeState(T newState)
    {
        if (newState == null)
        {
            Debug.LogError("StateMachine: Cannot change to a null state.");
            return;
        }

        if (_currentState != null && _currentState.Equals(newState))
        {
            return;
        }

        _currentState?.Exit();

        _currentState = newState;

        _currentState?.Enter();
    }

    public void Update(float deltaTime)
    {
        if (_currentState == null)
        {
            return;
        }

        _currentState?.Update(deltaTime);


        if (_transitions.TryGetValue(_currentState, out var transitions))
        {
            foreach (var transition in transitions)
            {
                if (transition.Condition())
                {
                    ChangeState((T)transition.ToState);
                    break;
                }
            }
        }

        foreach (var transition in anyTransitions)
        {
            if (transition.Condition())
            {
                ChangeState((T)transition.ToState);
                break;
            }
        }
    }

    public void AddTransition(IState from, IState to, Func<bool> condition)
    {
        if (!_transitions.ContainsKey(from))
        {
            _transitions[from] = new List<StateTransition>();
        }
        _transitions[from].Add(new StateTransition(to, condition));
    }
    public void AddAnyTransition(IState to, Func<bool> condition)
    {
        anyTransitions.Add(new StateTransition(to, condition));
    }
}

public abstract class BaseState : IState
{
    public abstract void Enter();
    public abstract void Update(float deltaTime);
    public abstract void Exit();
}

public class StateTransition
{
    public Func<bool> Condition;
    public IState ToState;

    public StateTransition(IState toState, Func<bool> condition)
    {
        ToState = toState;
        Condition = condition;
    }
}

