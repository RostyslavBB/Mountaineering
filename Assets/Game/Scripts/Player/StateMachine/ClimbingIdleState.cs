public class ClimbingIdleState : ClimbingState
{
    public ClimbingIdleState(
        PlayerView playerView,
        PlayerModel playerModel,
        PlayerStamina playerStamina,
        PlayerStateMachine playerStateMachine,
        PlayerAnimatorController playerAnimatorController)
        : base(playerView, playerModel, playerStamina, playerStateMachine, playerAnimatorController)
    {
    }

    protected override float StaminaCostPerSecond => Stamina.ClimbHoldCost;

    public override void Enter()
    {
        base.Enter();

        AnimatorController.SetClimbY(0f);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        if (TryClimbOntoLedge()) return;

        if (TryStandOnGround()) return;

        if (TryFallFromExhaustion()) return;

        if (TryClimbUp()) return;

        if (TryClimbDown()) return;

        base.Update();
    }
}
