using States;
using UnityEngine;

namespace Pickups
{
    public class DoubleScript : Pickups
    {
        public new static float Tau0 = 40f;
        public new static int NMax = 3, Num = 0;
        
        protected override void PickUpEffect(GameObject tank)
        {
            const float duration = 30f;
            var owner = tank.GetComponent<Tank.TankScript>();
            var existing = owner.states.Find(state => state is Double);
            if (existing == null)
                owner.AddState(new Double(duration));
            else
                existing.EnsureRemainingDuration(duration);
            Num--;
        }
    }
}
