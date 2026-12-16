using Microsoft.Xna.Framework;
using MonoGameLibrary.Physics;
using MonoGameLibrary.StateMachine;
using NEA.Controllers;

namespace NEA.FSM.FlowerStates
{
    public class DetachedState : IState
    {
        private readonly FlowerController _flower;
        private readonly PhysicsObject _flowerObj;

        public DetachedState(FlowerController flower, PhysicsObject flowerObj)
        {
            _flower = flower;
            _flowerObj = flowerObj;
        }

        public void Enter()
        {
            // Hand control back to PhysicsWorld so gravity pulls the flower down
            _flowerObj.Rigidbody.IsKinematic = false;
            _flowerObj.Rigidbody.UseGravity = true;

            // Optional: give a small upward pop so dashing on the floor doesn't
            // immediately trigger IsGrounded on the very first frame
            _flowerObj.Rigidbody.Velocity = new Vector2(0f, -120f);
        }

        public void Update(GameTime gameTime)
        {
            if (_flowerObj.Rigidbody.IsGrounded)
            {
                _flower.StateMachine.ChangeState(_flower.ReturningState);
            }
        }

        public void Exit() { }
    }
}