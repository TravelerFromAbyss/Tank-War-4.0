using States;
using UnityEngine;

namespace Pickups
{
    public class ShellAddScript : Pickups
    {
        // Values
        public int shAdd = 40;
        
        public new static float Tau0 = 30f;
        public new static int NMax = 8, Num = 0;
        
        protected override void PickUpEffect(GameObject tank)
        {
            tank.GetComponent<Tank.TankScript>().ResourceAdd(shAdd, "ammunition");
            var s = new AtkBuff(10f);
            tank.GetComponent<Tank.TankScript>().AddState(s);
            Num--;
        }
    }
}
