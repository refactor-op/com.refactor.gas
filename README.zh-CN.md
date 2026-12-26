# com.refactor.gas

[English](README.md) / [简体中文](README.zh-CN.md)

基于栈字节码的 Unity / .NET 游戏属性公式库，支持 `float` 与 `double` 精度，无 Unity 引擎依赖。

* 用 `Formulas` 编排 `LoadBase`、`LoadSlot`、`LoadConstant` 与四则运算，在 `Build()` 时校验栈平衡与栈深
* 求值器在 `stackalloc` 操作数栈执行 `Calculate(baseValue, slots)`，求值零堆分配
* 多个 [`Attribute`](Runtime/Core/Attribute.cs) 共用公式并从 `ArrayPool` 租槽位，写入后才重算
* 内置 `FormulaPresets`（`Default`、`Wow`），同时支持 `FormulaFloat` 与 `FormulaDouble`

## 快速开始

Unity 2021.3+ UPM git URL：`https://github.com/refactor-op/com.refactor.gas.git`

```csharp
using Refactor.Gas;
using var b = Formulas.CreateFloat();
b.LoadBase(); b.LoadSlot(0); b.Add(); b.LoadSlot(1); b.Multiply();
using var attr = new Attribute<FormulaFloat, float>(10f, b.Build());
attr.SetSlot(0, 1f); attr.SetSlot(1, 2f);
float v = attr.Value; // 22；仅在写入后重算
```

.NET 8 测试：`dotnet run --project verification~/headless/Headless.csproj`（[`Program.cs`](verification~/headless/Program.cs)）。同系：[`com.refactor.pooling`](https://github.com/refactor-op/com.refactor.pooling)。[MIT](LICENSE)。
