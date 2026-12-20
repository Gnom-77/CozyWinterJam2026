using _Game._Scripts.UI.MainMenu;
using UnityEngine;

namespace _Game._Scripts.Infrastructure.States
{
    public class MainMenuState : IState
    {
        private readonly GameStateMachine _stateMachine;
        private readonly SceneLoader _sceneLoader;
        private MainMenuView _view;

        public MainMenuState(GameStateMachine stateMachine, SceneLoader sceneLoader)
        {
            _stateMachine = stateMachine;
            _sceneLoader = sceneLoader;
        }
        
        
        public void Enter()
        {
            _sceneLoader.Load(SceneNames.MainMenu, OnLoaded);
        }

        private void OnLoaded()
        {
            _view = Object.FindAnyObjectByType<MainMenuView>();
            _view.PlayClicked += OnPlay;
            _view.QuitClicked += OnQuit;
        }

        public void Exit()
        {
            if (_view != null)
            {
                _view.PlayClicked -= OnPlay;
                _view.QuitClicked -= OnQuit;
            }
            _view = null;
        }

        public void Tick() { }

        private void OnPlay()
        {
            _stateMachine.Enter<GameplayState>();
        }

        private void OnQuit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}