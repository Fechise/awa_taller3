using Microsoft.EntityFrameworkCore;
using ApiEmpleado.Models;

namespace ApiEmpleado.Data
{
    public class EmpleadoContext : DbContext
    {
        public EmpleadoContext(DbContextOptions<EmpleadoContext> options) : base(options)
        {
        }

        public DbSet<Empleado> Empleados { get; set; }
    }
}
