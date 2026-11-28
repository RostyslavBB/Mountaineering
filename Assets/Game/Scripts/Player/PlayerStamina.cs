using System;
using UnityEngine;

public class PlayerStamina : MonoBehaviour
{
    [SerializeField] private float _maxStamina = 100f;

    [Header("Витрата")]
    [Tooltip("За секунду бігу")]
    [SerializeField] private float _runCost = 20f;
    [Tooltip("За один стрибок")]
    [SerializeField] private float _jumpCost = 15f;
    [Tooltip("За секунду лазіння вгору")]
    [SerializeField] private float _climbUpCost = 12f;
    [Tooltip("За секунду висіння на стіні")]
    [SerializeField] private float _climbHoldCost = 6f;
    [Tooltip("За секунду спуску по стіні")]
    [SerializeField] private float _climbDownCost = 4f;

    [Header("Відновлення")]
    [Tooltip("За секунду, коли гравець стоїть на місці")]
    [SerializeField] private float _idleRegen = 30f;
    [Tooltip("За секунду, коли гравець іде пішки")]
    [SerializeField] private float _walkRegen = 15f;
    [Tooltip("Пауза після витрати, перш ніж почнеться відновлення")]
    [SerializeField] private float _regenDelay = 0.6f;

    [Header("Виснаження")]
    [Tooltip("Частка стаміни (0..1), до якої треба відновитись, щоб знову бігти, стрибати й лазити")]
    [Range(0f, 1f)]
    [SerializeField] private float _recoverThreshold = 0.35f;
    [Tooltip("Множник швидкості ходьби, поки гравець виснажений")]
    [SerializeField] private float _exhaustedMoveMultiplier = 0.7f;

    private float _regenBlockedUntil;

    public event Action Changed;

    public float MaxStamina => _maxStamina;
    public float CurrentStamina { get; private set; }
    public float Normalized => _maxStamina > 0f ? CurrentStamina / _maxStamina : 0f;

    // Стаміна впала до нуля — бігти, стрибати й лазити не можна,
    // поки вона не відновиться до _recoverThreshold.
    public bool IsExhausted { get; private set; }

    public bool CanSprint => !IsExhausted && CurrentStamina > 0f;
    public bool CanJump => !IsExhausted && CurrentStamina > 0f;
    public bool CanClimb => !IsExhausted && CurrentStamina > 0f;

    public float RunCost => _runCost;
    public float ClimbUpCost => _climbUpCost;
    public float ClimbHoldCost => _climbHoldCost;
    public float ClimbDownCost => _climbDownCost;
    public float IdleRegen => _idleRegen;
    public float WalkRegen => _walkRegen;

    public float MoveMultiplier => IsExhausted ? _exhaustedMoveMultiplier : 1f;

    private void Awake()
    {
        CurrentStamina = _maxStamina;
    }

    public void Consume(float amount)
    {
        if (amount <= 0f) return;

        CurrentStamina = Mathf.Max(0f, CurrentStamina - amount);
        _regenBlockedUntil = Time.time + _regenDelay;

        if (CurrentStamina <= 0f)
            IsExhausted = true;

        Changed?.Invoke();
    }

    public bool TryConsumeJump()
    {
        if (!CanJump) return false;

        Consume(_jumpCost);

        return true;
    }

    public void Regenerate(float amount)
    {
        if (amount <= 0f
            || Time.time < _regenBlockedUntil
            || CurrentStamina >= _maxStamina)
            return;

        CurrentStamina = Mathf.Min(CurrentStamina + amount, _maxStamina);

        if (IsExhausted && Normalized >= _recoverThreshold)
            IsExhausted = false;

        Changed?.Invoke();
    }
}
