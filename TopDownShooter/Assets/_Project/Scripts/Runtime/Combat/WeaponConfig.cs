using UnityEngine;

namespace TopDown.Combat
{
    [CreateAssetMenu(fileName = "WeaponConfig", menuName = "TopDown/WeaponConfig")]
    public sealed class WeaponConfig : ScriptableObject
    {
        [field: SerializeField, Min(1f), Tooltip("Shots per seconds")]
        public float FireRate { get; private set; } = 8f;
        [field: SerializeField, Min(1f), Tooltip("Speed in m/s")]
        public float ProjectileSpeed { get; private set; } = 25f;
        [field: SerializeField, Min(0.1f), Tooltip("Seconds of life")]
        public float ProjectileLifetime { get; private set; } = 1.5f;
        [field: SerializeField, Min(1), Tooltip("Damage caused by the weapon (int)")]
        public int Damage { get; private set; } = 1;
    }
}
