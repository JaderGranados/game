using UnityEngine;

namespace TopDown.Combat
{
    [RequireComponent(typeof(HealthComponent))]
    public sealed class DeactivateOnDeath : MonoBehaviour
    {
        private HealthComponent healthComponent;
        private void OnDied()
        {
            gameObject.SetActive(false);
        }

        #region Unity callbacks
        private void Awake()
        {
            healthComponent = GetComponent<HealthComponent>();
        }
        private void OnEnable()
        {
            healthComponent.Died += OnDied;
        }
        private void OnDisable()
        {
            healthComponent.Died -= OnDied;
        }
        #endregion
    }
}
