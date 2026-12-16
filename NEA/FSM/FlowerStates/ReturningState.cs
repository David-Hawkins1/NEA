using Microsoft.Xna.Framework;
using MonoGameLibrary.Physics;
using MonoGameLibrary.StateMachine;
using NEA.Controllers;

namespace NEA.FSM.FlowerStates
{
    public class ReturningState : IState
    {
        private readonly FlowerController _flower;
        private readonly PhysicsObject _flowerObj;
        private readonly float _acceleration;
        private readonly float _maxSpeed;

        public ReturningState(
            FlowerController flower,
            PhysicsObject flowerObj,
            float acceleration = 1800f,
            float maxSpeed = 650f)
        {
            _flower = flower;
            _flowerObj = flowerObj;
            _acceleration = acceleration;
            _maxSpeed = maxSpeed;
        }

        public void Enter()
        {
            // Keep kinematic so terrain doesn't block it, and disable gravity
            _flowerObj.Rigidbody.IsKinematic = true;
            _flowerObj.Rigidbody.UseGravity = false;
            _flowerObj.Rigidbody.Velocity = Vector2.Zero;
        }

        public void Update(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            Vector2 toPlayer = _flower.Player.Position - _flowerObj.Position;
            float distance = toPlayer.Length();

            if (distance > 0f)
            {
                Vector2 direction = toPlayer / distance;

                // Accelerate toward the player each frame
                Vector2 velocity = _flowerObj.Rigidbody.Velocity;
                velocity += direction * _acceleration * deltaTime;

                // Clamp to max speed so it doesn't overshoot wildly on long returns
                if (velocity.Length() > _maxSpeed)
                {
                    velocity = Vector2.Normalize(velocity) * _maxSpeed;
                }

                _flowerObj.Rigidbody.Velocity = velocity;
            }

            // Re-attach once the flower's AABB intersects the player's AABB
            if (_flowerObj.Collider.GetBounds(_flowerObj.Position)
                .Intersects(_flower.Player.Collider.GetBounds(_flower.Player.Position)))
            {
                _flower.StateMachine.ChangeState(_flower.AttachedState);
            }
        }

        public void Exit()
        {
            // Stop residual return momentum before entering AttachedState
            _flowerObj.Rigidbody.Velocity = Vector2.Zero;
        }
    }
}