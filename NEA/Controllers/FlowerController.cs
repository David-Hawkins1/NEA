using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary.Physics;
using MonoGameLibrary.StateMachine;
using NEA.FSM.FlowerStates;

namespace NEA.Controllers;

public class FlowerController
{
    public readonly PlayerController PlayerController;
    public readonly PhysicsObject Player;

    public StateMachine StateMachine { get; private set; }

    public WorldState WorldState { get; private set; }
    public AttachedState AttachedState { get; private set; }
    public DetachedState DetachedState { get; private set; }
    public ReturningState ReturningState { get; private set; }

    public PhysicsObject Flower { get; private set; }

    public bool IsAttached => StateMachine.CurrentState is AttachedState;

    private const int FlowerSize = 12;
    private const float HipOffset = 20f;

    public FlowerController(
        PlayerController playerController,
        PhysicsObject player,
        Vector2? worldSpawnPosition = null)
    {
        PlayerController = playerController;
        Player = player;

        // Spawn at a world position so it starts uncollected in WorldState
        Vector2 spawnPos = worldSpawnPosition ?? new Vector2(
            Player.Bounds.Center.X + 80f,
            Player.Bounds.Center.Y
        );

        Flower = new PhysicsObject(spawnPos, FlowerSize, FlowerSize);

        StateMachine = new StateMachine();
        WorldState = new WorldState(this);
        AttachedState = new AttachedState(this, Flower);
        DetachedState = new DetachedState(this, Flower);
        ReturningState = new ReturningState(this, Flower);

        StateMachine.ChangeState(WorldState);
    }
    public void TryDetach()
    {
        if (StateMachine.CurrentState is AttachedState && !Player.Rigidbody.IsGrounded)
        {
            StateMachine.ChangeState(DetachedState);
        }
    }

    public Vector2 GetAttachPosition()
    {
        float direction = PlayerController.FacingRight ? -1f : 1f;
        return new Vector2(
            Player.Position.X + direction * HipOffset,
            Player.Position.Y
        );
    }

    public void Update(GameTime gameTime)
    {
        StateMachine.Update(gameTime);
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
