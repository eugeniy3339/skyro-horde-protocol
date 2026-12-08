using UnityEngine;
using FMODUnity;
using HordeProtocol.Gameplay;

namespace HordeProtocol.Presentation
{
    public class EnemyAudioHandler : MonoBehaviour
    {
        [Header("FMOD Events")]
        [SerializeField] private EventReference hitEvent;
        [SerializeField] private EventReference deathEvent;

        private EnemyHealth enemyHealth;

        private void Awake()
        {
            enemyHealth = GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.onDamaged += OnDamaged;
                enemyHealth.onDied += OnDied;
            }
        }

        private void OnDestroy()
        {
            if (enemyHealth != null)
            {
                enemyHealth.onDamaged -= OnDamaged;
                enemyHealth.onDied -= OnDied;
            }
        }

        private void OnDamaged(float damage)
        {
            // Lethal hits trigger OnDied right after; avoid overlapping Hit with Death.
            if (enemyHealth != null && enemyHealth.CurHealth <= 0f) return;
            PlayOneShot3D(hitEvent);
        }

        private void OnDied()
        {
            PlayOneShot3D(deathEvent);
        }

        private void PlayOneShot3D(EventReference eventRef)
        {
            if (eventRef.IsNull) return;
            RuntimeManager.PlayOneShot(eventRef, transform.position);
        }
    }
}
