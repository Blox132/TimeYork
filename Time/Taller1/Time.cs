using System;

namespace Taller1
{
    public class Time
    {
        private int _hour;
        private int _minute;
        private int _second;
        private int _millisecond;

        public int Hour => _hour;
        public int Minute => _minute;
        public int Second => _second;
        public int Millisecond => _millisecond;

        public Time() : this(0, 0, 0, 0) { }
        public Time(int hour) : this(hour, 0, 0, 0) { }
        public Time(int hour, int minute) : this(hour, minute, 0, 0) { }
        public Time(int hour, int minute, int second) : this(hour, minute, second, 0) { }
        public Time(int hour, int minute, int second, int millisecond)
        {
            _hour = ValidHour(hour);
            _minute = ValidMinute(minute);
            _second = ValidSecond(second);
            _millisecond = ValidMillisecond(millisecond);
        }

        private int ValidHour(int hour) => (hour >= 0 && hour <= 23) ? hour : throw new Exception($"The hour: {hour}, is not valid.");
        private int ValidMinute(int minute) => (minute >= 0 && minute <= 59) ? minute : throw new Exception($"The minute: {minute}, is not valid.");
        private int ValidSecond(int second) => (second >= 0 && second <= 59) ? second : throw new Exception($"The second: {second}, is not valid.");
        private int ValidMillisecond(int millisecond) => (millisecond >= 0 && millisecond <= 999) ? millisecond : throw new Exception($"The millisecond: {millisecond}, is not valid.");

        public long ToMilliseconds() => (long)_hour * 3600000 + _minute * 60000 + _second * 1000 + _millisecond;
        public double ToSeconds() => ToMilliseconds() / 1000.0;
        public double ToMinutes() => ToMilliseconds() / 60000.0;

        public bool IsOtherDay(Time other) => (this.ToMilliseconds() + other.ToMilliseconds()) >= 86400000;

        public override string ToString()
        {
            int h12 = _hour % 12;
            string tt = _hour < 12 ? "AM" : "PM";

            return $"{h12:D2}:{_minute:D2}:{_second:D2}.{_millisecond:D3} {tt}";
        }

        public Time Add(Time other)
        {
            int ms = _millisecond + other._millisecond;
            int s = _second + other._second + (ms / 1000);
            int m = _minute + other._minute + (s / 60);
            int h = _hour + other._hour + (m / 60);
            return new Time(h % 24, m % 60, s % 60, ms % 1000);
        }
    }
}