namespace WebApplication3.Services.Timestamp
{
    public interface ITimestampService
    {
        long TimestampSeconds();        // 10 цифр
        long TimestampMilliseconds();   // 13 цифр
        DateTime EpochTime();           // От 0001 года
    }
}
