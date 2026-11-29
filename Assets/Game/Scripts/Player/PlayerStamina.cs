using System;
using Zenject;
using UnityEngine;

public class PlayerStamina : MonoBehaviour
{
    private PlayerModel _playerModel;

    private float _regenBlockedUntil;

    public event Action Changed;

    public float MaxStamina => _playerModel.MaxStamina;
    public float CurrentStamina { get; private set; }
    public float Normalized => _playerModel.MaxStamina > 0f ? CurrentStamina / MaxStamina : 0f;

    public bool IsExhausted { get; private set; }

    public bool CanSprint => !IsExhausted && CurrentStamina > 0f;
    public bool CanJump => !IsExhausted && CurrentStamina > 0f;
    public bool CanClimb => !IsExhausted && CurrentStamina > 0f;
    public float RunCost => _playerModel.RunCostStamina;
    public float ClimbUpCost => _playerModel.ClimbUpCostStamina;
    public float ClimbHoldCost => _playerModel.ClimbHoldCostStamina;
    public float ClimbDownCost => _playerModel.ClimbDownCostStamina;
    public float IdleRegen => _playerModel.IdleRegenStamina;
    public float WalkRegen => _playerModel.WalkRegenStamina;
    public float RegenDelay => _playerModel.RegenDelayStamina;
    public float JumpCost => _playerModel.JumpCostStamina;
    public float RecoverThreshold => _playerModel.RecoverThresholdStamina;
    public float ExhaustedMoveMultiplier => _playerModel.ExhaustedMoveMultiplierStamina;
    public float MoveMultiplier => IsExhausted ? ExhaustedMoveMultiplier : 1f;

    [Inject]
    public void Construct(PlayerModel playerModel)
    {
        _playerModel = playerModel;
        CurrentStamina = MaxStamina;
    }

    public void Consume(float amount)
    {
        if (amount <= 0f) return;

        CurrentStamina = Mathf.Max(0f, CurrentStamina - amount);
        _regenBlockedUntil = Time.time + RegenDelay;

        if (CurrentStamina <= 0f)
            IsExhausted = true;

        Changed?.Invoke();
    }

    public bool TryConsumeJump()
    {
        if (!CanJump) return false;

        Consume(JumpCost);

        return true;
    }

    public void Regenerate(float amount)
    {
        if (amount <= 0f
            || Time.time < _regenBlockedUntil
            || CurrentStamina >= MaxStamina)
            return;

        CurrentStamina = Mathf.Min(CurrentStamina + amount, MaxStamina);

        if (IsExhausted && Normalized >= RecoverThreshold)
            IsExhausted = false;

        Changed?.Invoke();
    }
}
