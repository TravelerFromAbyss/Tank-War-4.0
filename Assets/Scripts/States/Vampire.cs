namespace States
{
    public class Vampire : State
    {
        public Vampire(float duration) : base(duration)
        {
        }

        public override void ApplyOnFire(ref Tank.ShootContext ctx)
        {
            ctx.vampireRation += 0.1f;
        }
    }
}
