using UnityEngine;

namespace TopDown.Combat
{
    [CreateAssetMenu(fileName = "WeaponConfig", menuName = "TopDown/WeaponConfig")]
    public sealed class WeaponConfig : ScriptableObject
    {
        [field: SerializeField, Min(1f), Tooltip("Fire rate (1/fr) per seconds")]
        public float FireRate { get; private set; }
        [field: SerializeField, Min(1f), Tooltip("Projectile speed")]
        public float ProjectileSpeed { get; private set; }
        [field: SerializeField, Min(0.1f), Tooltip("Projectile lifetime")]
        public float ProjectileLifetime { get; private set; }
    }
}
