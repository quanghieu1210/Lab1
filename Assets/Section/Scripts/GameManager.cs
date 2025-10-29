using System;
using UnityEngine;

namespace Section
{
    public enum GameState
    {
        Home,
        GamePlay,
        Pause,
        Gameover

    }

    public class GameManager : MonoBehaviour
    {
        private static GameManager m_Instance;
        public static GameManager Instance
        {
            get
            {
                if (m_Instance == null)
                    m_Instance = FindAnyObjectByType<GameManager>();
                return m_Instance; //Tránh trường hợp Awake chưa kịp chạy đã có tiến trình khác chạy trước
            }
        }

        public Action<int> onnScoreChanged;

        [SerializeField] private HomePanel m_HomePanel;
        [SerializeField] private GameplayPanel m_GamePlayPanel;
        [SerializeField] private PausePanel m_PausePanel;
        [SerializeField] private GameoverPanel m_GameoverPanel;

        // private AudioManager m_AudioManager;
        // private SpawnManager m_SpawnManager;
        private GameState m_GameState;
        private bool m_Win;
        private int m_Score;

        private void Awake() //Hàm đầu tiên gọi khi Gameplay
        {
            if (m_Instance == null)
                m_Instance = this;
            else if (m_Instance != this)
                Destroy(gameObject); //Đảm bảo tính duy nhất

        }
        void Start()
        {
            // m_AudioManager = FindAnyObjectByType<AudioManager>();
            // m_SpawnManager = FindAnyObjectByType<SpawnManager>();
            m_HomePanel.gameObject.SetActive(false);
            m_GamePlayPanel.gameObject.SetActive(false);
            m_PausePanel.gameObject.SetActive(false);
            m_GameoverPanel.gameObject.SetActive(false);
            SetState(GameState.Home);
        }


        private void SetState(GameState state)
        {
            m_GameState = state;
            m_HomePanel.gameObject.SetActive(m_GameState == GameState.Home);
            m_GamePlayPanel.gameObject.SetActive(m_GameState == GameState.GamePlay);
            m_PausePanel.gameObject.SetActive(m_GameState == GameState.Pause);
            m_GameoverPanel.gameObject.SetActive(m_GameState == GameState.Gameover);

            if (m_GameState == GameState.Pause)
                Time.timeScale = 0;
            else
                Time.timeScale = 1;

            if (m_GameState == GameState.Home)
                AudioManager.Instance.PlayHomeMusic();
            else
                AudioManager.Instance.PlayBattleMusic();
        }

        public bool IsActive()
        {
            return m_GameState == GameState.GamePlay;
        }

        public void Play()
        {
            SpawnManager.Instance.StartBattle();
            SetState(GameState.GamePlay);
            m_Score = 0;
            if (onnScoreChanged != null)
                onnScoreChanged(m_Score);
        }
        public void Pause()
        {
            SetState(GameState.Pause);
        }
         public void Home()
        {
            SetState(GameState.Home);
            SpawnManager.Instance.Clear();
        }
        public void Continue()
        {
            SetState(GameState.GamePlay);
        }

        public void Gameover(bool win)
        {
            m_Win = win;
            SetState(GameState.Gameover);
            m_GameoverPanel.DisplayResult(m_Win);
            m_GameoverPanel.DisplayHighScore(m_Score);
        }

        public void AddScore(int value)
        {
            m_Score += value;
            if (onnScoreChanged != null)
                onnScoreChanged(m_Score);

            if (SpawnManager.Instance.IsClear())
                Gameover(true); //True = Clear Enemies = win
        }
    }
}
