using Academy.Shared.GenericResponse;

namespace Academy.Shared.Extension
{
    public static class ServiceResponseExtensions
    {
        // For single object
        public static bool HasData<T>(this ServiceResponse<T> response) where T : class
        {
            return response != null && response.Success && response.Data != null;
        }

        // For list of objects
        public static bool HasData<T>(this ServiceResponse<List<T>> response)
        {
            return response != null && response.Success && response.Data != null && response.Data.Any();
        }
    }
}
