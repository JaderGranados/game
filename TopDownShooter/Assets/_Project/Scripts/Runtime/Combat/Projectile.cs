using UnityEngine;

namespace TopDown.Combat
{
    /// <summary>
    /// The Projectile behavior script
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class Projectile : MonoBehaviour
    {
        private Rigidbody rb;
        /// <summary>
        /// Launch a new projectile
        /// </summary>
        /// <param name="direction">Projectile direction</param>
        /// <param name="speed">Projectile speed</param>
        /// <param name="lifetime">Projectile life time</param>
        public void Launch(Vector3 direction, float speed, float lifetime)
        {
            rb.linearVelocity = direction * speed;
            Destroy(gameObject, lifetime);
        }

        #region Unity Callbacks
        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
        }
        private void OnTriggerEnter(Collider other)
        {
            Destroy(gameObject);
        }
        #endregion
    }
}
