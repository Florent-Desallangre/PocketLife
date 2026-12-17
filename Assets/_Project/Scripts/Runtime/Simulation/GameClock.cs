namespace LifeSimulation.Simulation
{
    public sealed class GameClock
    {
        public const float RealSecondsPerGameHour = 60f;
        public const int HoursPerDay = 24;
        public const int StartHour = 8;

        public int Day { get; private set; }
        public int Hour { get; private set; }
        public int Minute => (int)(hourFraction * 60f);
        public float TotalHours => (Day - 1) * HoursPerDay + Hour + hourFraction;
        public float Speed { get; private set; } = 1f;

        float hourFraction;

        public GameClock()
            : this(1, StartHour, 0)
        {
        }

        public GameClock(int day, int hour, int minute)
        {
            Day = day < 1 ? 1 : day;
            Hour = hour < 0 ? 0 : hour;
            if (Hour >= HoursPerDay)
            {
                Hour = HoursPerDay - 1;
            }

            if (minute < 0)
            {
                minute = 0;
            }

            if (minute > 59)
            {
                minute = 59;
            }

            hourFraction = minute / 60f;
        }

        public void SetSpeed(float speed)
        {
            if (speed <= 0f)
            {
                Speed = 0f;
                return;
            }

            if (speed < 1.5f)
            {
                Speed = 1f;
                return;
            }

            Speed = speed < 2.5f ? 2f : 3f;
        }

        public void CycleSpeed()
        {
            if (Speed <= 0f)
            {
                SetSpeed(1f);
            }
            else if (Speed < 1.5f)
            {
                SetSpeed(2f);
            }
            else if (Speed < 2.5f)
            {
                SetSpeed(3f);
            }
            else
            {
                SetSpeed(0f);
            }
        }

        public string SpeedLabel()
        {
            return Speed <= 0f ? "Pause" : $"x{Speed:0}";
        }

        public float Advance(float realSeconds)
        {
            if (realSeconds <= 0f || Speed <= 0f)
            {
                return 0f;
            }

            return AdvanceGameHours(realSeconds / RealSecondsPerGameHour * Speed);
        }

        public float AdvanceGameHours(float gameHours)
        {
            if (gameHours <= 0f)
            {
                return 0f;
            }

            var totalHours = Hour + hourFraction + gameHours;
            var wholeHours = (int)totalHours;
            hourFraction = totalHours - wholeHours;
            if (hourFraction < 0f)
            {
                hourFraction = 0f;
            }

            Day += wholeHours / HoursPerDay;
            Hour = wholeHours % HoursPerDay;
            return gameHours;
        }

        public string FormatLabel()
        {
            return $"Jour {Day}  {Hour:00}:{Minute:00}";
        }
    }
}
