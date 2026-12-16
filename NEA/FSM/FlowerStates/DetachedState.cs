using Microsoft.Xna.Framework;
using MonoGameLibrary.StateMachine;
using NEA.Controllers;

namespace NEA.FSM.FlowerStates;

public class DetachedState : IState
{
    private readonly FlowerController _flower;
    private float _fallTimer;
    private const float MinFallTime = 0.15f; // Wait before checking IsGrounded

    public DetachedState(FlowerController flower)
    {
        _flower = flower;
    }

    public void Enter()
    {
        _flower.PlayerController.HasFlower = false;
        _fallTimer = MinFallTime;

        var rb = _flower.Flower.Rigidbody;
        rb.IsKinematic = false;
        rb.UseGravity = true;
        rb.IsGrounded = false; // Remove this line if IsGrounded has a private set

        // Optional: give it a tiny upward pop so the detach is clearly visible
        rb.SetVelocity(new Vector2(0f, -150f));
    }

    public void Update(GameTime gameTime)
    {
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _fallTimer -= dt;

        // Only transition once it has actually had time to fall and land
        if (_fallTimer <= 0f && _flower.Flower.Rigidbody.IsGrounded)
        {
            _flower.StateMachine.ChangeState(_flower.ReturningState);
        }
    }

    public void Exit() { }
}