namespace Academy.Shared.Extension
{
    public static class ExceptionExtension
    {
        public static List<string> GetExceptionsDetails(this Exception oGenericApiResponse)
        {
            return new List<string>() { oGenericApiResponse.Message };
        }
    }
}
