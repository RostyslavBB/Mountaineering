public class PlayerPresenter
{
    private readonly PlayerView _view;
    private readonly PlayerModel _model;
    private readonly PlayerHealth _health;
    private readonly PlayerDeath _death;
    private readonly PlayerStamina _stamina;
    private readonly PlayerStateMachine _stateMachine;
    private readonly PlayerAnimatorController _animatorController;

    private float _airTime;

    public PlayerPresenter(
        PlayerView view,
        PlayerModel model,
        PlayerDeath death,
        PlayerHealth health,
        PlayerStamina stamina,
        PlayerStateMachine stateMachine,
        PlayerAnimatorController animatorController)
    {
        _view = view;
        _model = model;
        _death = death;
        _health = health;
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
        _death.Update();

        if (_death.IsDead) return;

        _stateMachine.Update();

        UpdateGroundedAnimation();

        UpdateStamina();

        _health.UpdateFallDamage(
            _view.GroundCheck,
            _view.GroundCheck.transform.position.y,
            _view.Rigidbody.linearVelocity.y
        );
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

       
        _animatorController.SetGrounded(_airTime < _model.FallAnimationDelay);

    }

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
