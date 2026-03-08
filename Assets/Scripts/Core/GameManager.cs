using UnityEngine;
using UnityEngine.SceneManagement;

namespace MansionOfAlice.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public int currentStage = 1;
        public bool isGameOver = false;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void GameOver()
        {
            if (isGameOver) return;
            
            isGameOver = true;
            Debug.Log("Game Over! Show Results.");
            // 결과창 UI 등 출력
        }

        public void RestartRun()
        {
            isGameOver = false;
            currentStage = 1;

            // 스테이지 씬 처음부터 다시 로드 (씬 이름은 임시)
            SceneManager.LoadScene("GameScene");
        }
    }
}
