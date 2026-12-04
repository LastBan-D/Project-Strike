using System;
using UnityEngine;

namespace ProjectStrike.Core
{
    public class AmmoMagazine
    {
        public int MagazineSize { get; private set; }
        public int Ammo { get; private set; }
        public int Reserve { get; private set; }
        public bool IsFull { get { return Ammo >= MagazineSize; } }
        public bool IsEmpty { get { return Ammo <= 0; } }

        public event Action<int, int> Changed;

        public AmmoMagazine(int magazineSize, int reserve)
        {
            MagazineSize = Mathf.Max(1, magazineSize);
            Ammo = MagazineSize;
            Reserve = Mathf.Max(0, reserve);
        }

        public bool TryConsume()
        {
            if (IsEmpty)
            {
                return false;
            }

            Ammo--;
            NotifyChanged();
            return true;
        }

        public int Reload()
        {
            if (IsFull || Reserve <= 0)
            {
                return 0;
            }

            int missing = MagazineSize - Ammo;
            int loaded = Mathf.Min(missing, Reserve);
            Ammo += loaded;
            Reserve -= loaded;
            NotifyChanged();
            return loaded;
        }

        public void AddReserve(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            Reserve += amount;
            NotifyChanged();
        }

        private void NotifyChanged()
        {
            if (Changed != null)
            {
                Changed(Ammo, Reserve);
            }
        }
    }
}
