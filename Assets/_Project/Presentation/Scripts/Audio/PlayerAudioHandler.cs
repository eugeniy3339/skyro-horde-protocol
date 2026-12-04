using UnityEngine;
using FMODUnity;
using HordeProtocol.Gameplay;

namespace HordeProtocol.Presentation
{
    public class PlayerAudioHandler : MonoBehaviour
    {
        [Header("FMOD Events")]
        [SerializeField] private EventReference shootEvent;
        [SerializeField] private EventReference dashEvent;
        [SerializeField] private EventReference hurtEvent;
        [SerializeField] private EventReference deathEvent;

        private Shooting shooting;
        private Dash dash;
        private PlayerHealth playerHealth;

        private void Awake()
        {
            shooting = GetComponent<Shooting>();
            dash = GetComponent<Dash>();
            playerHealth = GetComponent<PlayerHealth>();

            if (shooting != null)
                shooting.onFired += OnFired;
            if (dash != null)
                dash.onDashStarted += OnDashStarted;
            if (playerHealth != null)
            {
                playerHealth.onDamaged += OnDamaged;
                playerHealth.onDied += OnDied;
            }
        }

        private void OnDestroy()
        {
            if (shooting != null)
                shooting.onFired -= OnFired;
            if (dash != null)
                dash.onDashStarted -= OnDashStarted;
            if (playerHealth != null)
            {
                playerHealth.onDamaged -= OnDamaged;
                playerHealth.onDied -= OnDied;
            }
        }

        private void OnFired()
        {
            PlayOneShot(shootEvent);
        }

        private void OnDashStarted(Vector2 direction)
        {
            PlayOneShot(dashEvent);
        }

        private void OnDamaged(float damage)
        {
            // Lethal hits trigger OnDied right after; avoid overlapping Hurt with Death.
            if (playerHealth != null && playerHealth.CurHealth <= 0f) return;
            PlayOneShot(hurtEvent);
        }

        private void OnDied()
        {
            PlayOneShot(deathEvent);
        }

        private void PlayOneShot(EventReference eventRef)
        {
            if (eventRef.IsNull) return;
            RuntimeManager.PlayOneShot(eventRef);
        }
    }
}
