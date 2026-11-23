using System;
using UnityEngine;

namespace TopDown.Combat
{
    /// <summary>
    /// The Projectile behavior script
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class Projectile : MonoBehaviour
    {
        /// <summary>
        /// The event raised when the projectile is expired
        /// </summary>
        public event Action<Projectile> Expired;
        private Rigidbody rb;
        private float despawnTime;
        private bool isInFlight = false;
        private int damage;
        private void Expire()
        {
            if (!isInFlight)
                return;
            isInFlight = false;
            Expired?.Invoke(this);
        }
        /// <summary>
        /// Launch a new projectile
        /// </summary>
        /// <param name="position">Projectile position</param>
        /// <param name="rotation">Projectile rotation</param>
        /// <param name="speed">Projectile speed</param>
        /// <param name="lifetime">Projectile life time</param>
        /// <param name="damage">The amount of damage that the projectile can reduce to a damageable component</param>
        public void Launch(
            Vector3 position,
            Quaternion rotation,
            float speed,
            float lifetime,
            int damage
        )
        {
            transform.SetPositionAndRotation(position, rotation);
            rb.position = position;
            rb.linearVelocity = transform.forward * speed;
            despawnTime = Time.time + lifetime;
            isInFlight = true;
            this.damage = damage;
        }

        #region Unity Callbacks
        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
        }
        private void Update()
        {
            if (Time.time >= despawnTime)
            {
                Expire();
            }
        }
        private void OnTriggerEnter(Collider other)
        {
            var damagable = other.GetComponentInParent<IDamageable>();
            if (damagable != null)
            {
                damagable.TakeDamage(damage);
            }
            Expire();
        }
        #endregion
    }
}
