using System;
using UnityEngine;

namespace Client.Tools.Cooldown
{
    /// <summary>
    /// this is the Unscaled Time realisation
    /// </summary>
    [Serializable]
    public class Cooldown : ACooldown<float>
    {
        public Cooldown(float duration) : base(duration)
        {
        }

        public Cooldown(float duration, bool reset) : base(duration, reset)
        {
            
        }

        public bool Elapsed =>  Time.realtimeSinceStartup - _timeStamp >= _duration;
        
        public bool Running => Time.realtimeSinceStartup - _timeStamp < _duration;
        
        public float DurationLeft => Mathf.Max(0, _duration - Time.realtimeSinceStartup - _timeStamp);


        public override void Reset()
        {
            _timeStamp = Time.realtimeSinceStartup;
        }

        public override void Reset(float newDuration)
        {
            _duration = newDuration;
            _timeStamp = Time.realtimeSinceStartup;
        }

        public override void Elapse()
        {
            _timeStamp = float.MinValue;
        }
    }
}
