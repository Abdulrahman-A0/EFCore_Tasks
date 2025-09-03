using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task.Data.Models;

namespace Task.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Ward> Wards { get; set; }
        public DbSet<Nurse> Nurses { get; set; }
        public DbSet<Drug> Drugs { get; set; }
        public DbSet<Consultant> Consultants { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=Route_EFCore_Task;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
        }

    }
}
