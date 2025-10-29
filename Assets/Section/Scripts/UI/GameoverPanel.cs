using UnityEngine;
using TMPro;

namespace Section
{

    public class GameoverPanel : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI m_TxtResult;
        [SerializeField] private TextMeshProUGUI m_TxtHighScore;
        // private GameManager m_GameManager;
        void Start()
        {
            // m_GameManager = FindAnyObjectByType<GameManager>();
        }

        public void BtnHome_Pressed()
        {
            GameManager.Instance.Home();
        }

        public void DisplayHighScore(int score)
        {
            m_TxtHighScore.text = "HIGHSCORE: " + score;
        }

        public void DisplayResult(bool isWin)
        {
            if (isWin)
                m_TxtResult.text = "YOU WIN";
            else
                m_TxtResult.text = "YOU LOSE";
        }
    }
}
