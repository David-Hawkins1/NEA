using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary.Physics;
using MonoGameLibrary.StateMachine;
using NEA.FSM.FlowerStates;

namespace NEA.Controllers;
public class FlowerController
{
    private Vector2 _position;
    private readonly PlayerController _playerController;
    private readonly PhysicsObject _player;
    
    private StateMachine _stateMachine;
    public PhysicsObject _flower { get; private set; }

    private const int FlowerSize = 12;
    private const float HipOffset = 20f;

    public FlowerController(
        PlayerController playerController,
        PhysicsObject player)
    {
        _playerController = playerController;
        _player = player;

        // Initial flower position (temporary).
        _position = new Vector2(
            _player.Bounds.Center.X - HipOffset,
            _player.Bounds.Center.Y
        );
    }

    public void AttachToPlayer()
    {
    }

    public void StartCollection()
    {
        // For now, immediately attach the flower.
        AttachToPlayer();
    }
    public void Update()
    {


        // Flower sits on the opposite side to the player facing direction.
        float direction = _playerController.FacingRight ? -1f : 1f;

        _position = new Vector2(
            _player.Position.X + direction * HipOffset,
            _player.Position.Y
        );
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        Rectangle flowerBounds = new Rectangle(
            (int)_position.X - FlowerSize / 2,
            (int)_position.Y - FlowerSize / 2,
            FlowerSize,
            FlowerSize
        );

        spriteBatch.Draw(
            pixel,
            flowerBounds,
            Color.HotPink
        );
    }
}
