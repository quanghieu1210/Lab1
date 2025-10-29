using System;
using UnityEngine;

namespace Section
{


    public class EnemyController : MonoBehaviour
    {
        [SerializeField] private float m_MoveSpeed;
        [SerializeField] private Transform[] m_WayPoints; // Lộ trình di chuyển của Enemy, khai báo mảng vì cần có nhiều Way Point cần đến
        [SerializeField] private ProjectileController m_Projectile;
        [SerializeField] private Transform m_FiringPoint; // Vị trí Projectile được bắn ra
        [SerializeField] private float m_MinFiringCooldown; // Tốc độ Projectile
        [SerializeField] private float m_MaxFiringCooldown;
        [SerializeField] private int m_Hp;

        private int m_CurrentHp;
        private float m_TempCooldown;
        private int m_CurrentWayPointIndex; //Giá trị lưu đích đến của Enemy
        private bool m_Active;
        // private SpawnManager m_SpawnManager;
        // private GameManager m_GameManager;
        // private AudioManager m_AudioManager;
        void Start()
        {
            // m_SpawnManager = FindAnyObjectByType<SpawnManager>(); // Duyệt tất cả Object ở Scence rồi lấy SpawnManager
            // m_GameManager = FindAnyObjectByType<GameManager>();
            // m_AudioManager = FindAnyObjectByType<AudioManager>();
        }

        // Update is called once per frame
        void Update()
        {
            if (!m_Active)
            return;

            int nextWayPoint = m_CurrentWayPointIndex + 1;
            if (nextWayPoint > m_WayPoints.Length - 1)
                nextWayPoint = 0; // Next point > current point thì quay lại điểm đầu tiên để return

            transform.position = Vector3.MoveTowards(transform.position, m_WayPoints[nextWayPoint].position, m_MoveSpeed * Time.deltaTime);
            if (transform.position == m_WayPoints[nextWayPoint].position)
                m_CurrentWayPointIndex = nextWayPoint; // Khi Enemy đến đúng Way Point tiếp theo thì cập nhật lại số Way Point hiện tại

            Vector3 direction = m_WayPoints[nextWayPoint].position - transform.position; // Tính hướng di chuyển từ vị trí hiện tại đến waypoint kế tiếp
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg; // Dùng hàm Atan2 để tính góc xoay (radians) giữa trục X và vector hướng, rồi đổi sang độ (degrees) để dễ dùng trong Unity.
            transform.rotation = Quaternion.AngleAxis(angle + 90, Vector3.forward); // Xoay đối tượng theo góc vừa tính, quanh trục Z (Vector3.forward), Thêm +90 để điều chỉnh hướng nếu mặc định quay lên trên thay vì sang phải.


            if (m_TempCooldown <= 0)
            {
                Fire();
                m_TempCooldown = UnityEngine.Random.Range(m_MinFiringCooldown, m_MaxFiringCooldown); //Reset về Default cho lần Fire tiếp theo
            } // Nếu tốc độ Projectile <=0 thì mới được bắn
            m_TempCooldown -= Time.deltaTime;
        } // Giúp enemy xoay mặt theo hướng di chuyển đến waypoint kế tiếp

        public void Init(Transform[] wayPoints)
        {
            m_WayPoints = wayPoints;
            m_Active = true; // Khi enemy được init thì Active = true
            transform.position = wayPoints[0].position;
            m_TempCooldown = UnityEngine.Random.Range(m_MinFiringCooldown, m_MaxFiringCooldown);
            m_CurrentHp = m_Hp;
        }

        private void Fire()
        {
             ProjectileController projectile = SpawnManager.Instance.SpawnEnemyProjectile(m_FiringPoint.position);
            // ProjectileController projectile = Instantiate(m_Projectile, m_FiringPoint.position, Quaternion.identity, null); // Tạo bản sao cho Projectile, xuất hiện tại m_FiringPoint, góc mặc định và không thuộc parent nào
            projectile.Fire();
            AudioManager.Instance.PlayPlasmaSFX();
        }
    
        public void Hit(int damage)
        {
            m_CurrentHp -= damage;
            if (m_CurrentHp <= 0)
            {
                // Destroy(gameObject);
                SpawnManager.Instance.ReleaseEnemy(this);
                // m_GameManager.AddScore(1);
                GameManager.Instance.AddScore(1);
                AudioManager.Instance.PlayExplosionSFX();
            }
            AudioManager.Instance.PlayHitSFX();
        }
    }
}
