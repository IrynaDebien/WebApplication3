using System;

namespace WebApplication3.Services.Timestamp
{
    public class DefaultTimestampService : ITimestampService
    {

        public long TimestampSeconds()        // 10 цифр
        {
            return DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        }

        public long TimestampMilliseconds()   // 13 цифр
        {
            return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        }

        public DateTime EpochTime()           // От 0001 года
        {
            return DateTime.Now;
        }



    }
}
