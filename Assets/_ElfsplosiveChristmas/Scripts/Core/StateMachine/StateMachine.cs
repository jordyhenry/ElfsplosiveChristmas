namespace ElfsplosiveChristmas.State
{
    public class StateMachine
    {
        IState _currentState;

        public void ChangeState(IState newState)
        {
            _currentState?.OnExit();
            _currentState = newState;
            _currentState?.OnEnter();
        }

        public void UpdateState(float deltaTime)
        {
            _currentState?.OnUpdate(deltaTime);
        }
    }
}
