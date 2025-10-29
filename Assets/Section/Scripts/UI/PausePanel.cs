using UnityEngine;

namespace Section
{


    public class PausePanel : MonoBehaviour
    {
        // private GameManager m_GameManager;
        void Start()
        {
            // m_GameManager = FindAnyObjectByType<GameManager>();
        }

        public void BtnHome_Pressed()
        {
            GameManager.Instance.Home();
        }

        public void BtnContinue_Pressed()
        {
            GameManager.Instance.Continue();
        }

    }
}
