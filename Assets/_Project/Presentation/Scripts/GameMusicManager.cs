using UnityEngine;
using FMOD;
using FMODUnity;
using HordeProtocol.Gameplay;
using HordeProtocol.Data;

namespace HordeProtocol.Presentation
{
    [RequireComponent(typeof(StudioEventEmitter))]
    public class GameMusicManager : MonoBehaviour
    {
        public static GameMusicManager Instance { get; private set; }

        private StudioEventEmitter studioEventEmitter;

        private void Awake()
        {
            if(Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            studioEventEmitter = GetComponent<StudioEventEmitter>();
            studioEventEmitter.Play();
        }

        private void OnWaveStarted(WaveDefenition waveDefenition)
        {
            StartMusic(waveDefenition.WaveNumber);
        }

        private void StartMusic(int waveIndex)
        {
            RuntimeManager.StudioSystem.setParameterByName("Wave", waveIndex);
        }

        private void OnGameOver()
        {
            if (studioEventEmitter == null) return;
            studioEventEmitter.AllowFadeout = true;
            studioEventEmitter.Stop();
        }

        private void OnEnable()
        {
            WavesManager.onWaveStarted += OnWaveStarted;
            GameManager.onGameOver += OnGameOver;
        }

        private void OnDisable()
        {
            WavesManager.onWaveStarted -= OnWaveStarted;
            GameManager.onGameOver -= OnGameOver;
        }

        private void OnDestroy()
        {
            if (studioEventEmitter != null)
                studioEventEmitter.Stop();
        }
    }
}
