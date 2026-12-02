# com.refactor.gas

Unity 2021.3 C# package providing a deterministic stack-bytecode gameplay attribute formula engine with float and double formulas, composable modifier slots, cached attribute evaluation, and ArrayPool-backed builders.

## Install

Add this Git URL in Unity Package Manager:

```text
https://github.com/refactor-op/com.refactor.gas.git
```

## API

```csharp
using var builder = Formulas.CreateFloat();
builder.LoadBase();
builder.LoadSlot(0);
builder.Add();
builder.LoadSlot(1);
builder.Multiply();
var formula = builder.Build();

using var attribute = new Refactor.Gas.Attribute<FormulaFloat, float>(10f, formula);
attribute.SetSlot(0, 1f);
attribute.SetSlot(1, 2f);
var value = attribute.Value;
```

| API | Contract |
|---|---|
| `Formulas.CreateFloat` / `CreateDouble` | Emit validated bytecode for base, slot, constant, add, subtract, multiply, and divide operations. |
| `FormulaFloat` / `FormulaDouble` | Immutable executable formula with explicit slot count. |
| `FormulaPresets` | Common `(Base + Slot0) * Slot1` and `((Base + Slot0) * Slot1 + Slot2) * Slot3` formulas. |
| `Attribute<TFormula, TValue>` | Cached base-plus-modifier evaluation invalidated by base or slot mutation; dispose returns pooled storage. |

## Verification

The public formula and attribute contract has a headless process regression suite:

```text
dotnet run --project verification~/headless/Headless.csproj
```

## Host Requirements

Requires Unity 2021.3 or newer for package use and .NET 8 SDK for the headless regression suite. The runtime assembly uses no UnityEngine API.
