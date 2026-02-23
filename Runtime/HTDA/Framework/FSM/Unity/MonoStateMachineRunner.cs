using UnityEngine;

namespace HTDA.Framework.FSM.Unity
{
    public abstract class MonoStateMachineRunner : MonoBehaviour
    {
        [SerializeField] private RunnerUpdateMode updateMode = RunnerUpdateMode.Update;
        [SerializeField] private bool autoStart = true;
        [SerializeField] private bool stopOnDisable = true;

        protected HTDA.Framework.FSM.StateMachine Machine { get; private set; }
        protected bool IsRunning { get; private set; }

        protected virtual void Awake()
        {
            Machine = new HTDA.Framework.FSM.StateMachine(CreateContext());
            Build(Machine);
            Machine.Build(); // build once for best performance
        }

        protected virtual void OnEnable()
        {
            if (autoStart) StartMachine();
        }

        protected virtual void OnDisable()
        {
            if (stopOnDisable) StopMachine();
        }

        protected virtual HTDA.Framework.FSM.IStateContext CreateContext()
        {
            return new HTDA.Framework.FSM.StateContext();
        }

        /// <summary>Add states, transitions, set initial state.</summary>
        protected abstract void Build(HTDA.Framework.FSM.StateMachine m);

        public void StartMachine() => IsRunning = true;

        public void StopMachine() => IsRunning = false;

        protected virtual void Update()
        {
            if (!IsRunning) return;
            if (updateMode != RunnerUpdateMode.Update) return;
            Machine?.Tick(Time.deltaTime);
        }

        protected virtual void FixedUpdate()
        {
            if (!IsRunning) return;
            if (updateMode != RunnerUpdateMode.FixedUpdate) return;
            Machine?.Tick(Time.fixedDeltaTime);
        }

        /// <summary>Call this when updateMode is Manual.</summary>
        public void ManualTick(float dt)
        {
            if (!IsRunning) return;
            Machine?.Tick(dt);
        }
    }
}