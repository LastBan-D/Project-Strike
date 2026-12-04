using System.Collections.Generic;
using UnityEngine;

namespace ProjectStrike.Exercises
{
    public class CollectionsExercise : MonoBehaviour
    {
        [SerializeField] private int[] hitDamage = { 10, 25, 40, 5 };
        [SerializeField] private int ammo = 17;
        [SerializeField] private int magazineSize = 30;
        [SerializeField] private int reserve = 45;

        private void Start()
        {
            List<int> hits = new List<int>(hitDamage);
            int totalDamage = 0;

            foreach (int damage in hits)
            {
                totalDamage += damage;
            }

            Debug.Log($"[Week 5] Hits: {hits.Count}, total damage: {totalDamage}");

            int emptyTotal = SumDamage(new List<int>());
            Debug.Log($"[Week 5] Empty list total: {emptyTotal}");

            int missing = Mathf.Max(0, magazineSize - ammo);
            int loaded = Mathf.Min(missing, reserve);
            int ammoAfterReload = ammo + loaded;

            Debug.Log($"[Week 5] Reload: {ammo}/{magazineSize} + {reserve} reserve => {ammoAfterReload}/{magazineSize}, reserve {reserve - loaded}");
        }

        private static int SumDamage(List<int> hits)
        {
            int total = 0;

            for (int i = 0; i < hits.Count; i++)
            {
                total += hits[i];
            }

            return total;
        }
    }
}
