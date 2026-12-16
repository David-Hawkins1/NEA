using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using MonoGameLib;
using MonoGameLibrary.Input;
using MonoGameLibrary.Physics;

namespace NEA.Controllers;

public class PlayerController
{
    private readonly PhysicsObject _player;
    private readonly InputManager _input;

    // Movement
    private const float GroundAcceleration = 1800f;
    private const float AirAcceleration = 900f;
    private const float TurnAcceleration = 6000f;
    private const float GroundDeceleration = 2000f;
    private const float AirDeceleration = 500f;

    // Flower vs. No-Flower movement scaling
    private const float NoFlowerJumpForce = 850f;
    private const float FlowerJumpForce = 1200f;
    private const float NoFlowerSpeedMultiplier = 0.65f;
    private readonly float _fullMaxGroundSpeed;

    // Jump timers
    private const float CoyoteTime = 0.075f;
    private const float JumpBufferTime = 0.08f;

    private float _coyoteRemaining;
    private float _jumpBufferRemaining;

    private bool _wasGrounded;
    private bool _jumpAvailable = true;

    private bool _isJumping;
    private const float JumpCutMultiplier = 0.45f;

    // Dash variables
    private const float DashDuration = 0.15f;
    private const float DashSpeed = 1200f;
    private float _dashRemaining;
    private bool _isDashing;
    private bool _dashAvailable = true;
    private Direction _lastDir = Direction.East;

    // Game variables
    public bool HasFlower { get; set; }
    public bool FacingRight { get; private set; } = true;
    public bool IsDashing => _isDashing;
    public bool IsGrounded => _player.Rigidbody.IsGrounded;

    public event Action OnAirDash;

    public PlayerController(PhysicsObject player, InputManager input)
    {
        _player = player;
        _input = input;

        _fullMaxGroundSpeed = _player.Rigidbody.MaxGroundSpeed;
        _player.Rigidbody.MaxGroundSpeed = _fullMaxGroundSpeed * NoFlowerSpeedMultiplier;
    }

    public void UnlockFlowerAbilities()
    {
        HasFlower = true;
        _dashAvailable = true;
        _player.Rigidbody.MaxGroundSpeed = _fullMaxGroundSpeed;
    }

    public void Update(GameTime gameTime)
    {
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

        // Keep speed synced to whether the flower is currently attached
        _player.Rigidbody.MaxGroundSpeed = HasFlower
            ? _fullMaxGroundSpeed
            : _fullMaxGroundSpeed * NoFlowerSpeedMultiplier;

        // Count both timers down once per frame
        _coyoteRemaining = MathHelper.Max(0f, _coyoteRemaining - deltaTime);
        _jumpBufferRemaining = MathHelper.Max(0f, _jumpBufferRemaining - deltaTime);

        UpdateLastDirection();

        if (_player.Rigidbody.IsGrounded && !_isDashing)
        {
            _dashAvailable = true;
        }

        HandleDash(deltaTime);
        HandleJump();

        if (_isDashing)
        {
            return;
        }

        HandleMovement(deltaTime);
    }

    private void HandleJump()
    {
        var keyboard = _input.Keyboard;
        Rigidbody rb = _player.Rigidbody;

        bool isGrounded = rb.IsGrounded;

        if (keyboard.WasKeyJustPressed(Keys.Space))
        {
            _jumpBufferRemaining = JumpBufferTime;
        }

        if (keyboard.WasKeyJustReleased(Keys.Space) &&
            _isJumping &&
            rb.Velocity.Y < 0 &&
            !_isDashing)
        {
            rb.Velocity = new Vector2(
                rb.Velocity.X,
                rb.Velocity.Y * JumpCutMultiplier
            );

            _isJumping = false;
        }

        if (isGrounded && !_wasGrounded)
        {
            _jumpAvailable = true;
            _isJumping = false;
        }

        if (!isGrounded && _wasGrounded && _jumpAvailable)
        {
            _coyoteRemaining = CoyoteTime;
        }

        if (_jumpBufferRemaining > 0f &&
            _jumpAvailable &&
            (isGrounded || _coyoteRemaining > 0f))
        {
            float currentJumpForce = HasFlower ? FlowerJumpForce : NoFlowerJumpForce;

            rb.Velocity = new Vector2(
                rb.Velocity.X,
                -currentJumpForce
            );

            _isJumping = true;
            _jumpAvailable = false;
            _jumpBufferRemaining = 0f;
            _coyoteRemaining = 0f;
        }

        _wasGrounded = isGrounded;
    }

    private void HandleMovement(float deltaTime)
    {
        var keyboard = _input.Keyboard;
        Rigidbody rb = _player.Rigidbody;

        float direction = 0f;

        if (keyboard.IsKeyDown(Keys.A))
            direction -= 1f;

        if (keyboard.IsKeyDown(Keys.D))
            direction += 1f;

        if (direction > 0)
            FacingRight = true;
        else if (direction < 0)
            FacingRight = false;

        if (direction != 0f)
        {
            float acceleration = rb.IsGrounded
                ? GroundAcceleration
                : AirAcceleration;

            if ((direction > 0f && rb.Velocity.X < 0f) ||
                (direction < 0f && rb.Velocity.X > 0f))
            {
                acceleration = TurnAcceleration;
            }

            Move(direction, acceleration, deltaTime);
        }
        else
        {
            float deceleration = rb.IsGrounded
                ? GroundDeceleration
                : AirDeceleration;

            MoveTowardsZero(deceleration, deltaTime);
        }
    }

    private void HandleDash(float deltaTime)
    {
        var keyboard = _input.Keyboard;

        if (_isDashing)
        {
            _dashRemaining -= deltaTime;

            if (_dashRemaining <= 0f)
            {
                EndDash();
            }
            return;
        }

        if (HasFlower &&
            _dashAvailable &&
            keyboard.WasKeyJustPressed(Keys.LeftShift))
        {
            StartDash();
        }
    }

    private void StartDash()
    {
        _isDashing = true;
        _dashRemaining = DashDuration;
        _dashAvailable = false;

        if (!_player.Rigidbody.IsGrounded)
        {
            OnAirDash?.Invoke();
        }

        Vector2 dashDirection = DirectionHelper.GetVector(_lastDir);

        _player.Rigidbody.IgnoreSpeedLimits = true;
        _player.Rigidbody.UseGravity = false;
        _player.Rigidbody.Velocity = dashDirection * DashSpeed;
    }

    private void EndDash()
    {
        _isDashing = false;
        _player.Rigidbody.IgnoreSpeedLimits = false;
        _player.Rigidbody.UseGravity = true;
    }

    private void Move(
        float direction,
        float acceleration,
        float deltaTime)
    {
        Rigidbody rb = _player.Rigidbody;

        float targetSpeed = direction * rb.MaxGroundSpeed;

        float change = MathHelper.Clamp(
            targetSpeed - rb.Velocity.X,
            -acceleration * deltaTime,
            acceleration * deltaTime);

        rb.Velocity = new Vector2(
            rb.Velocity.X + change,
            rb.Velocity.Y);
    }

    private void MoveTowardsZero(
        float deceleration,
        float deltaTime)
    {
        Rigidbody rb = _player.Rigidbody;

        float change = MathHelper.Clamp(
            -rb.Velocity.X,
            -deceleration * deltaTime,
            deceleration * deltaTime);

        rb.Velocity = new Vector2(
            rb.Velocity.X + change,
            rb.Velocity.Y);
    }

    private void UpdateLastDirection()
    {
        var keyboard = _input.Keyboard;

        int x = 0;
        int y = 0;

        if (keyboard.IsKeyDown(Keys.A))
            x--;

        if (keyboard.IsKeyDown(Keys.D))
            x++;

        if (keyboard.IsKeyDown(Keys.W))
            y--;

        if (keyboard.IsKeyDown(Keys.S))
            y++;

        if (x == 0 && y == 0)
            return;

        Vector2 direction = new Vector2(x, y);

        _lastDir = DirectionHelper.GetDirection(direction);
    }
}