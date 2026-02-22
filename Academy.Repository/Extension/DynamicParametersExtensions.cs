using Dapper;

namespace Academy.Repository.Extension
{
    public static class DynamicParametersExtensions
    {
        public static string ToExecString(this DynamicParameters parameters, string procedureName)
        {
            var sql = $"EXEC {procedureName} \n";

            var paramList = parameters.ParameterNames.Select(name =>
            {
                object? value = parameters.Get<dynamic>(name);
                string formattedValue;

                if (value == null)
                    formattedValue = "NULL";
                else if (value is string || value is DateTime)
                    formattedValue = $"'{value}'";
                else if (value is bool b)
                    formattedValue = b ? "1" : "0";
                else
                    formattedValue = value.ToString();

                return $"    @{name}={formattedValue}";
            });

            sql += string.Join(",\n", paramList);
            return sql;
        }

    }
}
