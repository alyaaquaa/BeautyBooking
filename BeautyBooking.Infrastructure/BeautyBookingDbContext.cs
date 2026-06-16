using BeautyBooking.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyBooking.Infrastructure
{
    public class BeautyBookingDbContext : DbContext
    {
        public BeautyBookingDbContext(DbContextOptions<BeautyBookingDbContext> options)
            : base(options)
        {
        }

        // Utwórz tabelę Services na podstawie klasy Service.
        public DbSet<Service> Services { get; set; }

        public DbSet<Client> Clients { get; set; }

        public DbSet<Employee> Employees { get; set; }

        public DbSet<Reservation> Reservations { get; set; }

        public DbSet<Payment> Payments { get; set; }
    }
}
