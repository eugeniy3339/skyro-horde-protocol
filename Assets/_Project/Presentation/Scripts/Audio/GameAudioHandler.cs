using UnityEngine;
using FMOD.Studio;
using FMODUnity;
using HordeProtocol.Data;
using HordeProtocol.Gameplay;

namespace HordeProtocol.Presentation
{
    public class GameAudioHandler : MonoBehaviour
    {
        public static GameAudioHandler Instance { get; private set; }

        [Header("FMOD Events & Snapshots")]
        [SerializeField] private EventReference waveStartEvent;
        [SerializeField] private EventReference pauseSnapshot;

        private EventInstance pauseSnapshotInstance;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void OnEnable()
        {
            WavesManager.onWaveStarted += OnWaveStarted;
            PauseManager.onPauseChanged += OnPauseChanged;

            if (PauseManager.IsPaused)
                SetPauseSnapshot(true);
        }

        private void OnDisable()
        {
            WavesManager.onWaveStarted -= OnWaveStarted;
            PauseManager.onPauseChanged -= OnPauseChanged;
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;

            if (pauseSnapshotInstance.isValid())
            {
                pauseSnapshotInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
                pauseSnapshotInstance.release();
                pauseSnapshotInstance.clearHandle();
            }
        }

        private void OnWaveStarted(WaveDefenition waveDefenition)
        {
            if (waveStartEvent.IsNull) return;
            RuntimeManager.PlayOneShot(waveStartEvent);
        }

        private void OnPauseChanged(bool isPaused)
        {
            SetPauseSnapshot(isPaused);
        }

        private void SetPauseSnapshot(bool active)
        {
            if (pauseSnapshot.IsNull) return;

            if (active)
            {
                if (!pauseSnapshotInstance.isValid())
                    pauseSnapshotInstance = RuntimeManager.CreateInstance(pauseSnapshot);

                pauseSnapshotInstance.start();
            }
            else if (pauseSnapshotInstance.isValid())
            {
                pauseSnapshotInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            }
        }
    }
}
