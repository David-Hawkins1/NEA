using Microsoft.Xna.Framework;
using MonoGameLibrary.Physics;
using MonoGameLibrary.StateMachine;
using NEA.Controllers;

namespace NEA.FSM.FlowerStates
{
    public class AttachedState : IState
    {
        private readonly FlowerController _flower;
        private readonly PhysicsObject _flowerObj;
        private readonly Vector2 _attachOffset;
        private readonly float _followStiffness;

        public AttachedState(
            FlowerController flower,
            PhysicsObject flowerObj,
            Vector2? attachOffset = null,
            float followStiffness = 25f)
        {
            _flower = flower;
            _flowerObj = flowerObj;
            _attachOffset = attachOffset ?? new Vector2(-16f, -16f);
            _followStiffness = followStiffness;
        }

        public void Enter()
        {
            _flower.PlayerController.HasFlower = true;
            _flower.PlayerController.OnAirDash += _flower.TryDetach;

            _flowerObj.Rigidbody.IsKinematic = true;
            _flowerObj.Rigidbody.UseGravity = false;
            _flowerObj.Rigidbody.SetVelocity(Vector2.Zero);
        }

        public void Update(GameTime gameTime)
        {
            _flowerObj.Rigidbody.Position = _flower.GetAttachPosition();
        }

        public void Exit()
        {
            _flower.PlayerController.OnAirDash -= _flower.TryDetach;
        }
    }
}