# UP-FSM -- Technical Documentation

## 1. Architecture Overview

UP-FSM gồm 2 tầng:

### Core Layer

-   IState
-   StateMachine
-   Transition
-   StateContext
-   StateChanged

### Unity Layer

-   MonoStateMachineRunner
-   RunnerUpdateMode

------------------------------------------------------------------------

## 2. Transition System

Transition gồm: - From - To - Condition (Func\<IStateContext, bool\>) -
Priority

Higher Priority → được evaluate trước.

Transitions được sort 1 lần trong Build().

------------------------------------------------------------------------

## 3. Any-State (Global Transition)

Transition.AnyState cho phép chuyển state từ bất kỳ state hiện tại nào.

Phù hợp cho: - Dead state - Stunned - Pause - Global interrupt

------------------------------------------------------------------------

## 4. Execution Order

Tick flow:

1.  Evaluate Any-State transitions
2.  Evaluate local transitions
3.  Tick current state

Chỉ transition đầu tiên thỏa điều kiện sẽ được fire.

------------------------------------------------------------------------

## 5. Performance Considerations

-   Không dùng LINQ
-   Không alloc trong Tick
-   Transition list được sort 1 lần
-   Dictionary lookup O(1)

------------------------------------------------------------------------

## 6. StateContext

StateContext hoạt động như blackboard.

Lưu trữ key-value:

``` csharp
ctx.Set("Distance", 3.2f);
float d = ctx.Get<float>("Distance");
```

------------------------------------------------------------------------

## 7. Unity Runner Lifecycle

MonoStateMachineRunner:

-   autoStart
-   stopOnDisable
-   Update / FixedUpdate / Manual

Machine.Build() được gọi trong Awake().

------------------------------------------------------------------------

## 8. Integration Suggestions

UP-Events: Bridge StateChanged sang EventBus.

UP-Pooling: FSM state có thể spawn/despawn object.

UP-SceneFlow: Dùng FSM cho GameFlow.

------------------------------------------------------------------------

## 9. Version History

v1.0.0 - Priority transitions - Any-State support - Optimized tick
execution - Unity runner with lifecycle control
