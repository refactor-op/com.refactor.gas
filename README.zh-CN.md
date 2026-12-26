# com.refactor.gas

[English](README.md) / [简体中文](README.zh-CN.md)

用基础值和一组编号槽位计算游戏属性。多个角色可以共用一份公式，各自缓存计算结果，写入基础值或修饰项后才在下次读取时重算。支持 `float` 和 `double`，运行时不依赖 Unity 引擎。

## 安装

在 Unity 2021.3 或更高版本中，打开 **Package Manager → Add package from git URL**，输入以下地址。

```text
https://github.com/refactor-op/com.refactor.gas.git
```

## 计算攻击力

先将固定加成加到基础攻击力上，再乘以倍率。第一次读取结果为 `22`，调整倍率后缓存失效，下次读取结果为 `33`。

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

## 定义公式

- 用 [Formulas.CreateFloat 或 CreateDouble](Runtime/Creational/Formulas.cs) 创建构建器。依次压入基础值、从零编号的槽位或常量，用 `Add`、`Subtract`、`Multiply`、`Divide` 对最近入栈的两个数做运算。做除法时后入栈的数是除数。
- [Build](Runtime/Creational/FormulaBuilderFloat.cs) 复制字节码、检查栈平衡并确定最大栈深。[求值器](Runtime/Core/FormulaFloat.cs) 据此用 `stackalloc` 分配操作数栈。空公式直接返回基础值。
- [FormulaPresets](Runtime/Creational/FormulaPresets.cs) 为两种精度提供相同的预设。示例对应 `Default()`，`Wow()` 对应 `((base + slot0) * slot1 + slot2) * slot3`。

单次求值可直接调用 `formula.Calculate(baseValue, slots)`，缺失的槽位按零处理。使用[带缓存的属性](Runtime/Core/Attribute.cs)时，索引应小于 `formula.SlotCount`。槽位初值为零，倍率需要显式设置。用完后释放构建器和属性，归还池中的缓冲区。

## 验证

安装 .NET 8 SDK 后，在仓库根目录运行[回归测试](verification~/headless/Program.cs)，检查两种精度的计算结果、缓存失效和非法字节码处理。

```sh
dotnet run --project verification~/headless/Headless.csproj
```

[MIT 许可证](LICENSE)
