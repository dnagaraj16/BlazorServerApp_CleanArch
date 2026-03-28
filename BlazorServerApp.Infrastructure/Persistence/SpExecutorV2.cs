using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using System.Data;

namespace BlazorServerApp.Infrastructure.Persistence
{
    public sealed class SpExecutorV2
    {

        private readonly AppDbContext _db;
        public SpExecutorV2(AppDbContext db) => _db = db;

        // -----------------------------
        // 1) NON-QUERY (Insert/Update/Delete) - rows affected
        // -----------------------------
        public Task<int> ExecAsync(FormattableString sql, CancellationToken ct)
            => _db.Database.ExecuteSqlInterpolatedAsync(sql, ct); // rows affected [1](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.relationaldatabasefacadeextensions.executesqlinterpolatedasync?view=efcore-10.0)

        // Convenience aliases (optional)
        public Task<int> InsertAsync(FormattableString sql, CancellationToken ct) => ExecAsync(sql, ct);
        public Task<int> UpdateAsync(FormattableString sql, CancellationToken ct) => ExecAsync(sql, ct);
        public Task<int> DeleteAsync(FormattableString sql, CancellationToken ct) => ExecAsync(sql, ct);

        // -----------------------------
        // 2) NON-QUERY WITH OUTPUT PARAMETERS (NewId, StatusCode, etc.)
        // Caller passes SqlParameter(s) with Direction=Output and includes OUT/OUTPUT in SQL.
        // -----------------------------
        public async Task<(int RowsAffected, IReadOnlyDictionary<string, object?> Output)> ExecWithOutputAsync(
            FormattableString sql,
            DbParameter[] outputParams,
            CancellationToken ct)
        {
            var rows = await _db.Database.ExecuteSqlInterpolatedAsync(sql, ct);

            var dict = outputParams.ToDictionary(
                p => p.ParameterName ?? string.Empty,
                p => p.Value is DBNull ? null : p.Value);

            return (rows, dict);
        }

        // -----------------------------
        // 3) SELECT stored procedure returning rows mapped to an EF type
        // - Use entity types OR keyless types (DTO projections)
        // EF Core supports FromSql... to execute raw SQL / stored procedures returning rows. [3](https://www.entityframeworktutorial.net/efcore/working-with-stored-procedure-in-ef-core.aspx)[4](https://www.learnentityframeworkcore.com/raw-sql/from-sql)
        // -----------------------------
        public Task<List<T>> QueryAsync<T>(FormattableString sql, CancellationToken ct)
            where T : class
            => _db.Set<T>()
                  .FromSqlInterpolated(sql)
                  .AsNoTracking()
                  .ToListAsync(ct);

        public Task<T?> QuerySingleOrDefaultAsync<T>(FormattableString sql, CancellationToken ct)
            where T : class
            => _db.Set<T>()
                  .FromSqlInterpolated(sql)
                  .AsNoTracking()
                  .SingleOrDefaultAsync(ct);

        // -----------------------------
        // 4) SELECT + OUTPUT PARAMETERS together
        // Use a keyless result type when the SP does not map exactly to a tracked entity.
        // This pattern is commonly used with FromSql + output parameters. [5](https://erikej.github.io/efcore/2020/08/03/ef-core-call-stored-procedures-out-parameters.html)
        // -----------------------------
        public async Task<(List<T> Rows, IReadOnlyDictionary<string, object?> Output)> QueryWithOutputAsync<T>(
            string sqlRaw,                // easier to include "... OUTPUT" fragments
            DbParameter[] parameters,      // includes output param(s)
            CancellationToken ct)
            where T : class
        {
            var rows = await _db.Set<T>()
                .FromSqlRaw(sqlRaw, parameters)
                .AsNoTracking()
                .ToListAsync(ct);

            var dict = parameters
                .Where(p => p.Direction is ParameterDirection.Output or ParameterDirection.InputOutput)
                .ToDictionary(
                    p => p.ParameterName ?? string.Empty,
                    p => p.Value is DBNull ? null : p.Value);

            return (rows, dict);
        }

        // -----------------------------
        // 5) TRANSACTION helper (optional but recommended for multi-step CUD)
        // ExecuteSqlInterpolatedAsync does not start a transaction by itself. [1](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.relationaldatabasefacadeextensions.executesqlinterpolatedasync?view=efcore-10.0)
        // -----------------------------
        public async Task<T> InTransactionAsync<T>(Func<CancellationToken, Task<T>> work, CancellationToken ct)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
            {
                var result = await work(ct);
                await tx.CommitAsync(ct);
                return result;
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }

    }
}
