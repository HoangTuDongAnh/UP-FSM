namespace HTDA.Framework.FSM
{
    public interface IState
    {
        void Enter(IStateContext context);
        void Exit(IStateContext context);
        void Tick(IStateContext context, float dt);
    }
}