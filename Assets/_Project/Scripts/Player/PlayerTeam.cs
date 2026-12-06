using ProjectStrike.Core;
using ProjectStrike.GameMode;
using UnityEngine;

namespace ProjectStrike.Player
{
    public class PlayerTeam : MonoBehaviour
    {
        [SerializeField] private Team team = Team.Attackers;

        public Team Team
        {
            get
            {
                return RoundManager.Instance != null
                    ? RoundManager.Instance.PlayerTeam
                    : team;
            }
        }
    }
}
