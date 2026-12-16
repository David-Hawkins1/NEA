using Microsoft.Xna.Framework;
using MonoGameLibrary.Physics;
using MonoGameLibrary.StateMachine;
using NEA.Controllers;

namespace NEA.FSM.FlowerStates
{
    public class ReturningState : IState
    {
        private readonly FlowerController _flower;
        private const float ReturnSpeed = 450f;
        private const float AttachThreshold = 10f;

        public ReturningState(FlowerController flower)
        {
            _flower = flower;
        }

        public void Enter()
        {
            _flower.Flower.Rigidbody.IsKinematic = true;
            _flower.Flower.Rigidbody.UseGravity = false;
            _flower.Flower.Rigidbody.SetVelocity(Vector2.Zero);
        }

        public void Update(GameTime gameTime)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            Vector2 target = _flower.GetAttachPosition();
            Vector2 toTarget = target - _flower.Flower.Rigidbody.Position;
            float distance = toTarget.Length();

            if (distance <= AttachThreshold)
            {
                _flower.StateMachine.ChangeState(_flower.AttachedState);
                return;
            }

            Vector2 direction = toTarget / distance;
            _flower.Flower.Rigidbody.Position += direction * ReturnSpeed * dt;
        }

        public void Exit() { }
    }
}