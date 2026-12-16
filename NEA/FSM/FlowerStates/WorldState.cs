using Microsoft.Xna.Framework;
using MonoGameLibrary.Physics;
using MonoGameLibrary.StateMachine;
using NEA.Controllers;
namespace NEA.FSM.FlowerStates;

public class WorldState : IState
{
    private readonly FlowerController _flower;
    private readonly PhysicsObject _flowerObj;

    public WorldState(FlowerController flower)
    {
        _flower = flower;
        _flowerObj = flower.Flower;
    }
    public void Enter()
    {
        _flowerObj.Rigidbody.IsKinematic = true;
        _flowerObj.Rigidbody.SetVelocity(Vector2.Zero);
    }

    public void Update(GameTime gameTime)
    {
        if (_flowerObj.Collider.GetBounds(_flowerObj.Position)
            .Intersects(_flower.Player.Collider.GetBounds(_flower.Player.Position)))
        {
            _flower.StateMachine.ChangeState(_flower.AttachedState);
        }
    }

    public void Exit()
    {
        _flower.PlayerController.UnlockFlowerAbilities();
    }
}