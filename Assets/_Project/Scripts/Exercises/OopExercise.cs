using ProjectStrike.Core;
using UnityEngine;

namespace ProjectStrike.Exercises
{
    public class OopExercise : MonoBehaviour
    {
        private void Start()
        {
            Health health = new Health(100);
            health.TakeDamage(30);
            health.TakeDamage(90);
            Debug.Log($"[Week 6] Health: {health.Current}/{health.Max}, alive: {health.IsAlive}");
            health.TakeDamage(10);
            Debug.Log($"[Week 6] Health after hit on dead target: {health.Current}");

            AmmoMagazine magazine = new AmmoMagazine(30, 45);
            for (int i = 0; i < 20; i++)
            {
                magazine.TryConsume();
            }

            int loaded = magazine.Reload();
            Debug.Log($"[Week 6] Reload loaded {loaded}, ammo {magazine.Ammo}/{magazine.MagazineSize}, reserve {magazine.Reserve}");

            loaded = magazine.Reload();
            Debug.Log($"[Week 6] Second reload loaded {loaded}");

            RoundTimer timer = new RoundTimer(2f);
            timer.Start();
            timer.Tick(1.5f);
            Debug.Log($"[Week 6] Timer remaining: {timer.Remaining:F1}");
            timer.Tick(1f);
            Debug.Log($"[Week 6] Timer expired: {timer.IsExpired}, running: {timer.IsRunning}");
        }
    }
}
