using UnityEngine;

namespace Client.Tools.Cooldown
{
    public class FrameCooldown : ACooldown<int>
    {
        public FrameCooldown(int duration) : base(duration)
        {
        }
        
        public FrameCooldown(int duration, bool reset) : base(duration, reset)
        {
            
        }

        public bool Elapsed =>  Time.frameCount - _timeStamp >= _duration;
        
        public bool Running => Time.frameCount - _timeStamp < _duration;
        
        public float DurationLeft => Mathf.Max(0, _duration - Time.frameCount - _timeStamp);


        public override void Reset()
        {
            _timeStamp = Time.frameCount;
        }

        public override void Reset(int newDuration)
        {
            _duration = newDuration;
            _timeStamp = Time.frameCount;
        }

        public override void Elapse()
        {
            _timeStamp = int.MinValue;
        }
    }
}