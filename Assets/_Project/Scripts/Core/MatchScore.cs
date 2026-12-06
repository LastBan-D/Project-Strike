using UnityEngine;

namespace ProjectStrike.Core
{
    public static class MatchScore
    {
        public static int AttackersWins { get; private set; }
        public static int DefendersWins { get; private set; }

        public static void AddWin(Team winner)
        {
            if (winner == Team.Attackers)
            {
                AttackersWins++;
            }
            else if (winner == Team.Defenders)
            {
                DefendersWins++;
            }
        }

        public static void Reset()
        {
            AttackersWins = 0;
            DefendersWins = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlay()
        {
            Reset();
        }
    }
}
