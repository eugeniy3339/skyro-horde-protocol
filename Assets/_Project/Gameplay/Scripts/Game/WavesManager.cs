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
            currentWave = wave;
            onWaveStarted?.Invoke(currentWave);
        }
    }
}
