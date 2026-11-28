using UnityEngine;

public class PlayerStamina : MonoBehaviour
{
    [SerializeField] private float _maxStamina;

    public float MaxStamina => _maxStamina;
    public float CurrentStamina { get; private set; }

    public bool HasStamina => CurrentStamina > 0;

    private void Awake()
    {
        CurrentStamina = MaxStamina;
    }

    public bool TryConsumeStamina(float amount)
    {
        if (CurrentStamina < amount)
            return false;

        CurrentStamina -= amount;

        return true;
    }

    public void Regenerate(float amount)
    {
        CurrentStamina = Mathf.Min(CurrentStamina + amount, MaxStamina);
    }
}
