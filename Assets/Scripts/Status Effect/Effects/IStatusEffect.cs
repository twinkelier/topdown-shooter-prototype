namespace Status_Effect.Effects
{
    public interface IStatusEffect
    {
        public float Duration { get; } // effects always need a duration. 
        
        public void OnApply();
        public void OnTick(float dt);
        public void OnExpire();
    }
}