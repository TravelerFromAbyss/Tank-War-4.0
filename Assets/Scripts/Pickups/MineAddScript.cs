using UnityEngine;

namespace Pickups
{
    public class MineAddScript : Pickups
    {
        // Values
        public int mnAdd = 1;
        
        public new static float Tau0 = 30f;
        public new static int NMax = 8, Num = 0;
        
        protected override void PickUpEffect(GameObject tank)
        {
            tank.GetComponent<Tank.TankScript>().ResourceAdd(mnAdd, "mine");
            Num--;
        }
    }
}
