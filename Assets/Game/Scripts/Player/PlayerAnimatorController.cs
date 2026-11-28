using UnityEngine;

public class PlayerAnimatorController : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private Animator _animator;

    [SerializeField] private string _moveSpeed;
    [SerializeField] private string _climbY;
    [SerializeField] private string _isRunning;
    [SerializeField] private string _isGrounded;
    [SerializeField] private string _isJumping;
    [SerializeField] private string _isClimbing;

    [Header("Виснаження")]
    [SerializeField] private string _idleAnimSpeed = "IdleAnimSpeed";
    [SerializeField] private string _walkAnimSpeed = "WalkAnimSpeed";
    [Tooltip("Швидкість анімації стояння при виснаженні — гравець важко дихає")]
    [SerializeField] private float _exhaustedIdleSpeed = 1.8f;
    [Tooltip("Швидкість анімації ходьби при виснаженні — має збігатися з PlayerStamina.ExhaustedMoveMultiplier")]
    [SerializeField] private float _exhaustedWalkSpeed = 0.7f;
    [SerializeField] private Color _exhaustedTint = new(1f, 0.65f, 0.65f);
    [SerializeField] private float _tintPulseSpeed = 6f;

    private bool _isExhausted;

    private void Update()
    {
        if (!_isExhausted) return;

        // Гравець пульсує червонуватим, поки виснажений.
        float t = (Mathf.Sin(Time.time * _tintPulseSpeed) + 1f) * 0.5f;
        _spriteRenderer.color = Color.Lerp(Color.white, _exhaustedTint, t);
    }

    public void SetExhausted(bool value)
    {
        if (_isExhausted == value) return;

        _isExhausted = value;

        _animator.SetFloat(_idleAnimSpeed, value ? _exhaustedIdleSpeed : 1f);
        _animator.SetFloat(_walkAnimSpeed, value ? _exhaustedWalkSpeed : 1f);

        if (!value)
            _spriteRenderer.color = Color.white;
    }

    public void SetMoveSpeed(float value) =>
        _animator.SetFloat(_moveSpeed, value);

    public void SetRunning(bool value) =>
        _animator.SetBool(_isRunning, value);
    
    public void SetJumping(bool value) =>
        _animator.SetBool(_isJumping, value);
    
    public void SetGrounded(bool value) =>
        _animator.SetBool(_isGrounded, value);
    
    public void SetClimbing(bool value) =>
        _animator.SetBool(_isClimbing, value);
    
    public void SetClimbY(float value) =>
        _animator.SetFloat(_climbY, value);
    
    public void SetDirection(float direction)
    {
        if (direction != 0)
            _spriteRenderer.flipX = direction < 0;
    } 
}
