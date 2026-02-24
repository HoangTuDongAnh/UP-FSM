# UP-FSM – Documentation

## 1. Execution order

Tick:
1) Evaluate Any-State transitions (priority desc)
2) Evaluate local transitions (priority desc)
3) Tick current state

First matched transition sẽ được fire.

## 2. Transition priority

- `Priority` càng cao càng được check trước.
- Transitions được sort trong `Build()` (khuyến nghị gọi một lần sau khi wiring).

## 3. StateContext

Blackboard key/value:

```csharp
ctx.Set("dist", 3.2f);
var d = ctx.Get<float>("dist");
```

## 4. Unity runner

`MonoStateMachineRunner`:
- chọn Update / FixedUpdate / Manual
- hỗ trợ Start/Stop (tuỳ bản bạn đang dùng)
- nơi phù hợp để Build() và set initial state

## 5. Integration với UP-Events

FSM không bắt buộc phụ thuộc UP-Events:
- Dùng `OnStateChanged += e => bus.Publish(e);`
