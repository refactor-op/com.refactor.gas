# com.refactor.gas

[English](README.md) / [简体中文](README.zh-CN.md)

Stack-bytecode gameplay attribute library for Unity and .NET (`float`/`double`) with no Unity engine dependency.

* Compiles `LoadBase`, `LoadSlot`, `LoadConstant`, and math ops via `Formulas`, checking stack balance on `Build()`
* Evaluates bytecode on a `stackalloc` operand stack in `Calculate(baseValue, slots)` with zero heap allocations
* Shares formulas across [`Attribute`](Runtime/Core/Attribute.cs) instances using `ArrayPool` slots, recalculating only after writes
* Includes `FormulaPresets` (`Default`, `Wow`) for `FormulaFloat` and `FormulaDouble`

## Getting Started

Unity 2021.3+ UPM git URL: `https://github.com/refactor-op/com.refactor.gas.git`

```csharp
using Refactor.Gas;
using var b = Formulas.CreateFloat();
b.LoadBase(); b.LoadSlot(0); b.Add(); b.LoadSlot(1); b.Multiply();
using var attr = new Attribute<FormulaFloat, float>(10f, b.Build());
attr.SetSlot(0, 1f); attr.SetSlot(1, 2f);
float v = attr.Value; // 22; recomputes after SetBase/SetSlot
```

Tests (.NET 8): `dotnet run --project verification~/headless/Headless.csproj` ([`Program.cs`](verification~/headless/Program.cs)). Sibling: [`com.refactor.pooling`](https://github.com/refactor-op/com.refactor.pooling). [MIT](LICENSE).
