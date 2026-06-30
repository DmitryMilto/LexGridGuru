using System;
using UnityEngine;

namespace Client.Tools.Cooldown
{
    /// <summary>
    /// keeps track of elapsed time
    /// </summary>
    [Serializable]
    public abstract class ACooldown<T>
    {
        protected T _timeStamp;
        [SerializeField]
        protected T _duration;
        public T Duration => _duration;


        protected ACooldown(T duration)
        {
            _duration = duration;
        }

        /// <summary>
        /// sometimes cooldown timestamps (timeSinceStartup, Time.frameCount) can't be accessed outside Unity thread
        /// </summary>
        protected ACooldown(T duration, bool reset)
        {
            _duration = duration;
            if(reset) Reset();
        }

        public abstract void Reset();

        public abstract void Reset(T newDuration);

        public abstract void Elapse();
    }
}
