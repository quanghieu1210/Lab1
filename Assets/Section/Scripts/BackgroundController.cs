using UnityEngine;

namespace Section
{


    public class BackgroundController : MonoBehaviour
    {
        [SerializeField] private Material m_BigStarsBg;
        [SerializeField] private Material m_MediumStarsBg;
        [SerializeField] private Material m_NebulaBg;
        [SerializeField] private float m_BigStarsBgScrollSpeed;
        [SerializeField] private float m_MediumStarsBgScrollSpeed;
        [SerializeField] private float m_NebulaBgScrollSpeed;

        private int m_MainTexId;
        void Start()
        {
          m_MainTexId = Shader.PropertyToID("_MainTex");
        }

        // Update is called once per frame
        void Update()
        {
            Vector2 offset = m_BigStarsBg.GetTextureOffset(m_MainTexId); //Lấy offset
            offset += new Vector2(0, m_BigStarsBgScrollSpeed * Time.deltaTime);
            m_BigStarsBg.SetTextureOffset(m_MainTexId, offset);

            offset = m_MediumStarsBg.GetTextureOffset(m_MainTexId); 
            offset += new Vector2(0, m_MediumStarsBgScrollSpeed * Time.deltaTime);
            m_MediumStarsBg.SetTextureOffset(m_MainTexId, offset);

            offset = m_NebulaBg.GetTextureOffset(m_MainTexId); 
            offset += new Vector2(0, m_NebulaBgScrollSpeed * Time.deltaTime);
            m_NebulaBg.SetTextureOffset(m_MainTexId, offset);
        }
    }
}
