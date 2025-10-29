using UnityEngine;

namespace Section
{


    public class HomePanel : MonoBehaviour
    {
        // private GameManager m_GameManager;
        void Start()
        {
            // m_GameManager = FindAnyObjectByType<GameManager>();
        }

        public void BtnPlay_Pressed()
        {
            GameManager.Instance.Play();
        }
    }
}
