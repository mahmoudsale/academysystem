namespace Academy.Repository
{
    public interface ITimeZoneConverter
    {
        DateTime ConvertToCityTime(DateTime utcDate);
    }
}
