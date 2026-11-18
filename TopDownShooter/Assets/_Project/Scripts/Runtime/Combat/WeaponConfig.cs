using UnityEngine;

namespace TopDown.Combat
{
    [CreateAssetMenu(fileName = "WeaponConfig", menuName = "TopDown/WeaponConfig")]
    public sealed class WeaponConfig : ScriptableObject
    {
        [field: SerializeField, Min(1f)]
        public float FireRate { get; private set; }
        [field: SerializeField, Min(1f)]
        public float ProjectileSpeed { get; private set; }
        [field: SerializeField, Min(0.1f)]
        public float ProjectileLifetime { get; private set; }
    }
}
