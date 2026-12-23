using System.Data;
using System.Data.Common;

namespace IsyApp.Infrastructure.Data;

internal static class StoredProcedure
{
    public static async Task ExecuteAsync(
        this IDbConnectionFactory factory, string name, CancellationToken ct,
        params (string Name, object? Value)[] parameters)
    {
        await using var connection = factory.Create();
        await using var command = await OpenAsync(connection, name, parameters, ct);
        await command.ExecuteNonQueryAsync(ct);
    }

    /// <summary>Para procedimientos que devuelven 1 (hecho) o 0.</summary>
    public static async Task<bool> SucceededAsync(
        this IDbConnectionFactory factory, string name, CancellationToken ct,
        params (string Name, object? Value)[] parameters)
    {
        await using var connection = factory.Create();
        await using var command = await OpenAsync(connection, name, parameters, ct);
        return Convert.ToInt32(await command.ExecuteScalarAsync(ct)) > 0;
    }

    public static async Task<T?> SingleAsync<T>(
        this IDbConnectionFactory factory, string name, Func<DbDataReader, T> map, CancellationToken ct,
        params (string Name, object? Value)[] parameters) where T : class
    {
        await using var connection = factory.Create();
        await using var command = await OpenAsync(connection, name, parameters, ct);
        await using var reader = await command.ExecuteReaderAsync(ct);
        return await reader.ReadAsync(ct) ? map(reader) : null;
    }

    public static DateTimeOffset GetOffset(this DbDataReader reader, string column) =>
        reader.GetFieldValue<DateTimeOffset>(reader.GetOrdinal(column));

    public static DateTimeOffset? GetNullableOffset(this DbDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : reader.GetFieldValue<DateTimeOffset>(ordinal);
    }

    private static async Task<DbCommand> OpenAsync(
        DbConnection connection, string name, (string Name, object? Value)[] parameters, CancellationToken ct)
    {
        await connection.OpenAsync(ct);
        var command = connection.CreateCommand();
        command.CommandText = name;
        command.CommandType = CommandType.StoredProcedure;

        foreach (var (parameterName, value) in parameters)
        {
            var parameter = command.CreateParameter();
            parameter.ParameterName = "@" + parameterName;
            parameter.Value = value ?? DBNull.Value;
            command.Parameters.Add(parameter);
        }

        return command;
    }
}
