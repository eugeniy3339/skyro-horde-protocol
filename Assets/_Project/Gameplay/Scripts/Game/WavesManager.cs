using HordeProtocol.Data;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace HordeProtocol.Gameplay
{
    public class WavesManager : MonoBehaviour
    {
        [SerializeField] private List<WaveDefenition> waves = new List<WaveDefenition>();
        private int currentWaveIndex = 0;
        private WaveDefenition currentWave;

        private int curDiedEnemiesCount = 0;

        public static event Action<WaveDefenition> onWaveStarted;

        private void Awake()
        {
            currentWaveIndex = 0;
        }

        private void Start()
        {
            StartWave(currentWaveIndex);
        }

        private void StartNextWave()
        {
            int index = currentWaveIndex + 1;
            if (index >= waves.Count)
                return;

            StartWave(index);
        }

        private void StartWave(int index)
        {
            if (index < 0 || index >= waves.Count)
                return;
            currentWaveIndex = index;
            StartWave(waves[index]);
        }

        private void StartWave(WaveDefenition wave)
        {
            curDiedEnemiesCount = 0;
            currentWave = wave;
            onWaveStarted?.Invoke(currentWave);
        }

        private void OnEnemyDied(Enemy enemy)
        {
            curDiedEnemiesCount++;
            if (curDiedEnemiesCount >= currentWave.TotalEnemiesCount)
                StartNextWave();
        }

        private void OnEnable()
        {
            EnemyHealth.onEnemyDied += OnEnemyDied;
        }

        private void OnDisable()
        {
            EnemyHealth.onEnemyDied -= OnEnemyDied;
        }
    }
}
