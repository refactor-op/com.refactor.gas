#nullable enable
using System;
using System.Buffers;

namespace Refactor.Gas
{
    public class Attribute<TFormula, TValue> : IDisposable
        where TFormula : struct, IFormula<TValue>
        where TValue : struct
    {
        private readonly TFormula _formula;
        private TValue _base;
        private TValue[]? _slots;
        private TValue _cached;
        private bool _dirty;

        public Attribute(TValue @base, TFormula formula)
        {
            _base     = @base;
            _formula = formula;
            _slots   = ArrayPool<TValue>.Shared.Rent(_formula.SlotCount);
            Array.Clear(_slots, 0, _formula.SlotCount);
            _cached = default;
            _dirty  = true;
        }

        private TValue[] Slots => _slots ?? throw new ObjectDisposedException(GetType().Name);

        public TValue Value
        {
            get
            {
                if (!_dirty) return _cached;
                _cached = _formula.Calculate(_base, Slots.AsSpan(0, _formula.SlotCount));
                _dirty  = false;

                return _cached;
            }
        }

        #region Base
        
        public TValue Base => _base;

        public void SetBase(TValue value)
        {
            _base  = value;
            _dirty = true;
        }

        #endregion

        #region Slot

        public TValue this[int index]
        {
            get => Slots[index];
            set
            {
                Slots[index] = value;
                _dirty        = true;
            }
        }

        public TValue GetSlot(int slotIndex) => this[slotIndex];

        public void SetSlot(int slotIndex, TValue value) => this[slotIndex] = value;

        public void ClearSlot(int slotIndex) => this[slotIndex] = default;
        
        public void ClearSlots()
        {
            Array.Clear(Slots, 0, _formula.SlotCount);
            _dirty = true;
        }
        
        #endregion

        public void Dispose()
        {
            var slots = _slots;
            if (slots == null) return;
            ArrayPool<TValue>.Shared.Return(slots, clearArray: true);
            _slots = null;
        }
    }
}
