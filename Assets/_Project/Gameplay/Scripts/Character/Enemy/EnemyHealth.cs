using System;
using UnityEngine;

namespace HordeProtocol.Gameplay
{
    [RequireComponent(typeof(Enemy))]
    public class EnemyHealth : Health
    {
        private Enemy enemy;
        public static event Action<Enemy> onEnemyDied;

        private void Awake()
        {
            enemy = GetComponent<Enemy>();
        }

        protected override void DieAction()
        {
            base.DieAction();
            onEnemyDied?.Invoke(enemy);
        }
    }
}
