public class ClimbingDownState : ClimbingState
{
    public ClimbingDownState(
        PlayerView playerView,
        PlayerModel playerModel,
        PlayerStamina playerStamina,
        PlayerStateMachine playerStateMachine,
        PlayerAnimatorController playerAnimatorController)
        : base(playerView, playerModel, playerStamina, playerStateMachine, playerAnimatorController)
    {
    }

    protected override float StaminaCostPerSecond => Stamina.ClimbDownCost;

    public override void Enter()
    {
        base.Enter();

        AnimatorController.SetClimbY(-1f);
    }

    public override void Exit()
    {
        base.Exit();

        AnimatorController.SetClimbY(0f);
    }

    public override void Update()
    {
        if (TryStandOnGround()) return;

        if (TryFallFromExhaustion()) return;

        if (TryClimbUp()) return;

        if (TryClimbIdle()) return;

        base.Update();
    }

    public override void FixedUpdate()
    {
        View.Climb(-View.ClimbDownSpeed);
    }
}
