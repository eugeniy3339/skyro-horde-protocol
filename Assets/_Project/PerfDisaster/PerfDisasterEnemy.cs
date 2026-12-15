using Unity.Profiling;
using UnityEngine;

namespace HordeProtocol.PerfDisaster
{
    public sealed class PerfDisasterEnemy : MonoBehaviour
    {
        private static readonly ProfilerMarker UpdateMarker = new ProfilerMarker("PerfDisaster.EnemyUpdate");

        [SerializeField] private int maxHp = 3;
        [SerializeField] private float hitFlashSeconds = 0.15f;

        private int id;
        private int hp;
        private float lastHitTime = -10f;

        private PerfDisasterSpawner spawner;
        private SpriteRenderer body;
        private Transform turret;

        public Transform transform { get; private set; }

        private void Awake()
        {
            transform = base.transform;
            body = GetComponent<SpriteRenderer>();
            spawner = PerfDisasterSpawner.Instance;
            turret = PerfDisasterTurret.Instance.transform;
        }

        public void Init(int enemyId)
        {
            id = enemyId;
            hp = maxHp;
        }

        public void TakeDamage(int amount)
        {
            hp -= amount;
            lastHitTime = Time.time;

            if (hp <= 0)
            {
                PerfDisasterSpawner spawner = FindAnyObjectByType<PerfDisasterSpawner>();
                ResetAt(spawner.RandomEdgePosition());
            }
        }

        private void ResetAt(Vector3 position)
        {
            transform.position = position;
            hp = maxHp;
        }

        private void Update()
        {
            using (UpdateMarker.Auto())
            {
                Vector3 toCore = turret.position - transform.position;
                if (toCore.sqrMagnitude > 0.25f)
                {
                    transform.position += toCore.normalized * (spawner.EnemySpeed * Time.deltaTime);
                }
                else
                {
                    // Nepriateľ došiel k jadru, začne znova od okraja.
                    ResetAt(spawner.RandomEdgePosition());
                }

                // Meno v Hierarchy ukazuje aktuálne HP.
                //gameObject.name = "Enemy " + id + " HP " + hp + "/" + maxHp;

                // Po zásahu nepriateľ na chvíľu zbelie.
                float timeAfterHit = Time.time - lastHitTime;
                body.material = timeAfterHit <= hitFlashSeconds ? spawner.flashMaterial : spawner.enemyBodyMaterial;
            }
        }
    }
}
