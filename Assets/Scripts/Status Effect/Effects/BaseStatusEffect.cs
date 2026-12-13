namespace Status_Effect.Effects
{
    public class BaseStatusEffect : IStatusEffect
    {
        protected float duration;

        float IStatusEffect.Duration => duration;

        public void OnApply()
        {
            
        }

        public void OnTick(float dt)
        {
           
        }

        public void OnExpire()
        {
            
        }
    }
}