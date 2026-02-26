using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class CharacterControllerDriver : MonoBehaviour
{
    [Header("Ground Config")]
    public float walkSpeed = 5f;
    public float runSpeed = 9f;
    public float groundAcceleration = 20f;
    public float groundDeceleration = 30f;

    [Header("Air Config")]
    public float airAcceleration = 8f;
    public float apexHeight = 3f;
    public float apexTime = 0.5f;

    [Header("Extra Movement")]
    public float apexThreshold = 1f;
    public float apexGravityMultiplier = 0.4f;
    public float apexSpeedBonus = 1.5f;
    public float coyoteTime = 0.1f;
    public float jumpBufferTime = 0.12f;

    CharacterController _controller;
    float _xVelocity;
    float _yVelocity;
    bool _wasGrounded;
    float _coyoteTimer;
    float _jumpBufferTimer;

    Quaternion _facingRight;
    Quaternion _facingLeft;

    void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _facingRight = Quaternion.Euler(0f, 90f, 0f);
        _facingLeft = Quaternion.Euler(0f, -90f, 0f);
    }

    void Update()
    {
        float direction = 0f;
        if (Keyboard.current.aKey.isPressed) direction -= 1f;
        if (Keyboard.current.dKey.isPressed) direction += 1f;

        bool jumpPressedThisFrame = Keyboard.current.spaceKey.wasPressedThisFrame;
        bool jumpHeld = Keyboard.current.spaceKey.isPressed;
        bool runHeld = Keyboard.current.leftShiftKey.isPressed;

        bool isGrounded = _controller.isGrounded;

        if (jumpPressedThisFrame)
            _jumpBufferTimer = jumpBufferTime;
        else
            _jumpBufferTimer -= Time.deltaTime;

        if (isGrounded && !_wasGrounded)
            _coyoteTimer = coyoteTime;
        else if (!isGrounded)
            _coyoteTimer -= Time.deltaTime;

        bool canJump = isGrounded || _coyoteTimer > 0f;

        if (isGrounded)
        {
            if (direction != 0f)
            {
                _xVelocity += direction * groundAcceleration * Time.deltaTime;
                transform.rotation = direction > 0f ? _facingRight : _facingLeft;
            }
            else
                _xVelocity = Mathf.MoveTowards(_xVelocity, 0f, groundDeceleration * Time.deltaTime);

            if (_jumpBufferTimer > 0f && canJump)
            {
                float jumpImpulse = 2f * apexHeight / apexTime;
                _yVelocity = jumpImpulse;
                _jumpBufferTimer = 0f;
                _coyoteTimer = 0f;
            }
            else if (_yVelocity < 0f)
                _yVelocity = -1f;
        }
        else
        {
            float gravity = -2f * apexHeight / (apexTime * apexTime);

            bool atApex = Mathf.Abs(_yVelocity) < apexThreshold;
            if (atApex)
            {
                gravity *= apexGravityMultiplier;
                float xMaxApex = (runHeld ? runSpeed : walkSpeed) * apexSpeedBonus;
                _xVelocity = Mathf.Clamp(_xVelocity, -xMaxApex, xMaxApex);
            }

            if (!jumpHeld)
                gravity *= 2f;

            _yVelocity += gravity * Time.deltaTime;
            _xVelocity += direction * airAcceleration * Time.deltaTime;

            if (_jumpBufferTimer > 0f && canJump)
            {
                float jumpImpulse = 2f * apexHeight / apexTime;
                _yVelocity = jumpImpulse;
                _jumpBufferTimer = 0f;
                _coyoteTimer = 0f;
            }
        }

        float xMaxSpeed = runHeld ? runSpeed : walkSpeed;
        _xVelocity = Mathf.Clamp(_xVelocity, -xMaxSpeed, xMaxSpeed);

        Vector3 deltaPosition = new Vector3(_xVelocity, _yVelocity, 0f) * Time.deltaTime;
        CollisionFlags collisionFlags = _controller.Move(deltaPosition);

        if ((collisionFlags & CollisionFlags.Above) != 0 && _yVelocity > 0f)
        {
            _yVelocity = 0f;
            OnHitCeiling();
        }

        if ((collisionFlags & CollisionFlags.Sides) != 0)
            _xVelocity = 0f;

        _wasGrounded = isGrounded;
    }

    void OnHitCeiling()
    {
        Vector3 origin = transform.position + Vector3.up * (_controller.height * 0.5f);
        Ray ray = new Ray(origin, Vector3.up);
        if (Physics.Raycast(ray, out RaycastHit hit, 0.3f))
        {
            BrickBlock brick = hit.collider.GetComponent<BrickBlock>();
            if (brick != null)
            {
                HUDManager hud = FindObjectOfType<HUDManager>();
                if (hud != null) hud.AddScore(100);
                Destroy(hit.collider.gameObject);
                return;
            }

            QuestionBlock qb = hit.collider.GetComponent<QuestionBlock>();
            if (qb != null && !qb.IsExhausted)
            {
                qb.OnHit();
                HUDManager hud = FindObjectOfType<HUDManager>();
                if (hud != null) hud.AddCoin();
            }
        }
    }
}