using System;

namespace Refactor.Gas
{
    public enum OpCode : byte
    {
        LoadBase = 0,

        LoadSlot = 1,

        LoadConstant = 2,

        Add = 3,

        Multiply = 4,

        Subtract = 5,

        Divide = 6
    }

    public interface IFormula<T> where T : struct
    {
        int SlotCount { get; }
        T Calculate(T baseValue, ReadOnlySpan<T> slots);
    }
}