using UnityEngine;
using Zenject;

public class PlayerHealth : MonoBehaviour
{
    private PlayerModel _playerModel;

    public float MaxHealth => _playerModel.MaxHealth;
    public float MinFallHeight => _playerModel.MinFallHeight;
    public float DamagePerMeter => _playerModel.DamagePerMeter;
    public float GroundCheckDistance => _playerModel.GroundCheckDistance;
    public LayerMask GroundLayer => _playerModel.GroundLayer;

    public float CurrentHealth { get; private set; }

    private float _fallStartHeight;
    private bool _isFalling;

    [Inject]
    public void Construct(PlayerModel playerModel)
    {
        _playerModel = playerModel;
    }

    private void Awake()
    {
        CurrentHealth = MaxHealth;
    }

    public void TakeDamage(float damage)
    {
        CurrentHealth = Mathf.Clamp(CurrentHealth - damage, 0f, MaxHealth);
    }

    public void Regenerate(float amount)
    {
        CurrentHealth = Mathf.Min(CurrentHealth + amount, MaxHealth);
    }

    public void UpdateFallDamage(
        Transform groundCheck,
        float playerHeight,
        float verticalVelocity)
    {
        RaycastHit2D hit = Physics2D.Raycast(
            groundCheck.position,
            Vector2.down,
            GroundCheckDistance,
            GroundLayer
        );

        bool isGrounded = hit.collider != null;

        if (!isGrounded && verticalVelocity < 0 && !_isFalling)
        {
            _fallStartHeight = playerHeight;
            _isFalling = true;
        }

        if (isGrounded && _isFalling)
        {
            float fallDistance = _fallStartHeight - playerHeight;

            if (fallDistance > MinFallHeight)
            {
                float damage = (fallDistance - MinFallHeight) * DamagePerMeter;

                TakeDamage(damage);
            }

            _isFalling = false;
        }
    }
}
