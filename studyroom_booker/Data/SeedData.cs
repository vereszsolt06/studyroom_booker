using Microsoft.AspNetCore.Identity;
using studyroom_booker.Models;
using studyroom_booker.Services;

namespace studyroom_booker.Data;

public static class SeedData
{
    private static readonly (string NeptunCode, string Name)[] ExtraStudents =
    [
        ("JKL012", "Szabó Dóra"),
        ("MNO345", "Tóth Máté"),
        ("PQR678", "Kovács Réka"),
        ("STU901", "Horváth Gergő"),
        ("VWX234", "Varga Lilla"),
        ("YZA567", "Kiss Dániel"),
        ("BCD890", "Molnár Zsófi"),
        ("EFG123", "Farkas Ádám"),
        ("HIJ456", "Papp Eszter"),
        ("KLM789", "Balogh Marcell"),
    ];

    public static void Seed(AppDbContext db)
    {
        if (db.Rooms.Any())
        {
            return;
        }

        var hasher = new PasswordHasher<User>();

        var admin = new User { NeptunCode = "ADMIN1", Name = "Admin", IsAdmin = true };
        admin.PasswordHash = hasher.HashPassword(admin, "admin123");
        var anna = new User { NeptunCode = "ABC123", Name = "Kiss Anna" };
        anna.PasswordHash = hasher.HashPassword(anna, "jelszo123");
        var bence = new User { NeptunCode = "DEF456", Name = "Nagy Bence" };
        bence.PasswordHash = hasher.HashPassword(bence, "jelszo123");

        var extraUsers = ExtraStudents.Select(s => new User { NeptunCode = s.NeptunCode, Name = s.Name }).ToList();

        foreach (var user in extraUsers)
        {
            user.PasswordHash = hasher.HashPassword(user, "jelszo123");
        }

        db.Users.AddRange(admin, anna, bence);
        db.Users.AddRange(extraUsers);

        var rooms = new List<Room>
        {
            new() { Name = "Csendes fülke 1", Capacity = 1, Equipment = "asztali lámpa" },
            new() { Name = "Csendes fülke 2", Capacity = 1, Equipment = "asztali lámpa" },
            new() { Name = "Csoportszoba A", Capacity = 4, Equipment = "tábla" },
            new() { Name = "Csoportszoba B", Capacity = 6, Equipment = "tábla, TV" },
            new() { Name = "Számítógépes terem", Capacity = 8, Equipment = "8 PC, projektor" },
            new() { Name = "Nagy tanulóterem", Capacity = 12, Equipment = "projektor, tábla" },
        };
        db.Rooms.AddRange(rooms);

        var today = DateOnly.FromDateTime(DateTime.Today);
        var bookings = new List<Booking>
        {
            new() { Room = rooms[2], User = anna, Date = today, StartHour = 10, EndHour = 12, PeopleCount = 3, Note = "Matek ZH" },
            new() { Room = rooms[2], User = bence, Date = today, StartHour = 14, EndHour = 16, PeopleCount = 2 },
            new() { Room = rooms[0], User = anna, Date = today.AddDays(1), StartHour = 9, EndHour = 11 },
            new() { Room = rooms[5], User = bence, Date = today.AddDays(1), StartHour = 16, EndHour = 19, PeopleCount = 8, Note = "Csoportos tanulás" },
        };

        AddGeneratedBookings(bookings, rooms, [anna, bence, .. extraUsers], today);
        db.Bookings.AddRange(bookings);

        db.SaveChanges();
    }

    private static void AddGeneratedBookings(List<Booking> bookings, List<Room> rooms, List<User> students, DateOnly today)
    {
        var random = new Random(2026);

        for (var date = today.AddDays(-28); date <= today.AddDays(7); date = date.AddDays(1))
        {
            var weekendFactor = (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday) ? 0.4 : 1.0;

            foreach (var room in rooms)
            {
                var hour = BookingRules.OpeningHour;

                while (hour < BookingRules.ClosingHour)
                {
                    var chance = (hour < 14 ? 0.4 : 0.7) * weekendFactor;

                    if (random.NextDouble() >= chance)
                    {
                        hour++;
                        continue;
                    }

                    var end = Math.Min(hour + random.Next(1, BookingRules.MaxHours + 1), BookingRules.ClosingHour);
                    var student = students.OrderBy(_ => random.Next()).FirstOrDefault(s => IsFree(bookings, b => b.User == s, date, hour, end));

                    if (student == null || !IsFree(bookings, b => b.Room == room, date, hour, end))
                    {
                        hour++;
                        continue;
                    }

                    bookings.Add(new Booking { Room = room, User = student, Date = date, StartHour = hour, EndHour = end, PeopleCount = random.Next(1, room.Capacity + 1) });
                    hour = end;
                }
            }
        }
    }

    private static bool IsFree(List<Booking> bookings, Func<Booking, bool> sameOwner, DateOnly date, int start, int end) =>
        !bookings.Any(b => b.Date == date && sameOwner(b) && BookingRules.Overlaps(start, end, b.StartHour, b.EndHour));
}