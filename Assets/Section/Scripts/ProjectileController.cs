using System;
using UnityEngine;

namespace Section
{


    public class ProjectileController : MonoBehaviour
    {
        [SerializeField] private float m_MoveSpeed;
        [SerializeField] private Vector2 m_Direction;
        [SerializeField] private int m_Damage;

        private bool m_FromPlayer;
        // private SpawnManager m_SpawnManager;
        private float m_LifeTime;
        void Start()
        {
            // m_SpawnManager = FindAnyObjectByType<SpawnManager>();
        }

        // Update is called once per frame
        void Update()
        {
            transform.Translate(m_Direction * Time.deltaTime * m_MoveSpeed);

            if (m_LifeTime <= 0)
                Release();
            m_LifeTime -= Time.deltaTime;
        }
        public void Fire()
        {
            // Destroy(gameObject, 10f);
            m_LifeTime = 10f;

        }

        private void Release()
        {
            if (m_FromPlayer)
                SpawnManager.Instance.ReleasePlayerProjectile(this);
            else
                SpawnManager.Instance.ReleaseEnemyProjectile(this);
        }

        public void SetFromPlayer(bool value)
        {
            m_FromPlayer = value;
        }

        // private void OnCollisionEnter2D(Collision2D collision) //Kiểm tra 2 object va chạm với nhau
        // {
        //     Debug.Log(collision.gameObject.name);
        // }

        private void OnTriggerEnter2D(Collider2D collision) //Trigger chỉ kiểm tra có va chạm hay không, không kiểm tra va chạm vật lý
        {
            Debug.Log("Trigger " + collision.gameObject.name);

            if (collision.gameObject.CompareTag("Enemy"))
            {
                if (m_FromPlayer)
                    SpawnManager.Instance.ReleasePlayerProjectile(this);
                else
                    SpawnManager.Instance.ReleaseEnemyProjectile(this);
                // Release(); // Hủy projectile sau khi va chạm

                Vector3 hitPos = collision.ClosestPoint(transform.position); //Lấy vị trí Projectile va chạm với Enemy
                SpawnManager.Instance.SpawnHitFX(hitPos);

                EnemyController enemy;
                collision.gameObject.TryGetComponent(out enemy);
                enemy.Hit(m_Damage);
            }

            if (collision.gameObject.CompareTag("Player"))
            {
                if (m_FromPlayer)
                    SpawnManager.Instance.ReleasePlayerProjectile(this);
                else
                    SpawnManager.Instance.ReleaseEnemyProjectile(this); // Hủy projectile sau khi va chạm

                Vector3 hitPos = collision.ClosestPoint(transform.position); //Lấy vị trí Projectile va chạm với Player
                SpawnManager.Instance.SpawnHitFX(hitPos);

                PlayerController player;
                collision.gameObject.TryGetComponent(out player);
                player.Hit(m_Damage);
            }
        }

    }
}
