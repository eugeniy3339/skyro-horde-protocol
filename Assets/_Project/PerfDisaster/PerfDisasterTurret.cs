using HordeProtocol.Gameplay;
using Unity.Profiling;
using UnityEngine;

namespace HordeProtocol.PerfDisaster
{
    public sealed class PerfDisasterTurret : MonoBehaviour
    {
        private static readonly ProfilerMarker FireMarker = new ProfilerMarker("PerfDisaster.TurretFire");

        public static PerfDisasterTurret Instance { get; private set; }

        [SerializeField] private float volleyInterval = 0.25f;
        [SerializeField] private int shotsPerVolley = 60;

        private PerfDisasterSpawner spawner;
        private float nextVolleyTime;

        public int ShotsFired { get; private set; }

        private ObjectPull<PerfDisasterProjectile> projectilesPool;

        public Transform transform { get; private set; }

        public void Init(PerfDisasterSpawner owner)
        {
            Instance = this;
            transform = base.transform;
            spawner = owner;
            projectilesPool = ObjectPullsManager.GetPull<PerfDisasterProjectile>(owner.ProjectileTemplate);
        }

        private void Update()
        {
            if (Time.time < nextVolleyTime)
            {
                return;
            }

            nextVolleyTime = Time.time + volleyInterval;

            using (FireMarker.Auto())
            {
                for (int i = 0; i < shotsPerVolley; i++)
                {
                    Fire();
                }
            }
        }

        private void Fire()
        {
            PerfDisasterEnemy target = spawner.Enemies[Random.Range(0, spawner.Enemies.Count)];
            var shot = projectilesPool.GetNextObject();
            shot.Launch(transform.position, target);
            ShotsFired++;
        }
    }
}
