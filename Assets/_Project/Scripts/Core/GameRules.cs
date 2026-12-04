namespace ProjectStrike.Core
{
    public static class GameRules
    {
        public static bool IsAlive(int health)
        {
            return health > 0;
        }

        public static WeaponState GetWeaponState(int ammo, bool isReloading)
        {
            if (isReloading)
            {
                return WeaponState.Reloading;
            }

            return ammo > 0 ? WeaponState.Ready : WeaponState.Empty;
        }

        public static string GetRoundResult(
            bool bombExploded,
            bool bombDefused,
            float timeRemaining,
            int attackersAlive,
            int defendersAlive)
        {
            if (bombDefused)
            {
                return "Defenders win: bomb defused";
            }

            if (bombExploded)
            {
                return "Attackers win: bomb exploded";
            }

            if (timeRemaining <= 0f)
            {
                return "Defenders win: time expired";
            }

            if (attackersAlive <= 0)
            {
                return "Defenders win: attackers eliminated";
            }

            if (defendersAlive <= 0)
            {
                return "Attackers win: defenders eliminated";
            }

            return "Round in progress";
        }
    }
}
