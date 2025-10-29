using UnityEngine;

namespace Section
{

    public class ParticleFX : MonoBehaviour
    {
        [SerializeField] private float m_LifeTime;
        private float m_CurrentLifeTime;
        private ParticleFXsPool m_Pool;

        private void OnEnable()
        {
            m_CurrentLifeTime = m_LifeTime;
        }
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {
            if (m_CurrentLifeTime <= 0)
            {
                //Realease
                m_Pool.Release(this);
            }
            m_CurrentLifeTime -= Time.deltaTime;
        }

        public void SetPool(ParticleFXsPool pool)
        {
            m_Pool = pool; //Gọi sau khi ParticleFx được Spawn
        }
    }
}
