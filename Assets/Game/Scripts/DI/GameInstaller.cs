using Zenject;
using UnityEngine;

public class GameInstaller : MonoInstaller
{
    [SerializeField] private PlayerView _playerView;
    [SerializeField] private PlayerStamina _playerStamina;
    [SerializeField] private PlayerAnimatorController _playerAnimatorController;
    [SerializeField] private PlayerHealth _playerHealth;
    [SerializeField] private SpriteRenderer _playerSpriteRenderer;

    public override void InstallBindings()
    {
        Container.Bind<PlayerModel>().AsSingle();
        Container.Bind<PlayerStateMachine>().AsSingle();

        Container.Bind<PlayerPresenter>().AsSingle();
        Container.Bind<PlayerControls>().AsSingle();
        Container.Bind<PlayerDeath>().AsSingle();

        Container.Bind<SpriteRenderer>()
            .FromInstance(_playerSpriteRenderer)
            .AsSingle();

        Container.Bind<PlayerView>()
            .FromInstance(_playerView)
            .AsSingle();

        Container.Bind<PlayerStamina>()
            .FromInstance(_playerStamina)
            .AsSingle();

        Container.Bind<PlayerAnimatorController>()
            .FromInstance(_playerAnimatorController)
            .AsSingle();

        Container.Bind<PlayerHealth>()
            .FromInstance(_playerHealth)
            .AsSingle();
    }
}
