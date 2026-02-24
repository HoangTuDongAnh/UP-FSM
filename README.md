# UP-FSM (HTDA.Framework.FSM)

FSM thuần C# + Unity runner, đủ linh hoạt cho player/enemy/gameflow.

## Features

- `IState` (Enter/Exit/Tick)
- `StateContext` (blackboard)
- `Transition`:
    - Priority
    - Any-State (global transitions)
- `StateMachine`:
    - `SetInitial`, `ChangeState`, `Tick`
    - `OnStateChanged` callback (bridge sang UP-Events nếu muốn)
- Unity: `MonoStateMachineRunner` (Update/Fixed/Manual)

## Quick start

```csharp
m.AddState(States.Patrol, new Patrol());
m.AddState(States.Chase, new Chase());

m.AddTransition(new Transition(States.Patrol, States.Chase,
    ctx => ctx.Get<float>("dist") < 5f, priority: 10));

m.AddAnyTransition(States.Dead, ctx => ctx.Get<bool>("dead"), priority: 100);

m.SetInitial(States.Patrol);
m.Build();
```
