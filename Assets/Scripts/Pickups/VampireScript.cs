using States;
using UnityEngine;

namespace Pickups
{
    public class VampireScript : Pickups
    {
        public new static float Tau0 = 30f;
        public new static int NMax = 6, Num = 0;

        [SerializeField, Min(0.01f)] private float duration = 40f;

        protected override void PickUpEffect(GameObject tank)
        {
            var owner = tank.GetComponent<Tank.TankScript>();
            if (owner.states.FindAll(state => state is Vampire).Count >= 5)
            {
                var oldest = owner.states.FindIndex(state => state is Vampire);
                owner.RemoveState(oldest);
            }
            owner.AddState(new Vampire(duration));
            Num--;
        }
    }
}
