public class PlayerPresenter
{
    // Скільки часу гравець має бути в повітрі, перш ніж увімкнеться анімація падіння.
    // Прибирає мигання на нерівностях і схилах.
    private const float FallAnimationDelay = 0.1f;

    private readonly PlayerView _view;
    private readonly PlayerStamina _stamina;
    private readonly PlayerStateMachine _stateMachine;
    private readonly PlayerAnimatorController _animatorController;

    private float _airTime;

    public PlayerPresenter(
        PlayerView view,
        PlayerModel model,
        PlayerStamina stamina,
        PlayerStateMachine stateMachine,
        PlayerAnimatorController animatorController)
    {
        _view = view;
        _stamina = stamina;
        _stateMachine = stateMachine;
        _animatorController = animatorController;

        IdleState idleState = new(
            view,
            model,
            stamina,
            stateMachine,
            animatorController);

        _stateMachine.ChangeState(idleState);
    }

    public void Update()
    {
        _stateMachine.Update();

        UpdateGroundedAnimation();

        UpdateStamina();
    }

    public void FixedUpdate()
    {
        _stateMachine.FixedUpdate();
    }

    private void UpdateGroundedAnimation()
    {
        _airTime = _view.IsGrounded
            ? 0f
            : _airTime + UnityEngine.Time.deltaTime;

        _animatorController.SetGrounded(_airTime < FallAnimationDelay);
    }

    // Стаміна відновлюється лише на землі, коли гравець стоїть або йде.
    // Біг, стрибок і стіна її тільки витрачають.
    private void UpdateStamina()
    {
        if (_view.IsGrounded)
        {
            float deltaTime = UnityEngine.Time.deltaTime;

            switch (_stateMachine.CurrentState)
            {
                case IdleState:
                    _stamina.Regenerate(_stamina.IdleRegen * deltaTime);
                    break;

                case WalkingState:
                    _stamina.Regenerate(_stamina.WalkRegen * deltaTime);
                    break;
            }
        }

        _animatorController.SetExhausted(_stamina.IsExhausted);
    }
}
