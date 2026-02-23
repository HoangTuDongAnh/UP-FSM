using System;
using System.Collections.Generic;

namespace HTDA.Framework.FSM
{
    public sealed class StateMachine : IStateMachine
    {
        private readonly Dictionary<int, IState> _states;
        private readonly Dictionary<int, List<Transition>> _localTransitions;  // keyed by From
        private readonly List<Transition> _anyTransitions;                    // From AnyState

        private int _currentId = int.MinValue;
        private IState _currentState;

        private bool _built;

        public int CurrentId => _currentId;
        public IState CurrentState => _currentState;
        public IStateContext Context { get; }

        /// <summary>
        /// Optional hook for integration (UP-Events bridge).
        /// </summary>
        public Action<StateChanged> OnStateChanged;

        public StateMachine(IStateContext context = null, int stateCapacity = 8, int transitionCapacity = 8)
        {
            Context = context ?? new StateContext();
            _states = new Dictionary<int, IState>(stateCapacity);
            _localTransitions = new Dictionary<int, List<Transition>>(transitionCapacity);
            _anyTransitions = new List<Transition>(8);
        }

        public void AddState(int id, IState state)
        {
            if (state == null) return;
            _states[id] = state;
        }

        public void AddTransition(Transition transition)
        {
            _built = false;

            if (transition.From == Transition.AnyState)
            {
                _anyTransitions.Add(transition);
                return;
            }

            if (!_localTransitions.TryGetValue(transition.From, out var list))
            {
                list = new List<Transition>(4);
                _localTransitions[transition.From] = list;
            }

            list.Add(transition);
        }

        public void AddAnyTransition(int to, Func<IStateContext, bool> condition, int priority = 0)
        {
            AddTransition(new Transition(Transition.AnyState, to, condition, priority));
        }

        public void Build()
        {
            // Sort transitions once by Priority descending (stable enough for small lists)
            _anyTransitions.Sort(CompareTransition);

            foreach (var kv in _localTransitions)
                kv.Value.Sort(CompareTransition);

            _built = true;
        }

        private static int CompareTransition(Transition a, Transition b)
        {
            // Higher priority first
            return b.Priority.CompareTo(a.Priority);
        }

        public bool SetInitial(int id, bool callEnter = true)
        {
            if (!_states.TryGetValue(id, out var s) || s == null)
                return false;

            _currentId = id;
            _currentState = s;

            if (callEnter)
                _currentState.Enter(Context);

            return true;
        }

        public bool ChangeState(int id)
        {
            if (_currentId == id) return false;
            if (!_states.TryGetValue(id, out var next) || next == null) return false;

            var prevId = _currentId;
            var prev = _currentState;

            prev?.Exit(Context);

            _currentId = id;
            _currentState = next;

            _currentState.Enter(Context);

            OnStateChanged?.Invoke(new StateChanged(prevId, id));
            return true;
        }

        public void Tick(float dt)
        {
            if (_currentState == null) return;
            if (!_built) Build(); // auto-build for convenience; recommended to call Build() explicitly.

            // 1) Any-State transitions (global) first
            if (TryFireTransitions(_anyTransitions))
            {
                // state might have changed; current state tick continues with new state
            }
            else
            {
                // 2) Local transitions for current state
                if (_localTransitions.TryGetValue(_currentId, out var locals))
                    TryFireTransitions(locals);
            }

            // 3) Tick current state
            _currentState?.Tick(Context, dt);
        }

        private bool TryFireTransitions(List<Transition> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                var tr = list[i];
                if (tr.Condition != null && tr.Condition(Context))
                {
                    ChangeState(tr.To);
                    return true; // fire first matching transition
                }
            }

            return false;
        }

        public void ClearStates()
        {
            _states.Clear();
            _currentId = int.MinValue;
            _currentState = null;
        }

        public void ClearTransitions()
        {
            _localTransitions.Clear();
            _anyTransitions.Clear();
            _built = false;
        }
    }
}