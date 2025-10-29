using UnityEngine;
using TMPro;
using System;
using UnityEngine.UI;

namespace Section
{


    public class GameplayPanel : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI m_TxtScore;
        [SerializeField] private Image m_ImgHpBar;

        private void OnEnable()
        {
            GameManager.Instance.onnScoreChanged += OnScoreChanged;
            SpawnManager.Instance.Player.OnHPChanged += OnHpChanged;
        }

        private void Disable()
        {
            GameManager.Instance.onnScoreChanged -= OnScoreChanged;
            SpawnManager.Instance.Player.OnHPChanged -= OnHpChanged;
        }

        private void OnHpChanged(int curHp, int maxHp)
        {
            m_ImgHpBar.fillAmount = curHp * 1f / maxHp; //fillamount có min = 0, max = 1
        }

        public void BtnPause_Pressed()
        {
            GameManager.Instance.Pause();
        }
        

        internal void DisplayResult(bool m_Win)
        {
            throw new NotImplementedException();
        }
        private void OnScoreChanged(int score)
        {
            m_TxtScore.text = "SCORE: " + score;
        }
    }
}
