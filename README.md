# com.refactor.gas

[English](README.md) / [简体中文](README.zh-CN.md)

Compute a gameplay attribute from a base value and numbered modifier slots. Build a formula once, share it across attributes and recalculate each value only after a write. The runtime supports `float` and `double` and has no Unity engine dependency.

## Install

In Unity 2021.3 or later, use **Package Manager → Add package from git URL**.

```text
https://github.com/refactor-op/com.refactor.gas.git
```

## Calculate attack power

This formula adds a flat bonus before applying a multiplier. The first read yields `22`. Changing the multiplier invalidates the cache and the next read yields `33`.

```csharp
using Refactor.Gas;

public static class AttackPower
{
    public static (float before, float after) ChangeMultiplier()
    {
        using var builder = Formulas.CreateFloat();
        builder.LoadBase();
        builder.LoadSlot(0);
        builder.Add();
        builder.LoadSlot(1);
        builder.Multiply();

        using var attack = new Attribute<FormulaFloat, float>(10f, builder.Build());
        attack.SetSlot(0, 1f);
        attack.SetSlot(1, 2f);
        float before = attack.Value;
        attack.SetSlot(1, 3f);
        return (before, attack.Value);
    }
}
```

## Define a formula

- [Formulas.CreateFloat and CreateDouble](Runtime/Creational/Formulas.cs) start a builder. Load a base, zero-based slot or constant, then call `Add`, `Subtract`, `Multiply` or `Divide` to combine the last two operands. The second operand is the divisor in a division.
- [Build](Runtime/Creational/FormulaBuilderFloat.cs) copies the bytecode, checks stack balance and determines the maximum stack depth. The [evaluator](Runtime/Core/FormulaFloat.cs) allocates that stack with `stackalloc`. An empty formula returns the base value.
- [FormulaPresets](Runtime/Creational/FormulaPresets.cs) supplies `Default()` for the example and `Wow()` for `((base + slot0) * slot1 + slot2) * slot3` in both precisions.

Use `formula.Calculate(baseValue, slots)` for one-off evaluations. Missing slots read as zero. For [cached attributes](Runtime/Core/Attribute.cs), use indices below `formula.SlotCount` and set multiplicative slots explicitly. Slots start at zero. Dispose the builder and attribute to return their buffers to the pool.

## Verify

Run the [regression suite](verification~/headless/Program.cs) from the repository root with the .NET 8 SDK. It covers both precisions, cache invalidation and invalid bytecode.

```sh
dotnet run --project verification~/headless/Headless.csproj
```

[MIT license](LICENSE)
