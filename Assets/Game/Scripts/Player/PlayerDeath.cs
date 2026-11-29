using UnityEngine;

public class PlayerDeath
{
    private readonly PlayerView _view;
    private readonly PlayerHealth _health;
    private readonly SpriteRenderer _spriteRenderer;
    private readonly PlayerAnimatorController _playerAnimatorController;

    public bool IsDead { get; private set; }

    public PlayerDeath(
        PlayerView view,
        PlayerHealth health,
        SpriteRenderer spriteRenderer,
        PlayerAnimatorController playerAnimatorController)
    {
        _view = view;
        _health = health;
        _spriteRenderer = spriteRenderer;
        _playerAnimatorController = playerAnimatorController;
    }

    public void Update()
    {
        if (IsDead || _health.CurrentHealth > 0) return;

        Die();
    }

    private void Die()
    {
        IsDead = true;

        _view.Rigidbody.linearVelocity = Vector2.zero;
        _view.Rigidbody.simulated = false;

        _spriteRenderer.color = Color.red;

        _playerAnimatorController.SetAnimationSpeed(0f);
    }
}