using TopDown.Combat;
using TopDown.Input;
using UnityEngine;
using UnityEngine.Pool;

namespace TopDown.Player
{
    public sealed class PlayerShooter : MonoBehaviour
    {
        [SerializeField, Tooltip("Player's input binding")]
        private InputReader inputReader;
        [SerializeField, Tooltip("Weapon configuration")]
        private WeaponConfig weaponConfig;
        [SerializeField, Tooltip("Projectile prefab")]
        private Projectile projectilePrefab;
        [SerializeField, Tooltip("Muzzle transformation")]
        private Transform muzzle;
        private bool isFirePressed = false;
        private float nextFireTime;
        private IObjectPool<Projectile> projectilePool;

        private void OnFirePressed() => isFirePressed = true;
        private void OnFireReleased() => isFirePressed = false;

        #region Pool Methods
        private void OnProjectileExpired(Projectile projectile)
        {
            projectilePool.Release(projectile);
        }
        private Projectile OnCreateProjectile()
        {
            var projectile = Instantiate(projectilePrefab);
            projectile.Expired += OnProjectileExpired;

            return projectile;
        }
        private void OnGetProjectile(Projectile projectile)
        {
            projectile.gameObject.SetActive(true);
        }
        private void OnReleaseProjectile(Projectile projectile)
        {
            projectile.gameObject.SetActive(false);
        }
        private void OnDestroyProjectile(Projectile projectile)
        {
            projectile.Expired -= OnProjectileExpired;
            if (projectile != null)
                Destroy(projectile.gameObject);
        }
        #endregion

        #region Unity Callbacks
        private void Awake()
        {
            projectilePool = new ObjectPool<Projectile>(
                createFunc: OnCreateProjectile,
                actionOnGet: OnGetProjectile,
                actionOnRelease: OnReleaseProjectile,
                actionOnDestroy: OnDestroyProjectile
            );
        }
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
                projectilePool.Get().Launch(muzzle.position, muzzle.rotation, weaponConfig.ProjectileSpeed, weaponConfig.ProjectileLifetime, weaponConfig.Damage);
                nextFireTime = Time.time + 1f / weaponConfig.FireRate;
            }
        }
        private void OnDestroy()
        {
            projectilePool.Clear();
        }
        #endregion
    }
}
