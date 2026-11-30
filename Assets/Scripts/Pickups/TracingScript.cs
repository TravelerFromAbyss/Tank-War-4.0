using States;
using UnityEngine;

namespace Pickups
{
    public class TracingScript : Pickups
    {
        public new static float Tau0 = 50f;
        public new static int NMax = 3, Num = 0;

        protected override void PickUpEffect(GameObject tank)
        {
            const float duration = 30f;
            var owner = tank.GetComponent<Tank.TankScript>();
            var existing = owner.states.Find(state => state is Tracing);
            if (existing == null)
                owner.AddState(new Tracing(duration));
            else
                existing.EnsureRemainingDuration(duration);
            Num--;
        }
    }
}
