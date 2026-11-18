using TopDown.Combat;
using TopDown.Input;
using UnityEngine;
using UnityEngine.Serialization;

namespace TopDown.Player
{
    public sealed class PlayerShooter : MonoBehaviour
    {
        [SerializeField]
        private InputReader inputReader;
        [SerializeField]
        private WeaponConfig weaponConfig;
        [SerializeField, FormerlySerializedAs("projectile")]
        private Projectile projectilePrefab;
        [SerializeField]
        private Transform muzzle;
        private bool isFirePressed = false;
        private float nextFireTime;

        private void OnFirePressed() => isFirePressed = true;
        private void OnFireReleased() => isFirePressed = false;
        #region Unity Callbacks
        private void OnEnable()
        {
            inputReader.FirePressed += OnFirePressed;
            inputReader.FireReleased += OnFireReleased;
        }

        private void OnDisable()
        {
            inputReader.FirePressed -= OnFirePressed;
            inputReader.FireReleased -= OnFireReleased;
        }

        private void Update()
        {
            if (isFirePressed && Time.time >= nextFireTime)
            {
                Instantiate(projectilePrefab, muzzle.position, muzzle.rotation).Launch(muzzle.forward, weaponConfig.ProjectileSpeed, weaponConfig.ProjectileLifetime);
                nextFireTime = Time.time + 1f / weaponConfig.FireRate;
            }
        }
        #endregion
    }
}
