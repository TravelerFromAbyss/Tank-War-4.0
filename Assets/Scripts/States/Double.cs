namespace States
{
    public class Double : State
    {
        public Double(float duration) : base(duration)
        {
        }

        public override void ApplyOnFire(ref Tank.ShootContext ctx)
        {
            ctx.multiShoot = System.Math.Max(ctx.multiShoot, 2);
        }
    }
}
