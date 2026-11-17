using UnityEngine;

namespace States
{
    public class AtkBuff : State
    {
        public override float AddAtk => 100f;
        public AtkBuff(float duration) : base(duration) { }
    }
}
