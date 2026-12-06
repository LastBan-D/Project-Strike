using ProjectStrike.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ProjectStrike.UI
{
    public class MenuController : MonoBehaviour
    {
        [SerializeField] private string gameplaySceneName = "TrainingRange";

        private void Start()
        {
            Button playButton = GameObject.Find("PlayButton") != null
                ? GameObject.Find("PlayButton").GetComponent<Button>()
                : null;

            if (playButton != null)
            {
                playButton.onClick.AddListener(PlayGame);
            }

            Button quitButton = GameObject.Find("QuitButton") != null
                ? GameObject.Find("QuitButton").GetComponent<Button>()
                : null;

            if (quitButton != null)
            {
                quitButton.onClick.AddListener(QuitGame);
            }
        }

        public void PlayGame()
        {
            MatchScore.Reset();
            SceneManager.LoadScene(gameplaySceneName);
        }

        public void QuitGame()
        {
            Application.Quit();
        }
    }
}
