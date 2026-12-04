using ProjectStrike.Core;
using UnityEngine;

namespace ProjectStrike.Player
{
    public class PlayerTeam : MonoBehaviour
    {
        [SerializeField] private Team team = Team.Attackers;

        public Team Team { get { return team; } }
    }
}
