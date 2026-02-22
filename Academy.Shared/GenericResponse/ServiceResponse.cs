namespace Academy.Shared.GenericResponse
{


    public class ServiceResponse<T>
    {

        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public List<string> Errors { get; set; }
        public DateTime Timestamp { get; set; }
        public int Count { get; set; }
        public int Id { get; set; }

        public ServiceResponse()
        {
            Errors = new List<string>();
            Timestamp = DateTime.UtcNow;
            Message = "Operation Completed successfully";
            Success = true;
            Count = 0;
        }
        public ServiceResponse(RepositoryResponse<T> oData)
        {
            Data = oData.Data;
            Errors = new List<string>();
            Timestamp = DateTime.UtcNow;
            Message = "Operation Completed successfully";
            Success = true;
            Count = oData.TotalCount;
        }
        public ServiceResponse(int nId)
        {
            Id = nId;
            Message = "Operation Completed successfully";
            Success = true;
            Errors = new List<string>();
            Timestamp = DateTime.UtcNow;
        }



        public ServiceResponse(T oData)
        {
            Data = oData;
            Success = true;
            Message = "Operation Completed successfully";
            Errors = new List<string>();
            Timestamp = DateTime.UtcNow;
        }
        public ServiceResponse(T oData, string sMessage)
        {
            Data = oData;
            Message = sMessage;
            Success = true;
            Errors = new List<string>();
            Timestamp = DateTime.UtcNow;
        }
        public ServiceResponse(List<string> lstErrors)
        {
            Success = false;
            Errors = lstErrors;
            Message = "Internal Server Error";
            Timestamp = DateTime.UtcNow;
        }

        public ServiceResponse(T oData, int nCount)
        {
            Data = oData;
            Count = nCount;
            Success = true;
            Message = "Operation Completed successfully";
            Errors = new List<string>();
            Timestamp = DateTime.UtcNow;
        }

        // Add this constructor for error messages
        public ServiceResponse(string errorMessage)
        {
            Success = false;
            Message = errorMessage;
            Errors = new List<string> { errorMessage };
            Timestamp = DateTime.UtcNow;
            Count = 0;
        }


    }
}
