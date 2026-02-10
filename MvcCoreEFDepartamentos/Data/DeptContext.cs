using Microsoft.EntityFrameworkCore;
using MvcCoreEFDepartamentos.Models;

namespace MvcCoreEFDepartamentos.Data
{
    public class DeptContext: DbContext
    {
        public DeptContext(DbContextOptions<DeptContext> options) : base(options) { }

        public DbSet<Dept> Departamentos { get; set; }
    }
}
