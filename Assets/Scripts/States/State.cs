using UnityEngine;

namespace States
{
    public class State
    {
        public virtual float AddHp => 0;
        public virtual float AddHpPercent => 0;
        public virtual float AddAtk => 0;
        public virtual float AddAtkPercent => 0;
        public virtual float AddDef => 0;
        public virtual float AddDefPercent => 0;
        public virtual float AddSpeed => 0;
        public virtual float AddSpeedPercent => 0;
        public virtual float AddCritRate => 0;
        public virtual float AddCritDam => 0;

        private float _timer = 0f;

        public State(float duration)
        {
            _timer = duration;
        }

        public virtual void OnAdd()
        {
            ;
        }

        public virtual void OnRemove()
        {
            ;
        }

        public virtual void ApplyOnFire(ref Tank.ShootContext ctx)
        {
            ;
        }
        
        public void EnsureRemainingDuration(float minimum)
        {
            _timer = Mathf.Max(_timer, minimum);
        }

        public float Tick(float deltaTime)
        {
            _timer -= deltaTime;
            return _timer;
        }
    }
}
