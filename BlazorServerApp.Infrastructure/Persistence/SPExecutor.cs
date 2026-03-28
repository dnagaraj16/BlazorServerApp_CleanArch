using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlazorServerApp.Infrastructure.Persistence
{

    public sealed class SpExecutor
    {
        private readonly AppDbContext _db;
        public SpExecutor(AppDbContext db) => _db = db;

        public Task<int> ExecAsync(FormattableString sql, CancellationToken ct)
            => _db.Database.ExecuteSqlInterpolatedAsync(sql, ct); // parameterized [2](https://learn.microsoft.com/en-us/ef/core/querying/sql-queries)  
    }

//## can we extend this class to insert, update and delete using stored procedures




}
