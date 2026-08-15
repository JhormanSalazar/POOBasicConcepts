using System;

namespace POOBasicConcepts
{
    public class Time
    {
        // fields
        private int _hour;
        private int _millisecond;
        private int _minute;
        private int _second;

        // properties
        public int Hour
        {
            get => _hour;
            set
            {
                if (!ValidHour(value))
                    throw new ArgumentException($"The hour: {value}, is not valid.");
                _hour = value;
            }
        }

        public int Millisecond
        {
            get => _millisecond;
            set
            {
                if (!ValidMillisecond(value))
                    throw new ArgumentException($"The millisecond: {value}, is not valid.");
                _millisecond = value;
            }
        }

        public int Minute
        {
            get => _minute;
            set
            {
                if (!ValidMinute(value))
                    throw new ArgumentException($"The minute: {value}, is not valid.");
                _minute = value;
            }
        }

        public int Second
        {
            get => _second;
            set
            {
                if (!ValidSecond(value))
                    throw new ArgumentException($"The second: {value}, is not valid.");
                _second = value;
            }
        }

        // 5 constructors, missing values default to 0
        public Time() : this(0, 0, 0, 0) { }

        public Time(int hour) : this(hour, 0, 0, 0) { }

        public Time(int hour, int minute) : this(hour, minute, 0, 0) { }

        public Time(int hour, int minute, int second) : this(hour, minute, second, 0) { }

        public Time(int hour, int minute, int second, int millisecond)
        {
            Hour = hour;
            Minute = minute;
            Second = second;
            Millisecond = millisecond;
        }

        public int ToMilliseconds()
        {
            if (!ValidHour(Hour)) return 0;
            return (Hour * 3600 + Minute * 60 + Second) * 1000 + Millisecond;
        }

        public int ToSeconds()
        {
            if (!ValidHour(Hour)) return 0;
            return Hour * 3600 + Minute * 60 + Second;
        }

        public int ToMinutes()
        {
            if (!ValidHour(Hour)) return 0;
            return Hour * 60 + Minute;
        }

        public bool IsOtherDay(Time other)
        {
            int msCarry = (Millisecond + other.Millisecond) / 1000;

            int totalSecond = Second + other.Second + msCarry;
            int secCarry = totalSecond / 60;

            int totalMinute = Minute + other.Minute + secCarry;
            int minCarry = totalMinute / 60;

            int totalHour = Hour + other.Hour + minCarry;

            return totalHour >= 24;
        }

        public Time Add(Time other)
        {
            int totalMillisecond = Millisecond + other.Millisecond;
            int msCarry = totalMillisecond / 1000;
            totalMillisecond %= 1000;

            int totalSecond = Second + other.Second + msCarry;
            int secCarry = totalSecond / 60;
            totalSecond %= 60;

            int totalMinute = Minute + other.Minute + secCarry;
            int minCarry = totalMinute / 60;
            totalMinute %= 60;

            int totalHour = (Hour + other.Hour + minCarry) % 24;

            return new Time(totalHour, totalMinute, totalSecond, totalMillisecond);
        }

        public override string ToString()
        {
            int hour12 = Hour % 12;
            string period = Hour < 12 ? "AM" : "PM";
            return $"{hour12:D2}:{Minute:D2}:{Second:D2}.{Millisecond:D3} {period}";
        }

        // validations
        private static bool ValidHour(int hour) => hour >= 0 && hour <= 23;
        private static bool ValidMillisecond(int millisecond) => millisecond >= 0 && millisecond <= 999;
        private static bool ValidMinute(int minute) => minute >= 0 && minute <= 59;
        private static bool ValidSecond(int second) => second >= 0 && second <= 59;
    }
}