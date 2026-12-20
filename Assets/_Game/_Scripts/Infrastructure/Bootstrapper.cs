using _Game._Scripts.Infrastructure.States;
using UnityEngine;

namespace _Game._Scripts.Infrastructure
{
    public class Bootstrapper : MonoBehaviour, ICoroutineRunner
    {
        [SerializeField] private Bootstrapper _instance;
        private Game _game;

        private void Awake()
        {
            if (_instance != null)
            {
                Destroy(this.gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(this.gameObject);

            _game = new Game(this);
            _game.StateMachine.Enter<BootstrapState>();
        }

        private void Update()
        {
            _game?.StateMachine.Tick();
        }
        
    }
}
