using System;
using UnityEngine;

namespace Section
{

    public class PlayerController : MonoBehaviour
    {
        public Action<int, int> OnHPChanged;

        [SerializeField] private float m_MoveSpeed; // 
        [SerializeField] private ProjectileController m_Projectile;
        [SerializeField] private Transform m_FiringPoint; // Vị trí Projectile được bắn ra
        [SerializeField] private float m_FiringCooldown; // Tốc độ Projectile
        [SerializeField] private int m_Hp;

        private int m_CurrentHp;

        private float m_TempCooldown;
        // private SpawnManager m_SpawnManager;
        // private GameManager m_GameManager;
        // private AudioManager m_AudioManager;
        void Start()
        {
            m_CurrentHp = m_Hp;
            if (OnHPChanged != null)
                OnHPChanged(m_CurrentHp, m_Hp);
            // m_SpawnManager = FindAnyObjectByType<SpawnManager>();
            // m_GameManager = FindAnyObjectByType<GameManager>();
            // m_AudioManager = FindAnyObjectByType<AudioManager>();
        }

        // Update is called once per frame
        void Update()
        {
            if (!GameManager.Instance.IsActive())
                return;

            float horizontal = Input.GetAxis("Horizontal"); //Test (Left, Right - A, D)
            float vertical = Input.GetAxis("Vertical"); // (Up, Down - W, S)
            Vector2 direction = new Vector2(horizontal, vertical);
            transform.Translate(direction * Time.deltaTime * m_MoveSpeed); // Direction * thời gian update(1 frame) * giá trị vận tốc

            if (Input.GetKey(KeyCode.Space))
            {
                if (m_TempCooldown <= 0)
                {
                    Fire();
                    m_TempCooldown = m_FiringCooldown; //Reset về Default cho lần Fire tiếp theo
                } // Nếu tốc độ Projectile <=0 thì mới được bắn
            }
            m_TempCooldown -= Time.deltaTime; // Cooldown - Real time (đếm ngược thời gian hồi Projectile)
        }
        private void Fire()
        {
            ProjectileController projectile = SpawnManager.Instance.SpawnPlayerProjectile(m_FiringPoint.position); // Tạo bản sao cho Projectile, xuất hiện tại m_FiringPoint, góc mặc định và không thuộc parent nào
            projectile.Fire();

            SpawnManager.Instance.SpawnShootingFX(m_FiringPoint.position); //Set ShootingFx ở FiringPoint
            AudioManager.Instance.PlayLaserSFX();
        }

        public void Hit(int damage)
        {
            m_CurrentHp -= damage;
            if (OnHPChanged != null)
                OnHPChanged(m_CurrentHp, m_Hp);
            if (m_CurrentHp <= 0)
            {
                Destroy(gameObject);

                GameManager.Instance.Gameover(false);
                AudioManager.Instance.PlayExplosionSFX();
            }
            AudioManager.Instance.PlayHitSFX();
        }





        // private void OnTriggerEnter2D(Collider2D collision)
        // {
        //     if (collision.gameObject.CompareTag("Enemy"))
        //     {

        //         EnemyController enemy;
        //         if (collision.gameObject.TryGetComponent(out enemy))
        //         {
        //             Hit(1); 
        //         }

        //         // Hiệu ứng va chạm
        //         Vector3 hitPos = collision.ClosestPoint(transform.position);
        //         SpawnManager.Instance.SpawnHitFX(hitPos);


        //     }
        // }

    }
}
