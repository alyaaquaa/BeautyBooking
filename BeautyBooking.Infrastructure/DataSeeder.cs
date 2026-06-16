using BeautyBooking.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyBooking.Infrastructure
{
    public class DataSeeder
    {
        private readonly BeautyBookingDbContext _context;

        public DataSeeder(BeautyBookingDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            if (!_context.Clients.Any())
            {
                _context.Clients.AddRange(
                    new Client
                    {
                        FirstName = "Anna",
                        LastName = "Kowalska",
                        Email = "anna.kowalska@example.com",
                        PhoneNumber = "500100200"
                    },
                    new Client
                    {
                        FirstName = "Maria",
                        LastName = "Nowak",
                        Email = "maria.nowak@example.com",
                        PhoneNumber = "600300400"
                    }
                );
            }

            if (!_context.Employees.Any())
            {
                _context.Employees.AddRange(
                    new Employee
                    {
                        FirstName = "Katarzyna",
                        LastName = "Wiśniewska",
                        Position = "Kosmetyczka"
                    },
                    new Employee
                    {
                        FirstName = "Olga",
                        LastName = "Zielińska",
                        Position = "Stylistka paznokci"
                    }
                );
            }

            if (!_context.Services.Any())
            {
                _context.Services.AddRange(
                    new Service
                    {
                        Name = "Manicure hybrydowy",
                        Description = "Stylizacja paznokci metodą hybrydową.",
                        Price = 120,
                        DurationMinutes = 90
                    },
                    new Service
                    {
                        Name = "Pedicure kosmetyczny",
                        Description = "Podstawowy zabieg pielęgnacyjny stóp.",
                        Price = 140,
                        DurationMinutes = 75
                    },
                    new Service
                    {
                        Name = "Laminacja brwi",
                        Description = "Zabieg stylizacji i utrwalenia kształtu brwi.",
                        Price = 100,
                        DurationMinutes = 60
                    }
                );
            }

            await _context.SaveChangesAsync();

            if (!_context.Reservations.Any())
            {
                _context.Reservations.Add(
                    new Reservation
                    {
                        ClientId = 1,
                        EmployeeId = 1,
                        ServiceId = 1,
                        ReservationDate = DateTime.Now.AddDays(2),
                        Status = "Zaplanowana",
                        Notes = "Klientka prosi o jasny kolor."
                    }
                );
            }


            if (!_context.Payments.Any())
            {
                var reservation = _context.Reservations.FirstOrDefault();

                if (reservation != null)
                {
                    _context.Payments.Add(
                        new Payment
                        {
                            ReservationId = reservation.Id,
                            Amount = 120,
                            PaymentDate = DateTime.Now,
                            PaymentMethod = "Gotówka",
                            IsPaid = true
                        }
                    );

                    await _context.SaveChangesAsync();
                }

            }
        }
    }
}

