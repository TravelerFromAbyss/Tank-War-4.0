using UnityEngine;

namespace Pickups
{
    public class HpAddScript : Pickups
    {
        // Values
        public float hpM = 100f, hpR = 10f;
        
        public new static float Tau0 = 30f;
        public new static int NMax = 5, Num = 0;
        
        protected override void PickUpEffect(GameObject tank)
        {
            tank.GetComponent<Tank.TankScript>().HpRecover(Random.Range(hpM - hpR, hpM + hpR));
            Num--;
        }
    }
}
