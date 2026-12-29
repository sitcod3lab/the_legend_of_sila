using UnityEngine;

namespace Kage.Data
{
    /// <summary>
    /// Central configuration ScriptableObject holding ALL gameplay tuning values.
    /// Designers edit this asset — never hardcode values in code.
    /// All values from GAMEPLAY_SPEC.md §4.2.
    /// </summary>
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Kage/GameConfig")]
    public sealed class GameConfig : ScriptableObject
    {
        [Header("Movement")]
        [Tooltip("Run speed in units/second")]
        public float RunSpeed = 7.5f;

        [Tooltip("Acceleration units/s²")]
        public float Acceleration = 60f;

        [Tooltip("Deceleration units/s²")]
        public float Deceleration = 80f;

        [Tooltip("Gravity units/s²")]
        public float Gravity = 38f;

        [Tooltip("Fall speed multiplier when falling")]
        public float FallMultiplier = 1.6f;

        [Tooltip("Maximum fall speed")]
        public float MaxFallSpeed = 22f;

        [Tooltip("Jump velocity")]
        public float JumpVelocity = 13.5f;

        [Tooltip("Double-jump velocity")]
        public float DoubleJumpVelocity = 12.0f;

        [Tooltip("Coyote time in seconds")]
        public float CoyoteTime = 0.10f;

        [Tooltip("Jump buffer time in seconds")]
        public float JumpBufferTime = 0.12f;

        [Tooltip("Jump-cut multiplier when releasing jump early")]
        public float JumpCutMultiplier = 0.45f;

        [Tooltip("Wall-slide maximum speed")]
        public float WallSlideMaxSpeed = 3.5f;

        [Tooltip("Wall-jump impulse (x, y)")]
        public Vector2 WallJumpImpulse = new Vector2(8.5f, 13f);

        [Header("Dash")]
        [Tooltip("Dash speed")]
        public float DashSpeed = 20f;

        [Tooltip("Dash duration in seconds")]
        public float DashDuration = 0.16f;

        [Tooltip("Dash cooldown in seconds")]
        public float DashCooldown = 0.9f;

        [Tooltip("Dash cooldown reduction from upgrades (0-1)")]
        [Range(0f, 1f)] public float DashCooldownReduction = 0.20f;

        [Header("Combat")]
        [Tooltip("Shuriken speed")]
        public float ShurikenSpeed = 24f;

        [Tooltip("Shuriken damage")]
        public int ShurikenDamage = 1;

        [Tooltip("Maximum shuriken ammo")]
        public int ShurikenMaxAmmo = 3;

        [Tooltip("Shuriken regen interval in seconds")]
        public float ShurikenRegenInterval = 1.2f;

        [Tooltip("Base HP (hearts)")]
        public int BaseHP = 5;

        [Tooltip("Hurt i-frames duration")]
        public float HurtIFrames = 1.0f;

        [Tooltip("Knockback on hurt (x, y)")]
        public Vector2 HurtKnockback = new Vector2(6f, 5f);

        [Tooltip("Hit-stop duration on kill (ms)")]
        public int HitStopMs = 75;

        [Header("Shadow Decoy")]
        [Tooltip("Decoy duration in seconds")]
        public float DecoyDuration = 2.5f;

        [Tooltip("Decoy cooldown in seconds")]
        public float DecoyCooldown = 12f;

        [Tooltip("Decoy duration bonus from upgrades")]
        public float DecoyDurationBonus = 0.5f;

        [Header("Progression")]
        [Tooltip("Gold gain bonus from upgrades (0-1)")]
        [Range(0f, 1f)] public float GoldGainBonus = 0.15f;

        [Tooltip("Double-jump height bonus from upgrades (0-1)")]
        [Range(0f, 1f)] public float DoubleJumpHeightBonus = 0.10f;

        [Tooltip("Skill cost base multiplier")]
        public float SkillCostBase = 100f;

        [Tooltip("Skill cost growth rate per level")]
        public float SkillCostGrowth = 1.35f;

        [Header("Audio")]
        [Range(0f, 1f)] public float DefaultMusicVolume = 0.8f;
        [Range(0f, 1f)] public float DefaultSFXVolume = 0.8f;
    }
}
