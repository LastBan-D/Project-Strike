using System;
using UnityEngine;

namespace ProjectStrike.Core
{
    public class RoundTimer
    {
        public float Duration { get; private set; }
        public float Remaining { get; private set; }
        public bool IsRunning { get; private set; }
        public bool IsExpired { get { return Remaining <= 0f; } }

        public event Action Expired;

        public RoundTimer(float duration)
        {
            Duration = Mathf.Max(0.01f, duration);
            Remaining = Duration;
        }

        public void Start()
        {
            if (Remaining <= 0f)
            {
                Remaining = Duration;
            }

            IsRunning = true;
        }

        public void Stop()
        {
            IsRunning = false;
        }

        public void Tick(float deltaTime)
        {
            if (!IsRunning || deltaTime <= 0f)
            {
                return;
            }

            Remaining = Mathf.Max(0f, Remaining - deltaTime);

            if (Remaining <= 0f)
            {
                IsRunning = false;
                if (Expired != null)
                {
                    Expired();
                }
            }
        }

        public void Reset(float duration = -1f)
        {
            if (duration > 0f)
            {
                Duration = duration;
            }

            Remaining = Duration;
            IsRunning = false;
        }
    }
}
