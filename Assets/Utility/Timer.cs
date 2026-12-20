using UnityEngine;

namespace Inscribe.Utility
{
    public class Timer
    {
        private float timer = 0;
        private float _startTimer = 0;

        public bool Done => timer <= 0;
        public float Value => timer;
        public float Value01
        {
            get
            {
                if (_startTimer != 0)
                    return 1 - (timer / _startTimer);
                else
                    return 0;
            }
        }

        public float Percent
        {
            get
            {
                return (int)(Value01 * 100);
            }
        }

        public bool HasStarted => _startTimer > 0;

        public Timer(float timer) => this.timer = timer;
        public Timer() { }
        public void UpdateTimer()
        {
            if (timer > 0)
                timer -= Time.deltaTime;
            else
                _startTimer = 0;
        }
        public void UnscaledUpdateTimer()
        {
            if (timer > 0)
                timer -= Time.unscaledDeltaTime;
            else
                _startTimer = 0;
        }


        public bool TimeOut()
        {
            return timer <= 0;
        }
        public void StartTimer(float timerAmount)
        {
            timer = timerAmount;
            _startTimer = timerAmount;
        }
        public void ExtendTimer(float timerAmount)
        {
            timer += timerAmount;
        }

    }
}