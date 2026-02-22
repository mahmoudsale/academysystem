namespace Academy.Shared.GenericResponse
{
    public class RepositoryResponse<T>
    {

        public RepositoryResponse(T items, int totalCount)
        {
            Data = items;
            TotalCount = totalCount;
        }

        public int TotalCount { get; set; }
        public T? Data { get; set; }
    }
}
