using UnityEngine;
using Zenject;

public class PlayerAnimatorController : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private Animator _animator;

    private PlayerModel _playerModel;

    private bool _isExhausted;

    [Inject]
    public void Construct(PlayerModel playerModel)
    {
        _playerModel = playerModel;
    }

    private void Update()
    {
        if (!_isExhausted) return;

        float t = (Mathf.Sin(Time.time * _playerModel.TintPulseSpeedAnim) + 1f) * 0.5f;
        _spriteRenderer.color = Color.Lerp(Color.white, _playerModel.ExhaustedTintAnim, t);
    }

    public void SetExhausted(bool value)
    {
        if (_isExhausted == value) return;

        _isExhausted = value;

        _animator.SetFloat(
            _playerModel.IdleAnimSpeed, 
            value 
            ? _playerModel.ExhaustedIdleSpeedAnim
            : 1f
        );
        _animator.SetFloat(
            _playerModel.WalkAnimSpeed,
            value 
            ? _playerModel.ExhaustedWalkSpeedAnim
            : 1f
        );

        if (!value)
            _spriteRenderer.color = Color.white;
    }

    public void SetAnimationSpeed(float value)
    {
        if (value < 0) return;

        _animator.speed = value;
    }

    public void SetMoveSpeed(float value) =>
        _animator.SetFloat(_playerModel.MoveSpeedAnim, value);

    public void SetRunning(bool value) =>
        _animator.SetBool(_playerModel.IsRunningAnim, value);
    
    public void SetJumping(bool value) =>
        _animator.SetBool(_playerModel.IsJumpingAnim, value);
    
    public void SetGrounded(bool value) =>
        _animator.SetBool(_playerModel.IsGroundedAnim, value);
    
    public void SetClimbing(bool value) =>
        _animator.SetBool(_playerModel.IsClimbingAnim, value);
    
    public void SetClimbY(float value) =>
        _animator.SetFloat(_playerModel.ClimbYAnim, value);
    
    public void SetDirection(float direction)
    {
        if (direction != 0)
            _spriteRenderer.flipX = direction < 0;
    } 
}
