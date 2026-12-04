using ProjectStrike.Core;
using UnityEngine;

namespace ProjectStrike.Exercises
{
    public class ConditionsExercise : MonoBehaviour
    {
        [SerializeField] private int health = 100;
        [SerializeField] private int ammo = 30;
        [SerializeField] private bool isReloading;

        private void Start()
        {
            Debug.Log($"[Week 4] Alive: {GameRules.IsAlive(health)}");
            Debug.Log($"[Week 4] Weapon state: {GameRules.GetWeaponState(ammo, isReloading)}");

            Debug.Log("[Week 4] " + GameRules.GetRoundResult(false, false, 90f, 1, 2));
            Debug.Log("[Week 4] " + GameRules.GetRoundResult(false, true, 20f, 1, 1));
            Debug.Log("[Week 4] " + GameRules.GetRoundResult(true, false, 5f, 1, 1));
            Debug.Log("[Week 4] " + GameRules.GetRoundResult(false, false, 0f, 1, 1));
            Debug.Log("[Week 4] " + GameRules.GetRoundResult(false, false, 40f, 0, 2));
            Debug.Log("[Week 4] " + GameRules.GetRoundResult(false, false, 40f, 1, 0));
        }
    }
}
