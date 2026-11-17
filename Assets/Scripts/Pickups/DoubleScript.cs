using States;
using UnityEngine;

namespace Pickups
{
    public class DoubleScript : Pickups
    {
        // Values
        public int shAdd = 40;
        
        public new static float Tau0 = 30f;
        public new static int NMax = 8, Num = 0;
        
        protected override void PickUpEffect(GameObject tank)
        {
            var s = new (10f);
            tank.GetComponent<Tank.TankScript>().AddState(s);
            Num--;
        }
    }
}
