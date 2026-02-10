using Microsoft.AspNetCore.Mvc;
using MvcCoreEFDepartamentos.Models;
using MvcCoreEFDepartamentos.Repositories;

namespace MvcCoreEFDepartamentos.Controllers
{
    public class DepartamentosController : Controller
    {
        private RepositoryDept repo;

        public DepartamentosController(RepositoryDept repo)
        {
            this.repo = repo;
        }
        public async Task<IActionResult> Index()
        {
            List<Dept> departamentos = await this.repo.GetDeptsAsync();
            return View(departamentos);
        }

        public async Task<IActionResult> Details(int id)
        {
            Dept departamento = await this.repo.GetDepartamento(id);
            return View(departamento);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Create(Dept dept)
        {
            await this.repo.CreateHospitalAsync(dept.DeptNo, dept.Nombre, dept.Loc);
            return RedirectToAction("index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            await this.repo.DeleteDept(id);
            return RedirectToAction("index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            Dept dept = await this.repo.GetDepartamento(id);
            return View(dept);
        }

        [HttpPost]

        public async Task<IActionResult> Edit(Dept dept)
        {
            await this.repo.UpdateDept(dept.DeptNo, dept.Nombre, dept.Loc);
            return RedirectToAction("index");
        }

    }
}
