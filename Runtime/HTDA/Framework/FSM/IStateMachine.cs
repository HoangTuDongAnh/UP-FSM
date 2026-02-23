namespace HTDA.Framework.FSM
{
    public interface IStateMachine
    {
        int CurrentId { get; }
        IState CurrentState { get; }
        IStateContext Context { get; }

        void AddState(int id, IState state);

        void AddTransition(Transition transition);

        /// <summary>Add a transition that can fire from any state.</summary>
        void AddAnyTransition(int to, System.Func<IStateContext, bool> condition, int priority = 0);

        /// <summary>Sort transitions by priority. Call once after wiring states/transitions.</summary>
        void Build();

        bool SetInitial(int id, bool callEnter = true);
        bool ChangeState(int id);

        void Tick(float dt);

        void ClearStates();
        void ClearTransitions();
    }
}