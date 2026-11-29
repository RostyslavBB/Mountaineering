using UnityEngine;

[CreateAssetMenu(
    fileName = "PlayerSettings",
    menuName = "Game/Player Settings"
)]

public class PlayerSettings : ScriptableObject
{
    [field: SerializeField] public float MoveSpeed { get; private set; }
    [field: SerializeField] public float SprintSpeed { get; private set; }
    [field: SerializeField] public float JumpForce { get; private set; }
    [field: SerializeField] public float ClimbSpeed { get; private set; }
    [field: SerializeField] public float GroundCheckRadius { get; private set; }
    [field: SerializeField] public float MaxStamina { get; private set; }
    [field: SerializeField] public float RunCostStamina { get; private set; }
    [field: SerializeField] public float JumpCostStamina { get; private set; }
    [field: SerializeField] public float ClimbUpCostStamina { get; private set; }
    [field: SerializeField] public float ClimbHoldCostStamina { get; private set; }
    [field: SerializeField] public float ClimbDownCostStamina { get; private set; }
    [field: SerializeField] public float IdleRegenStamina { get; private set; }
    [field: SerializeField] public float WalkRegenStamina { get; private set; }
    [field: SerializeField] public float RegenDelayStamina { get; private set; }
    [field: SerializeField] public float ExhaustedMoveMultiplierStamina { get; private set; }
    [Range(0f, 1f)] [field: SerializeField] public float RecoverThresholdStamina { get; private set; }
    [field: SerializeField] public float MaxHealth { get; private set; }
    [field: SerializeField] public float MinFallHeight { get; private set; }
    [field: SerializeField] public float DamagePerMeter { get; private set; }
    [field: SerializeField] public float GroundCheckDistance { get; private set; }
    [field: SerializeField] public LayerMask GroundLayer { get; private set; }
    [field: SerializeField] public float FallAnimationDelay { get; private set; }
    [field: SerializeField] public float FallGravityMultiplier { get; private set; }
    [field: SerializeField] public float MaxFallSpeed { get; private set; }
    [field: SerializeField] public float WallProbeDistance { get; private set; }
    [field: SerializeField] public float LedgeForwardOffset { get; private set; }
    [field: SerializeField] public float LedgeProbeHeight { get; private set; }
    [field: SerializeField] public float LedgeProbeDepth { get; private set; }
    [field: SerializeField] public string MoveSpeedAnim { get; private set; }
    [field: SerializeField] public string ClimbYAnim { get; private set; }
    [field: SerializeField] public string IsRunningAnim { get; private set; }
    [field: SerializeField] public string IsGroundedAnim { get; private set; }
    [field: SerializeField] public string IsJumpingAnim { get; private set; }
    [field: SerializeField] public string IsClimbingAnim { get; private set; }
    [field: SerializeField] public string IdleAnimSpeed { get; private set; }
    [field: SerializeField] public string WalkAnimSpeed { get; private set; }
    [field: SerializeField] public float ExhaustedIdleSpeedAnim { get; private set; }
    [field: SerializeField] public float ExhaustedWalkSpeedAnim { get; private set; }
    [field: SerializeField] public Color ExhaustedTintAnim { get; private set; }
    [field: SerializeField] public float TintPulseSpeedAnim { get; private set; }
}
