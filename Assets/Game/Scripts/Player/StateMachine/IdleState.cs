using UnityEngine;

public class IdleState : PlayerState
{
    public IdleState(
        PlayerView playerView,
        PlayerModel playerModel,
        PlayerStamina playerStamina,
        PlayerStateMachine playerStateMachine,
        PlayerAnimatorController playerAnimatorController)
        : base(playerView, playerModel, playerStamina, playerStateMachine, playerAnimatorController)
    {
    }

    public override void Enter()
    {
        View.StopMovement();
    }

    public override void Exit()
    {
    }

    public override void Update()
    {
        if (TryClimb()) return;

        if (TryJump()) return;

        if (TryWalk()) return;

        if (TryRunning()) return;
    }

    public override void FixedUpdate()
    {
        Stamina.Regenerate(10f * Time.fixedDeltaTime);

        Debug.Log(Stamina.CurrentStamina);
    }
}
