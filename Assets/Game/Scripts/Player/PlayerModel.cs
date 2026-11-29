using UnityEngine;

public class PlayerModel 
{
    private readonly PlayerSettings settings;

    public float MoveSpeed => settings.MoveSpeed;
    public float SprintSpeed => settings.SprintSpeed;
    public float JumpForce => settings.JumpForce;
    public float ClimbSpeed => settings.ClimbSpeed;
    public float GroundCheckRadius => settings.GroundCheckRadius;
    public float MaxStamina => settings.MaxStamina;
    public float RunCostStamina => settings.RunCostStamina;
    public float JumpCostStamina => settings.JumpCostStamina;
    public float ClimbUpCostStamina => settings.ClimbUpCostStamina;
    public float ClimbHoldCostStamina => settings.ClimbHoldCostStamina;
    public float ClimbDownCostStamina => settings.ClimbDownCostStamina;
    public float IdleRegenStamina => settings.IdleRegenStamina;
    public float WalkRegenStamina => settings.WalkRegenStamina;
    public float RegenDelayStamina => settings.RegenDelayStamina;
    public float ExhaustedMoveMultiplierStamina => settings.ExhaustedMoveMultiplierStamina;
    public float RecoverThresholdStamina => settings.RecoverThresholdStamina;
    public float MaxHealth => settings.MaxHealth;
    public float MinFallHeight => settings.MinFallHeight;
    public float DamagePerMeter => settings.DamagePerMeter;
    public float GroundCheckDistance => settings.GroundCheckDistance;
    public LayerMask GroundLayer => settings.GroundLayer;
    public float FallAnimationDelay => settings.FallAnimationDelay;
    public float FallGravityMultiplier => settings.FallGravityMultiplier;
    public float MaxFallSpeed => settings.MaxFallSpeed;
    public float WallProbeDistance => settings.WallProbeDistance;
    public float LedgeForwardOffset => settings.LedgeForwardOffset;
    public float LedgeProbeHeight => settings.LedgeProbeHeight;
    public float LedgeProbeDepth => settings.LedgeProbeDepth;
    public string MoveSpeedAnim => settings.MoveSpeedAnim;
    public string ClimbYAnim => settings.ClimbYAnim;
    public string IsRunningAnim => settings.IsRunningAnim;
    public string IsGroundedAnim => settings.IsGroundedAnim;
    public string IsJumpingAnim => settings.IsJumpingAnim;
    public string IsClimbingAnim => settings.IsClimbingAnim;
    public string IdleAnimSpeed => settings.IdleAnimSpeed;
    public string WalkAnimSpeed => settings.WalkAnimSpeed;
    public float ExhaustedIdleSpeedAnim => settings.ExhaustedIdleSpeedAnim;
    public float ExhaustedWalkSpeedAnim => settings.ExhaustedWalkSpeedAnim;
    public Color ExhaustedTintAnim => settings.ExhaustedTintAnim;
    public float TintPulseSpeedAnim => settings.TintPulseSpeedAnim;

    public PlayerModel(PlayerSettings settings)
    {
        this.settings = settings;
    }
}
