using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary.Physics;
using MonoGameLibrary.StateMachine;
using NEA.FSM.FlowerStates;

namespace NEA.Controllers;

public class FlowerController
{
    private readonly PlayerController _playerController;
    private readonly PhysicsObject _player;

    private StateMachine _stateMachine;

    // The flower's physics object.
    public PhysicsObject Flower { get; private set; }

    private const int FlowerSize = 12;
    private const float HipOffset = 20f;

    public FlowerController(
        PlayerController playerController,
        PhysicsObject player)
    {
        _playerController = playerController;
        _player = player;

        // Create the flower at the player's initial position.
        Flower = new PhysicsObject(
            new Vector2(
                _player.Bounds.Center.X - HipOffset,
                _player.Bounds.Center.Y
            ),
            FlowerSize,
            FlowerSize
        );
    }

    public void AttachToPlayer()
    {
        // We'll implement this when we connect the FSM.
    }

    public void StartCollection()
    {
        AttachToPlayer();
    }

    public void Update()
    {
        // Temporary following behaviour.
        float direction = _playerController.FacingRight ? -1f : 1f;

        Flower.Rigidbody.Position = new Vector2(
            _player.Position.X + direction * HipOffset,
            _player.Position.Y
        );
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        spriteBatch.Draw(
            pixel,
            Flower.Bounds,
            Color.HotPink
        );
    }
}
