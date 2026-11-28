public class ClimbingUpState : ClimbingState
{
    public ClimbingUpState(
        PlayerView playerView,
        PlayerModel playerModel,
        PlayerStamina playerStamina,
        PlayerStateMachine playerStateMachine,
        PlayerAnimatorController playerAnimatorController)
        : base(playerView, playerModel, playerStamina, playerStateMachine, playerAnimatorController)
    {
    }

    protected override float StaminaCostPerSecond => Stamina.ClimbUpCost;

    public override void Enter()
    {
        base.Enter();

        AnimatorController.SetClimbY(1f);
    }

    public override void Exit()
    {
        base.Exit();

        AnimatorController.SetClimbY(0f);
    }

    public override void Update()
    {
        if (TryClimbOntoLedge()) return;

        if (TryStandOnGround()) return;

        if (TryFallFromExhaustion()) return;

        if (TryClimbDown()) return;

        if (TryClimbIdle()) return;

        base.Update();
    }

    public override void FixedUpdate()
    {
        View.Climb(View.ClimbUpSpeed);
    }
}
