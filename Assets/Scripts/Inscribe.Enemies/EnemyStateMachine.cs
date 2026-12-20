using System;
using System.Collections.Generic;
using UnityEngine;
using Inscribe.Utility;
namespace Inscribe.Enemies
{
    public class EnemyStateMachine<TState> where TState : Enum
    {
        private readonly Dictionary<TState, Action> onEnter = new();
        private readonly Dictionary<TState, Action> onTick = new();
        private readonly Dictionary<TState, Action> onFixedTick = new();
        private readonly Dictionary<TState, Action> onExit = new();

        public TState CurrentState { get; private set; }
        public Timer StateTimer { get; } = new Timer();
        public float TimeInState { get; private set; }

        public void Define(TState state, Action enter = null, Action tick = null, Action fixedTick = null, Action exit = null)
        {
            if (enter != null) onEnter[state] = enter;
            if (tick != null) onTick[state] = tick;
            if (fixedTick != null) onFixedTick[state] = fixedTick;
            if (exit != null) onExit[state] = exit;
        }

        public void Start(TState initialState)
        {
            CurrentState = initialState;
            TimeInState = 0f;
            if (onEnter.TryGetValue(CurrentState, out var enter)) enter();
        }

        public void ChangeState(TState newState)
        {
            if (onExit.TryGetValue(CurrentState, out var exit)) exit();
            CurrentState = newState;
            TimeInState = 0f;
            if (onEnter.TryGetValue(CurrentState, out var enter)) enter();
        }

        public void Tick()
        {
            StateTimer.UpdateTimer();
            TimeInState += Time.deltaTime;
            if (onTick.TryGetValue(CurrentState, out var tick)) tick();
        }

        public void FixedTick()
        {
            if (onFixedTick.TryGetValue(CurrentState, out var fixedTick)) fixedTick();
        }
    }
}