namespace States
{
    public class Tracing : State
    {
        public Tracing(float duration) : base(duration)
        {
        }

        public override void ApplyOnFire(ref Tank.ShootContext ctx)
        {
            ctx.tracing = true;
        }
    }
}
