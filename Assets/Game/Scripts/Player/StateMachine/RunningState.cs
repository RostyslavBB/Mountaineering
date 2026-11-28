using UnityEngine;

public class RunningState : PlayerState
{
    public RunningState(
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
        AnimatorController.SetRunning(true);

        AnimatorController.SetMoveSpeed(1f);
    }

    public override void Exit()
    {
        AnimatorController.SetRunning(false);

        AnimatorController.SetMoveSpeed(0f);
    }

    public override void Update()
    {
        if (TryJump()) return;

        if (TryClimb()) return;

        if (TryWalk()) return;

        if (TryRunning()) return;

        if (TryIdle()) return;
    }

    public override void FixedUpdate()
    {
        Stamina.Consume(Stamina.RunCost * Time.fixedDeltaTime);

        // Стаміна скінчилась — переходимо на ходьбу, бігти можна буде після відновлення.
        if (!Stamina.CanSprint)
        {
            ChangeToWalkingState();
            return;
        }

        View.Move(Model.SprintSpeed);

        AnimatorController.SetDirection(View.HorizontalInput);
    }
}
