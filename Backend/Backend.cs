namespace Backend
{
    public class Time
    {
        // Fields
        private int _hour;
        private int _millisecond;
        private int _minute;
        private int _second;

        // Contructor with different overloads
        public Time()
        {
            Hour = 0;
            Millisecond = 0;
            Minute = 0;
            Second = 0;
        }

        public Time(int hour)
        {
            _hour = ValidHour(hour);
        }

        public Time(int hour, int minute)
        {
            _hour = ValidHour(hour);
            _minute = ValidMinute(minute);
        }

        public Time(int hour, int minute, int second)
        {
            _hour = ValidHour(hour);
            _minute = ValidMinute(minute);
            _second = ValidSecond(second);
        }

        public Time(int hour, int minute, int second, int millisecond)
        {
            _hour = ValidHour(hour);
            _minute = ValidMinute(minute);
            _second = ValidSecond(second);
            _millisecond = ValidMillisecond(millisecond);

        }

        // Properties

        public int Hour
        {
            get => _hour;
            set => _hour = ValidHour(value);
        }

        public int Millisecond
        { 
            get => _millisecond;
            set => _millisecond = ValidMillisecond(value);
        }

        public int Minute
        {
            get => _minute;
            set => _minute = ValidMinute(value);
        }

        public int Second
        {
            get => _second;
            set => _second = ValidSecond(value);
        }

        // Public methods

        public override string ToString()
        {
            int hourr;
            if (Hour == 0)
            {
                hourr = 12;
                return $"{hourr:D2}:{Minute:D2}:{Second:D2}.{Millisecond:D3} AM";
            }
            else if (Hour < 12)
            {
                return $"{Hour:D2}:{Minute:D2}:{Second:D2}.{Millisecond:D3} AM";
            }
            else if (Hour == 12)
            {
                return $"{Hour:D2}:{Minute:D2}:{Second:D2}.{Millisecond:D3} PM";
            }
            else
            {
                hourr = Hour - 12;
                return $"{hourr:D2}:{Minute:D2}:{Second:D2}.{Millisecond:D3} PM";
            }
        }
        public int ToMilliseconds()
        {
            try
            {
                int HMillisecond;
                int MMinute;
                int MSecond;
                int Tmillisecond;

                HMillisecond = Hour * 3600000;
                MMinute = Minute * 60000;
                MSecond = Second * 1000;

                Tmillisecond = HMillisecond + MMinute + MSecond + Millisecond;

                return Tmillisecond;
            }
            catch
            {
                return 0;
            }
        }

        public int ToMinutes()
        {
            try
            {

                int Tminutes;
                Tminutes = ToMilliseconds() / 60000;

                return Tminutes;
          }
            catch
            {
                return 0;
            }
        }

        public int ToSeconds()
        {
            try
            {

                int Tsecond;
                Tsecond = ToMilliseconds() / 1000;

                return Tsecond;
            }
            catch
            {
                return 0;
            }
        }


        public bool IsOtherDay(Time T1)
        {
            int TTmillisecond;
            TTmillisecond = ToMilliseconds() + T1.ToMilliseconds();

            if ( TTmillisecond >= 86400000)
            {
                return true;
            }
          else
            {
                return false;
            }

        }
        public Time Add(Time T1)
        {
            int totalMillisecond;
            int carrySecond;
            int finalMillisecond;
            int carryMinute;
            int carryHour;
            int totalSecond;
            int finalSecond;
            int totalMinute;
            int finalHour;
            int finalMinute;
            int totalHour;

            totalMillisecond = Millisecond + T1.Millisecond;

            finalMillisecond = totalMillisecond % 1000;
            carrySecond = totalMillisecond / 1000;
            totalSecond = Second + T1.Second + carrySecond;

            finalSecond = totalSecond % 60;
            carryMinute = totalSecond / 60;
            totalMinute = Minute + T1.Minute + carryMinute;

            finalMinute = totalMinute % 60;
            carryHour = totalMinute / 60;
            totalHour = Hour + T1.Hour + carryHour;

            finalHour = totalHour % 24;

            return new Time(finalHour, finalMinute, finalSecond, finalMillisecond);
        }

        // Private methods

        private int ValidMillisecond(int Millisecond)
        {
            if (Millisecond >=  0  && Millisecond <=  999)
            {
                return Millisecond;
            }
            else
            {
                throw new Exception($"The millisecond: {Millisecond}, is not valid. ");
            }
        }


        private int ValidSecond(int Second)
        {
            if (Second >=  0  && Second <= 59)
            {
                return Second;
            }
            else
            {
                throw new Exception($"The second: {Second}, is not valid. ");
            }
        }


        private int ValidMinute(int Minute)
        {
            if (Minute >= 0  && Minute <= 59)
            {
                return Minute;
            }
            else
            {
                throw new Exception($"The minute: {Minute}, is not valid. ");
            }
        }

        private int ValidHour(int Hour)
        {
            if (Hour >= 0  && Hour <= 23)
            {
                return Hour;
            }
            else
            {
                throw new Exception($"The hour: {Hour}, is not valid. ");
            }

        }

     }


 }
    


