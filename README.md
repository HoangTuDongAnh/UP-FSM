# UP-FSM

Flexible, lightweight Finite State Machine framework for Unity.

UP-FSM cung cấp một hệ thống FSM thuần C# dễ mở rộng, tối ưu và phù hợp
cho: - Player logic - Enemy AI - Game flow (Menu → Gameplay → Pause →
End) - UI state handling

------------------------------------------------------------------------

## ✨ Features

-   Pure C# FSM core
-   IState (Enter / Exit / Tick)
-   StateMachine với ChangeState & CurrentState
-   StateContext (blackboard data)
-   Transition với Priority
-   Any-State (Global transitions)
-   Unity MonoStateMachineRunner (Update / FixedUpdate / Manual)
-   Optional integration với UP-Events (StateChanged)

------------------------------------------------------------------------

## 🚀 Quick Start

### 1️⃣ Define State IDs

``` csharp
public static class EnemyStates
{
    public const int Patrol = 0;
    public const int Chase = 1;
    public const int Attack = 2;
}
```

------------------------------------------------------------------------

### 2️⃣ Create States

``` csharp
public class PatrolState : IState
{
    public void Enter(IStateContext ctx) { }
    public void Exit(IStateContext ctx) { }
    public void Tick(IStateContext ctx, float dt) { }
}
```

------------------------------------------------------------------------

### 3️⃣ Build State Machine

``` csharp
machine.AddState(EnemyStates.Patrol, new PatrolState());
machine.AddState(EnemyStates.Chase, new ChaseState());

machine.AddTransition(new Transition(
    EnemyStates.Patrol,
    EnemyStates.Chase,
    ctx => ctx.Get<float>("Distance") < 5f,
    priority: 10));

machine.SetInitial(EnemyStates.Patrol);
machine.Build();
```

------------------------------------------------------------------------

## 🔄 Any-State Transition

``` csharp
machine.AddAnyTransition(
    EnemyStates.Attack,
    ctx => ctx.Get<bool>("ShouldAttack"),
    priority: 100);
```

------------------------------------------------------------------------

## 🎮 Unity Runner

Kế thừa MonoStateMachineRunner:

``` csharp
public class EnemyBrain : MonoStateMachineRunner
{
    protected override void Build(StateMachine m)
    {
        // Add states & transitions here
    }
}
```

Chọn UpdateMode trong Inspector: - Update - FixedUpdate - Manual

------------------------------------------------------------------------

## 🔔 StateChanged Event

``` csharp
machine.OnStateChanged += e =>
{
    Debug.Log($"State changed: {e.From} → {e.To}");
};
```

Có thể bridge sang UP-Events nếu cần.

------------------------------------------------------------------------

## 📌 Dependency

Depends on: - UP-Core

Optional integration: - UP-Events

------------------------------------------------------------------------

## 📄 Version

v1.0.0 -- Production-ready FSM with priority & Any-State support
