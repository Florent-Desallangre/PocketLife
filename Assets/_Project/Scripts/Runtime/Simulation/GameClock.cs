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

        public void Advance(float realSeconds)
        {
            if (realSeconds <= 0f)
            {
                return;
            }

            var totalHours = Hour + hourFraction + realSeconds / RealSecondsPerGameHour;
            var wholeHours = (int)totalHours;
            hourFraction = totalHours - wholeHours;
            if (hourFraction < 0f)
            {
                hourFraction = 0f;
            }

            Day += wholeHours / HoursPerDay;
            Hour = wholeHours % HoursPerDay;
        }

        public string FormatLabel()
        {
            return $"Jour {Day}  {Hour:00}:{Minute:00}";
        }
    }
}
