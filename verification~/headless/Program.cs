using System;
using Refactor.Gas;

public static class Program
{
    private static int _checks;

    public static int Main()
    {
        try
        {
            TestFloatPreset();
            TestDoubleBytecode();
            TestAttributeCacheAndSlots();
            TestInvalidBytecode();
            Console.WriteLine($"gas headless e2e passed: {_checks} checks");
            return 0;
        }
        catch (Exception failure)
        {
            Console.Error.WriteLine(failure.Message);
            return 1;
        }
    }

    private static void TestFloatPreset()
    {
        var formula = FormulaPresets.Float.Default();
        Equal(2, formula.SlotCount, "float preset slot count");
        using var attribute = new Refactor.Gas.Attribute<FormulaFloat, float>(10f, formula);
        attribute.SetSlot(0, 1f);
        attribute.SetSlot(1, 2f);
        Equal(22f, attribute.Value, "float preset value");

        var wow = FormulaPresets.Float.Wow();
        Equal(4, wow.SlotCount, "wow preset slot count");
        Equal(100f, wow.Calculate(10f, new float[] { 1f, 2f, 3f, 4f }), "wow preset value");
    }

    private static void TestDoubleBytecode()
    {
        using var builder = Formulas.CreateDouble(size: 1);
        builder.LoadBase();
        builder.LoadConstant(4.0);
        builder.Subtract();
        builder.LoadSlot(0);
        builder.Divide();
        builder.LoadConstant(3.0);
        builder.Multiply();
        var formula = builder.Build();
        Equal(1, formula.SlotCount, "double formula slot count");
        Equal(9.0, formula.Calculate(10.0, new double[] { 2.0 }), "double formula value");
        Equal(18.0, formula.Calculate(16.0, new double[] { 2.0 }), "double formula second value");
    }

    private static void TestAttributeCacheAndSlots()
    {
        var formula = FormulaPresets.Float.Default();
        using var attribute = new Refactor.Gas.Attribute<FormulaFloat, float>(10f, formula);
        attribute.SetSlot(0, 1f);
        attribute.SetSlot(1, 2f);
        Equal(22f, attribute.Value, "initial cached value");
        attribute.SetSlot(1, 3f);
        Equal(33f, attribute.Value, "slot invalidates cache");
        attribute.SetBase(20f);
        Equal(63f, attribute.Value, "base invalidates cache");
        attribute.ClearSlots();
        Equal(0f, attribute.Value, "clear slots invalidates cache");
        attribute.SetSlot(0, 2f);
        attribute.SetSlot(1, 4f);
        Equal(88f, attribute.Value, "slots can be reapplied");
        attribute.ClearSlot(0);
        Equal(80f, attribute.Value, "single slot clears");

        var disposed = new Refactor.Gas.Attribute<FormulaFloat, float>(10f, formula);
        disposed.Dispose();
        var disposeRejected = false;
        try
        {
            _ = disposed.Value;
        }
        catch (ObjectDisposedException)
        {
            disposeRejected = true;
        }
        Equal(true, disposeRejected, "disposed attribute rejects access");
    }

    private static void TestInvalidBytecode()
    {
        using var negative = Formulas.CreateFloat();
        var negativeRejected = false;
        try
        {
            negative.LoadSlot(-1);
        }
        catch (ArgumentOutOfRangeException)
        {
            negativeRejected = true;
        }
        Equal(true, negativeRejected, "negative slot rejected");

        using var underflow = Formulas.CreateFloat();
        underflow.LoadBase();
        underflow.Add();
        var underflowRejected = false;
        try
        {
            underflow.Build();
        }
        catch (InvalidOperationException)
        {
            underflowRejected = true;
        }
        Equal(true, underflowRejected, "stack underflow rejected");
    }

    private static void Equal<T>(T expected, T actual, string name) where T : IEquatable<T>
    {
        _checks++;
        if (!expected.Equals(actual))
            throw new InvalidOperationException($"{name}: expected {expected}, got {actual}");
    }
}
