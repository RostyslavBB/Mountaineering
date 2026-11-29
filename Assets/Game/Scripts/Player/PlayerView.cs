using UnityEngine;
using Zenject;

public class PlayerView : MonoBehaviour
{
    [SerializeField] private Transform _groundCheck;
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private PlayerClimbing _playerClimbing;
    [SerializeField] private PlayerClimbLimit _playerClimbLimit;

    private PlayerControls _controls;
    private PlayerModel _model;

    private float _horizontalInput;
    private float _verticalInput;
    private float _defaultGravityScale;

    private bool _isRunning;
    private bool _jumpRequested;
    private float _facing = 1f;
    private bool _isClimbing;

    private readonly ContactPoint2D[] _contacts = new ContactPoint2D[8];

    public float HorizontalInput => _horizontalInput;

    public float VerticalInput => _verticalInput;

    public bool IsRunning => _isRunning;

    public bool JumpRequested => _jumpRequested;

    public bool CanClimb => _playerClimbing.CanClimb;

    public float ClimbUpSpeed =>
        _playerClimbLimit.CanClimb
        ? _model.ClimbSpeed
        : 0f;

    public float ClimbDownSpeed =>
        _playerClimbing.CanClimb
        ? _model.ClimbSpeed
        : 0f;

    public float FallGravityMultiplier => _model.FallGravityMultiplier;
    public float MaxFallSpeed => _model.MaxFallSpeed;
    public float WallProbeDistance => _model.WallProbeDistance;
    public float LedgeForwardOffset => _model.LedgeForwardOffset;
    public float LedgeProbeHeight => _model.LedgeProbeHeight;
    public float LedgeProbeDepth => _model.LedgeProbeDepth;

    public Rigidbody2D Rigidbody => _rigidbody;
    public Transform GroundCheck => _groundCheck;

    [Inject]
    public void Construct(
        PlayerControls controls, 
        PlayerModel model)
    {
        _controls = controls;
        _model = model;
    }

    private void Awake()
    {
        _defaultGravityScale = Rigidbody.gravityScale;
    }

    private void Update()
    {
        _horizontalInput = _controls.Player.Move.ReadValue<Vector2>().x;
        _verticalInput = _controls.Player.Move.ReadValue<Vector2>().y;
        _isRunning = _controls.Player.Sprint.IsPressed();

        if (Mathf.Abs(_horizontalInput) > 0.01f)
            _facing = Mathf.Sign(_horizontalInput);

        if (_controls.Player.Jump.WasPressedThisFrame()
            && (IsGrounded || CanClimb))
        {
            _jumpRequested = true;
        }
    }

    private void FixedUpdate()
    {
        if (_isClimbing) return;

        Vector2 velocity = Rigidbody.linearVelocity;

        Rigidbody.gravityScale = velocity.y < 0f
            ? _defaultGravityScale * FallGravityMultiplier
            : _defaultGravityScale;

        if (velocity.y < -MaxFallSpeed)
            Rigidbody.linearVelocity = new Vector2(velocity.x, -MaxFallSpeed);
    }

    public void SetClimbing(bool isClimbing)
    {
        _isClimbing = isClimbing;

        Rigidbody.gravityScale = isClimbing
            ? 0f
            : _defaultGravityScale;

        StopMovement();
    }

    public void Climb(float speed)
    {
        Rigidbody.linearVelocity = new Vector2(
            0f,
            speed
        );
    }

    public void StopMovement()
    {
        Rigidbody.linearVelocity = Vector2.zero;
    }

    public void Move(float speed)
    {
        float horizontalVelocity = _horizontalInput * speed;

        if (IsTouchingWall(_horizontalInput))
            horizontalVelocity = 0f;

        Rigidbody.linearVelocity = new Vector2(
            horizontalVelocity,
            Rigidbody.linearVelocity.y
        );
    }

    private bool IsTouchingWall(float direction)
    {
        if (Mathf.Abs(direction) < 0.01f) return false;

        ContactFilter2D filter = new();
        filter.SetLayerMask(_model.GroundLayer);
        filter.useTriggers = false;

        int count = Rigidbody.GetContacts(filter, _contacts);

        for (int i = 0; i < count; i++)
        {
            ContactPoint2D contact = _contacts[i];

            bool isWall = Mathf.Abs(contact.normal.x) > 0.7f;
            bool isInMoveDirection = (contact.point.x - Rigidbody.position.x) * direction > 0f;

            if (isWall && isInMoveDirection) return true;
        }

        return false;
    }

    public void Jump(float force)
    {
        Rigidbody.linearVelocity = new Vector2(
            Rigidbody.linearVelocity.x,
            force
        );
    }

    public bool TryClimbOntoLedge()
    {
        float direction = GetWallDirection();

        Vector2 origin = new(
            Rigidbody.position.x + direction * LedgeForwardOffset,
            _playerClimbLimit.transform.position.y + LedgeProbeHeight
        );

        RaycastHit2D hit = Physics2D.Raycast(
            origin,
            Vector2.down,
            LedgeProbeDepth,
            _model.GroundLayer
        );

        if (!hit || hit.distance <= 0f) return false;

        float feetOffset = Rigidbody.position.y - GroundCheck.position.y;

        Vector2 target = new(origin.x, hit.point.y + feetOffset + 0.02f);

        Rigidbody.position = target;
        transform.position = target;

        StopMovement();

        return true;
    }

    private float GetWallDirection()
    {
        Vector2 center = _playerClimbing.transform.position;

        bool wallRight = Physics2D.OverlapPoint(
            center + Vector2.right * WallProbeDistance, 
            _model.GroundLayer
            );
        bool wallLeft = Physics2D.OverlapPoint(
            center + Vector2.left * WallProbeDistance, 
            _model.GroundLayer
            );

        if (wallRight && !wallLeft) return 1f;
        if (wallLeft && !wallRight) return -1f;

        return _facing;
    }

    public bool ConsumeJumpRequest()
    {
        bool requested = _jumpRequested;
        _jumpRequested = false;

        return requested;
    }
    
    public bool IsGrounded =>
        Physics2D.OverlapCircle(
            GroundCheck.position,
            _model.GroundCheckRadius,
            _model.GroundLayer
        );

    private void OnEnable()
    {
        _controls.Enable();
    }

    private void OnDisable()
    {
        _controls.Disable();
    }
}
