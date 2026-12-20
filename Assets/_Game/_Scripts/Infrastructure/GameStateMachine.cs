using System;
using System.Collections.Generic;
using _Game._Scripts.Infrastructure.States;
using UnityEngine;

namespace _Game._Scripts.Infrastructure
{
    public class GameStateMachine
    {
        private readonly Dictionary<Type, IState> _states;
        private IState _currentState;

        public GameStateMachine(SceneLoader sceneLoader)
        {
            _states = new Dictionary<Type, IState>()
                {
                    [typeof(BootstrapState)] = new BootstrapState(this),
                    [typeof(MainMenuState)] = new MainMenuState(this,  sceneLoader),
                    [typeof(GameplayState)] = new GameplayState(this,  sceneLoader),
                }
                ;
        }

        public void Enter<TState>() where TState : class, IState
        {
            _currentState?.Exit();
            _currentState = _states[typeof(TState)];
            Debug.Log($"[FSM] -> Enter {typeof(TState).Name}");
            _currentState.Enter();
        }
        
        public void Tick() => _currentState?.Tick();
    }
}