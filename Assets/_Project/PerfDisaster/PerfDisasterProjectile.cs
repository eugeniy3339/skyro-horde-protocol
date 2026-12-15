using Unity.Profiling;
using UnityEngine;

namespace HordeProtocol.PerfDisaster
{
    public sealed class PerfDisasterProjectile : MonoBehaviour
    {
        private static readonly ProfilerMarker UpdateMarker = new ProfilerMarker("PerfDisaster.ProjectileUpdate");

        [SerializeField] private float speed = 14f;
        [SerializeField] private float lifetime = 2f;
        [SerializeField] private float sparkSeconds = 0.1f;

        private PerfDisasterEnemy target;
        private float age;
        private float sparkTimeLeft;

        private SpriteRenderer spriteRenderer;

        private Vector2 defaultScale;

        public Transform transform { get; private set; }
        private PerfDisasterSpawner spawner;

        public void Launch(Vector2 pos, PerfDisasterEnemy enemy)
        {
            gameObject.SetActive(true);
            transform.localScale = defaultScale;
            transform.position = pos;
            target = enemy;
            age = 0f;
            sparkTimeLeft = 0f;
            spriteRenderer.material = spawner.bulletFlightMaterial;
        }

        private void Awake()
        {
            transform = base.transform;
            spriteRenderer = GetComponent<SpriteRenderer>();
            defaultScale = transform.localScale;
            spawner = PerfDisasterSpawner.Instance;
        }

        private void Update()
        {
            using (UpdateMarker.Auto())
            {
                if (sparkTimeLeft > 0f)
                {
                    // Po zásahu strela chvíľu svieti ako iskra a potom zmizne.
                    sparkTimeLeft -= Time.deltaTime;
                    if (sparkTimeLeft <= 0f)
                    {
                        gameObject.SetActive(false);
                    }

                    return;
                }

                age += Time.deltaTime;
                if (age > lifetime)
                {
                    gameObject.SetActive(false);
                    return;
                }

                Vector3 toTarget = target.transform.position - transform.position;
                float step = speed * Time.deltaTime;
                if (toTarget.sqrMagnitude <= step * step)
                {
                    target.TakeDamage(1);
                    transform.localScale *= 2.5f;
                    spriteRenderer.material = spawner.flashMaterial;
                    sparkTimeLeft = sparkSeconds;
                    return;
                }

                transform.position += toTarget.normalized * step;
            }
        }
    }
}
