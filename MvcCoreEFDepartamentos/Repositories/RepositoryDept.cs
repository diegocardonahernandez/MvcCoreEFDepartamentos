using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.EntityFrameworkCore;
using MvcCoreEFDepartamentos.Data;
using MvcCoreEFDepartamentos.Models;

namespace MvcCoreEFDepartamentos.Repositories
{
    public class RepositoryDept
    {
        public DeptContext context;

        public RepositoryDept(DeptContext context)
        {
            this.context = context;
        }

        public async Task<List<Dept>> GetDeptsAsync()
        {
            var consulta = from datos in this.context.Departamentos select datos;
            return await consulta.ToListAsync();
        }

        public async Task<Dept> GetDepartamento(int id)
        {
            var consulta = from datos in this.context.Departamentos
                           where datos.DeptNo == id
                           select datos;

            return await consulta.FirstOrDefaultAsync();
        }

        public async Task CreateHospitalAsync(int numero, string nombre, string localidad)
        {
            Dept newDept = new Dept
            {
                DeptNo = numero,
                Nombre = nombre,
                Loc = localidad
            };

            await this.context.Departamentos.AddAsync(newDept);
            await this.context.SaveChangesAsync();
        }

        public async Task DeleteDept(int id)
        {
            Dept dept = await this.GetDepartamento(id);
            this.context.Departamentos.Remove(dept);
            await this.context.SaveChangesAsync();
        }

        public async Task UpdateDept(int id, string nombre, string loc)
        {
            Dept dept = await this.GetDepartamento(id);
            dept.Nombre = nombre;
            dept.Loc = loc;
            await this.context.SaveChangesAsync();
        }

    }
}
