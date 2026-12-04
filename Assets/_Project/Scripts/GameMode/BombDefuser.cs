using System.Collections;
using ProjectStrike.Core;
using UnityEngine;

namespace ProjectStrike.GameMode
{
    public class BombDefuser : MonoBehaviour
    {
        [SerializeField] private Bomb bomb;
        [SerializeField] private float reactionDelay = 8f;
        [SerializeField] private float defuseDuration = 5f;
        [SerializeField] private float maxDistance = 8f;

        private float timer;
        private bool started;

        private void Update()
        {
            if (bomb == null || !bomb.IsPlanted || started)
            {
                return;
            }

            if (RoundManager.Instance != null && RoundManager.Instance.State != RoundState.BombPlanted)
            {
                return;
            }

            if (Vector3.Distance(transform.position, bomb.transform.position) > maxDistance)
            {
                return;
            }

            timer += Time.deltaTime;
            if (timer >= reactionDelay)
            {
                started = true;
                StartCoroutine(DefuseRoutine());
            }
        }

        private IEnumerator DefuseRoutine()
        {
            yield return new WaitForSeconds(defuseDuration);

            if (bomb != null && bomb.IsPlanted)
            {
                bomb.Defuse();
            }
        }

        private void OnDestroy()
        {
            StopAllCoroutines();
        }
    }
}
