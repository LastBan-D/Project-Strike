using System;
using UnityEngine;

namespace ProjectStrike.Core
{
    public class Health
    {
        public int Max { get; private set; }
        public int Current { get; private set; }
        public bool IsAlive { get { return Current > 0; } }

        public event Action<int, int> Changed;

        public Health(int max)
        {
            Max = Mathf.Max(1, max);
            Current = Max;
        }

        public void TakeDamage(int amount)
        {
            if (amount <= 0 || !IsAlive)
            {
                return;
            }

            Current = Mathf.Max(0, Current - amount);
            NotifyChanged();
        }

        public void Heal(int amount)
        {
            if (amount <= 0 || !IsAlive)
            {
                return;
            }

            Current = Mathf.Min(Max, Current + amount);
            NotifyChanged();
        }

        public void Reset()
        {
            Current = Max;
            NotifyChanged();
        }

        private void NotifyChanged()
        {
            if (Changed != null)
            {
                Changed(Current, Max);
            }
        }
    }
}
