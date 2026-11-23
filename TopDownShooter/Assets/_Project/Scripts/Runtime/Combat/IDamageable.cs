namespace TopDown.Combat
{
    /// <summary>
    /// Interface for damagable components
    /// </summary>
    public interface IDamageable
    {
        /// <summary>
        /// This method reduces the damage of a damageable component
        /// </summary>
        /// <param name="amount">Amount of damage to reduce</param>
        void TakeDamage(int amount);
    }
}
