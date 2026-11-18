using UnityEngine;

namespace TopDown.Player
{
    /// <summary>
    /// The player configuration
    /// </summary>
    [CreateAssetMenu(fileName = "PlayerConfig", menuName = "TopDown/Player Config")]
    public sealed class PlayerConfig : ScriptableObject
    {
        /// <summary>
        /// The movement speed of the player
        /// </summary>
        [field: SerializeField, Min(0f), Tooltip("Movement speed")]
        public float MoveSpeed { get; private set; } = 6f;
    }
}
