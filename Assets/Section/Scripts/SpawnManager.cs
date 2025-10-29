using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Section
{
    [System.Serializable]
    public class EnemiesPool
    {
        public EnemyController prefab;
        public List<EnemyController> inactiveObjs; // Chứa các Enemy đã chết hoặc chưa sử dụng
        public List<EnemyController> activeObjs; // Các Enemy đang hoạt động trên Scence
        public EnemyController Spawn(Vector3 position, Transform parent)
        {
            if (inactiveObjs.Count == 0)
            {
                EnemyController newObj = GameObject.Instantiate(prefab, parent);
                newObj.transform.position = position;
                activeObjs.Add(newObj);
                return newObj;
            }
            else
            {
                EnemyController oldObj = inactiveObjs[0];
                oldObj.gameObject.SetActive(true);
                oldObj.transform.SetParent(parent);
                oldObj.transform.position = position;
                activeObjs.Add(oldObj);
                inactiveObjs.RemoveAt(0);
                return oldObj;
            }
        }
        public void Release(EnemyController obj)
        {
            if (activeObjs.Contains(obj))
            {
                activeObjs.Remove(obj);
                inactiveObjs.Add(obj);
                obj.gameObject.SetActive(false);
            }
        }

        public void Clear()
        {
            foreach (var obj in activeObjs)
            {
                if (obj != null)
                    GameObject.Destroy(obj.gameObject);
            }
            activeObjs.Clear();

            foreach (var obj in inactiveObjs)
            {
                if (obj != null)
                    GameObject.Destroy(obj.gameObject);
            }
            inactiveObjs.Clear();
        }


    }

    [System.Serializable]
    public class ProjectilesPool
    {
        public ProjectileController prefab;
        public List<ProjectileController> inactiveObjs; // Chứa các Enemy đã chết hoặc chưa sử dụng
        public List<ProjectileController> activeObjs; // Các Enemy đang hoạt động trên Scence
        public ProjectileController Spawn(Vector3 position, Transform parent)
        {
            if (inactiveObjs.Count == 0)
            {
                ProjectileController newObj = GameObject.Instantiate(prefab, parent);
                newObj.transform.position = position;
                activeObjs.Add(newObj);
                return newObj;
            }
            else
            {
                ProjectileController oldObj = inactiveObjs[0];
                oldObj.gameObject.SetActive(true);
                oldObj.transform.SetParent(parent);
                oldObj.transform.position = position;
                activeObjs.Add(oldObj);
                inactiveObjs.RemoveAt(0);
                return oldObj;
            }
        }
        public void Release(ProjectileController obj)
        {
            if (activeObjs.Contains(obj))
            {
                activeObjs.Remove(obj);
                inactiveObjs.Add(obj);
                obj.gameObject.SetActive(false);
            }
        }

        public void Clear()
        {
            foreach (var obj in activeObjs)
            {
                if (obj != null)
                    GameObject.Destroy(obj.gameObject);
            }
            activeObjs.Clear();

            foreach (var obj in inactiveObjs)
            {
                if (obj != null)
                    GameObject.Destroy(obj.gameObject);
            }
            inactiveObjs.Clear();
        }

    }
    
    [System.Serializable]
    public class ParticleFXsPool
    {
        public ParticleFX prefab;
        public List<ParticleFX> inactiveObjs; // Chứa các Enemy đã chết hoặc chưa sử dụng
        public List<ParticleFX> activeObjs; // Các Enemy đang hoạt động trên Scence
        public ParticleFX Spawn(Vector3 position, Transform parent)
        {
            if (inactiveObjs.Count == 0)
            {
                ParticleFX newObj = GameObject.Instantiate(prefab, parent);
                newObj.transform.position = position;
                activeObjs.Add(newObj);
                return newObj;
            }
            else
            {
                ParticleFX oldObj = inactiveObjs[0];
                oldObj.gameObject.SetActive(true);
                oldObj.transform.SetParent(parent);
                oldObj.transform.position = position;
                activeObjs.Add(oldObj);
                inactiveObjs.RemoveAt(0);
                return oldObj;
            }
        }
        public void Release(ParticleFX obj)
        {
            if (activeObjs.Contains(obj))
            {
                activeObjs.Remove(obj);
                inactiveObjs.Add(obj);
                obj.gameObject.SetActive(false);
            }
        }
        
        public void Clear()
        {
            foreach (var obj in activeObjs)
            {
                if (obj != null)
                    GameObject.Destroy(obj.gameObject);
            }
            activeObjs.Clear();

            foreach (var obj in inactiveObjs)
            {
                if (obj != null)
                    GameObject.Destroy(obj.gameObject);
            }
            inactiveObjs.Clear();
        }


    }
    public class SpawnManager : MonoBehaviour
    {
        private static SpawnManager m_Instance;
        public static SpawnManager Instance
        {
            get
            {
                if (m_Instance == null)
                    m_Instance = FindAnyObjectByType<SpawnManager>();
                return m_Instance; 
            }
        }
        [SerializeField] private bool m_Active;
        // [SerializeField] private EnemyController m_EnemyPrefabs;
        [SerializeField] private EnemiesPool m_EnemiesPool;
        [SerializeField] private ProjectilesPool m_PlayerProjectilesPool;
        [SerializeField] private ProjectilesPool m_EnemyProjectilesPool;
        [SerializeField] private int m_MinTotalEnemies;
        [SerializeField] private int m_MaxTotalEnemies;
        [SerializeField] private float m_EnemySpawnInterval;
        [SerializeField] private EnemyPath[] m_Paths;
        [SerializeField] private int m_TotalGroups;
        [SerializeField] private ParticleFXsPool m_HitFXsPool;
        [SerializeField] private ParticleFXsPool m_ShootingFXsPool;
        [SerializeField] private PlayerController m_PlayerControllerPrefab;

        public PlayerController Player => m_Player;

        private bool m_IsSpawningEnemies;
        private PlayerController m_Player;

        private void Awake() //Hàm đầu tiên gọi khi Gameplay
        {
            if (m_Instance == null)
                m_Instance = this;
            else if (m_Instance != this)
                Destroy(gameObject); //Đảm bảo tính duy nhất

        }

        public void StartBattle()
        {
            if (m_Player == null)
                m_Player = Instantiate(m_PlayerControllerPrefab);
            m_Player.transform.position = Vector3.zero;
            StartCoroutine(IESpawnGroups(m_TotalGroups));
        }
        private IEnumerator IESpawnGroups(int pGroups)
        {
            m_IsSpawningEnemies = true; //Nếu true = đang Spawn Enemies, flase = đã Spawn xong Enemies
            for (int i = 0; i < pGroups; i++)
            {
                int totalEnemies = Random.Range(m_MinTotalEnemies, m_MaxTotalEnemies);
                EnemyPath path = m_Paths[Random.Range(0, m_Paths.Length)];
                yield return StartCoroutine(IESpawnEnemies(totalEnemies, path));
                if (i < pGroups - 1)
                    yield return new WaitForSeconds(3f);
            }

            m_IsSpawningEnemies = false;
        }

        private IEnumerator IESpawnEnemies(int totalEnemies, EnemyPath path)
        {

            for (int i = 0; i < totalEnemies; i++)
            {
                yield return new WaitUntil(() => m_Active);
                yield return new WaitForSeconds(m_EnemySpawnInterval);
                // EnemyController enemy = Instantiate(m_EnemyPrefabs, path.WayPoints[0].position, Quaternion.identity);
                EnemyController enemy = m_EnemiesPool.Spawn(path.WayPoints[0].position, transform);
                enemy.Init(path.WayPoints);

            }
        }

        public void ReleaseEnemy(EnemyController obj)
        {
            m_EnemiesPool.Release(obj);
        }

        public void ReleaseEnemyController(EnemyController enemy)
        {
            m_EnemiesPool.Release(enemy);
        }

        public ProjectileController SpawnEnemyProjectile(Vector3 position)
        {
            ProjectileController obj = m_EnemyProjectilesPool.Spawn(position, transform);
            obj.SetFromPlayer(false);
            return obj;
        }

        public void ReleaseEnemyProjectile(ProjectileController projectile)
        {
            m_EnemyProjectilesPool.Release(projectile);
        }
        
        public ProjectileController SpawnPlayerProjectile(Vector3 position)
        {
            ProjectileController obj = m_PlayerProjectilesPool.Spawn(position, transform);
            obj.SetFromPlayer(true);
            return obj;
        }

        public void ReleasePlayerProjectile(ProjectileController projectile)
        {
            m_PlayerProjectilesPool.Release(projectile);
        }

        public ParticleFX SpawnHitFX(Vector3 position)
        {
            ParticleFX fx = m_HitFXsPool.Spawn(position, transform); //Trả về 1 ParticleFx sau khi được Spawn
            fx.SetPool(m_HitFXsPool);
            return fx;
        }

        public void ReleaseHitFX(ParticleFX obj)
        {
            m_HitFXsPool.Release(obj);
        }

        public ParticleFX SpawnShootingFX(Vector3 position)
        {
            ParticleFX fx = m_ShootingFXsPool.Spawn(position, transform); //Trả về 1 ParticleFx sau khi được Spawn
            fx.SetPool(m_ShootingFXsPool);
            return fx;
        }

        public void ReleaseShootingFX(ParticleFX obj)
        {
            m_ShootingFXsPool.Release(obj);
        }

        public bool IsClear() //Trả về true khi không có Enemy nào
        {
            if (m_IsSpawningEnemies || m_EnemiesPool.activeObjs.Count > 0)
                return false;
            return true;
        }

        public void Clear() //Xóa tất cả như Enemy, Projectile, FX
        {
            m_EnemiesPool.Clear();
            m_EnemyProjectilesPool.Clear();
            m_PlayerProjectilesPool.Clear();
            m_HitFXsPool.Clear();
            m_ShootingFXsPool.Clear();
            StopAllCoroutines(); //Dừng toàn bộ Coroutine đang chạy trong Script
        }

        // private IEnumerator IETestCoroutine() 
        // {
        //     for (int i = 0; i < 5; i++)
        //     {
        //         yield return new WaitUntil(() => m_Active); //Trả về true or flase
        //         Debug.Log(i);
        //         yield return new WaitForSeconds(1f); // Tiến trình đợi 1s mới tiếp tục
        //     }
        // }
    }
}