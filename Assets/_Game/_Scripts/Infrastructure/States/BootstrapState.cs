namespace _Game._Scripts.Infrastructure.States
{
    public class BootstrapState : IState
    {
        private readonly GameStateMachine _stateMachine;

        public BootstrapState(GameStateMachine stateMachine) => _stateMachine = stateMachine;

        public void Enter()
        {
            _stateMachine.Enter<MainMenuState>();
        }

        public void Exit()
        {
            
        }

        public void Tick()
        {
            
        }
    }
}