using AutoSchool.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoSchool.Data;

public class AppDbContext : DbContext
{
    public DbSet<Category> Categories { get; set; }
    public DbSet<Student> Students { get; set; }
    public DbSet<Instructor> Instructors { get; set; }
    public DbSet<Car> Cars { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<Schedule> Schedules { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<Grade> Grades { get; set; }
    public DbSet<Attendance> Attendances { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=localhost;Database=AutoSchoolDb;Trusted_Connection=True;TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ========== 1. Category (10 шт) ==========
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "A", Description = "Мотоциклы" },
            new Category { Id = 2, Name = "B", Description = "Легковые автомобили" },
            new Category { Id = 3, Name = "C", Description = "Грузовые автомобили" },
            new Category { Id = 4, Name = "D", Description = "Автобусы" },
            new Category { Id = 5, Name = "E", Description = "Прицепы" },
            new Category { Id = 6, Name = "A1", Description = "Лёгкие мотоциклы" },
            new Category { Id = 7, Name = "B1", Description = "Трициклы и квадрициклы" },
            new Category { Id = 8, Name = "C1", Description = "Лёгкие грузовики" },
            new Category { Id = 9, Name = "D1", Description = "Малые автобусы" },
            new Category { Id = 10, Name = "M", Description = "Мопеды" }
        );

        // ========== 2. Instructor (10 шт) ==========
        modelBuilder.Entity<Instructor>().HasData(
            new Instructor { Id = 1, FullName = "Иванов Иван Иванович", Phone = "+7(999)111-11-11", LicenseNumber = "LIC-001", Specialization = "Вождение B", Status = "Активен" },
            new Instructor { Id = 2, FullName = "Петрова Мария Сергеевна", Phone = "+7(999)222-22-22", LicenseNumber = "LIC-002", Specialization = "Теория ПДД", Status = "Активен" },
            new Instructor { Id = 3, FullName = "Сидоров Алексей Викторович", Phone = "+7(999)333-33-33", LicenseNumber = "LIC-003", Specialization = "Вождение C", Status = "Активен" },
            new Instructor { Id = 4, FullName = "Кузнецова Ольга Дмитриевна", Phone = "+7(999)444-44-44", LicenseNumber = "LIC-004", Specialization = "Вождение A", Status = "Активен" },
            new Instructor { Id = 5, FullName = "Смирнов Денис Алексеевич", Phone = "+7(999)555-55-55", LicenseNumber = "LIC-005", Specialization = "Вождение D", Status = "В отпуске" },
            new Instructor { Id = 6, FullName = "Васильева Екатерина Игоревна", Phone = "+7(999)666-66-66", LicenseNumber = "LIC-006", Specialization = "Психология вождения", Status = "Активен" },
            new Instructor { Id = 7, FullName = "Николаев Павел Сергеевич", Phone = "+7(999)777-77-77", LicenseNumber = "LIC-007", Specialization = "Вождение B", Status = "Активен" },
            new Instructor { Id = 8, FullName = "Михайлова Анна Викторовна", Phone = "+7(999)888-88-88", LicenseNumber = "LIC-008", Specialization = "Первая помощь", Status = "Уволен" },
            new Instructor { Id = 9, FullName = "Егоров Артём Владимирович", Phone = "+7(999)999-99-99", LicenseNumber = "LIC-009", Specialization = "Вождение C", Status = "Активен" },
            new Instructor { Id = 10, FullName = "Тимофеева Наталья Петровна", Phone = "+7(999)000-00-00", LicenseNumber = "LIC-010", Specialization = "Теория ПДД", Status = "Активен" }
        );

        // ========== 3. Car (10 шт) ==========
        modelBuilder.Entity<Car>().HasData(
            new Car { Id = 1, Brand = "Hyundai", Model = "Solaris", PlateNumber = "А123ВС", Year = 2022, Status = "Доступен", InstructorId = 1 },
            new Car { Id = 2, Brand = "Kia", Model = "Rio", PlateNumber = "В456ОР", Year = 2021, Status = "На ТО", InstructorId = 1 },
            new Car { Id = 3, Brand = "KamAZ", Model = "5490", PlateNumber = "С789МР", Year = 2020, Status = "Доступен", InstructorId = 3 },
            new Car { Id = 4, Brand = "Lada", Model = "Vesta", PlateNumber = "Е012КН", Year = 2023, Status = "Доступен", InstructorId = 7 },
            new Car { Id = 5, Brand = "BMW", Model = "X5", PlateNumber = "Х345РО", Year = 2019, Status = "Неисправен", InstructorId = 1 },
            new Car { Id = 6, Brand = "Toyota", Model = "Corolla", PlateNumber = "У678СТ", Year = 2022, Status = "Доступен", InstructorId = 7 },
            new Car { Id = 7, Brand = "Honda", Model = "Civic", PlateNumber = "К901АМ", Year = 2021, Status = "Доступен", InstructorId = null },
            new Car { Id = 8, Brand = "Ford", Model = "Focus", PlateNumber = "М234НО", Year = 2020, Status = "На ТО", InstructorId = null },
            new Car { Id = 9, Brand = "Nissan", Model = "Qashqai", PlateNumber = "О567РР", Year = 2022, Status = "Доступен", InstructorId = 7 },
            new Car { Id = 10, Brand = "Renault", Model = "Logan", PlateNumber = "Р890ТТ", Year = 2023, Status = "Доступен", InstructorId = 1 }
        );

        // ========== 4. Student (10 шт) ==========
        modelBuilder.Entity<Student>().HasData(
            new Student { Id = 1, FullName = "Алексеев Дмитрий Петрович", Phone = "+7(999)111-22-33", Email = "alekseev@example.com", BirthDate = new DateTime(2000, 5, 12), StartDate = new DateTime(2025, 2, 1), EndDate = new DateTime(2025, 6, 1), GroupName = "B-25-1", CategoryId = 2, Status = "Обучается" },
            new Student { Id = 2, FullName = "Борисова Екатерина Андреевна", Phone = "+7(999)222-33-44", Email = "borisova@example.com", BirthDate = new DateTime(2001, 8, 23), StartDate = new DateTime(2025, 2, 1), EndDate = new DateTime(2025, 6, 1), GroupName = "B-25-1", CategoryId = 2, Status = "Обучается" },
            new Student { Id = 3, FullName = "Волков Сергей Николаевич", Phone = "+7(999)333-44-55", Email = "volkov@example.com", BirthDate = new DateTime(1999, 11, 2), StartDate = new DateTime(2025, 1, 15), EndDate = new DateTime(2025, 5, 15), GroupName = "A-25-1", CategoryId = 1, Status = "Обучается" },
            new Student { Id = 4, FullName = "Григорьева Анна Владимировна", Phone = "+7(999)444-55-66", Email = "grigorieva@example.com", BirthDate = new DateTime(2002, 3, 17), StartDate = new DateTime(2025, 3, 1), EndDate = null, GroupName = "C-25-1", CategoryId = 3, Status = "Обучается" },
            new Student { Id = 5, FullName = "Дмитриев Илья Олегович", Phone = "+7(999)555-66-77", Email = "dmitriev@example.com", BirthDate = new DateTime(2000, 7, 9), StartDate = new DateTime(2025, 2, 10), EndDate = null, GroupName = "B-25-2", CategoryId = 2, Status = "Обучается" },
            new Student { Id = 6, FullName = "Егорова Светлана Викторовна", Phone = "+7(999)666-77-88", Email = "egorova@example.com", BirthDate = new DateTime(2001, 12, 1), StartDate = new DateTime(2025, 1, 20), EndDate = new DateTime(2025, 5, 20), GroupName = "B-25-1", CategoryId = 2, Status = "Обучается" },
            new Student { Id = 7, FullName = "Жуков Максим Александрович", Phone = "+7(999)777-88-99", Email = "zhukov@example.com", BirthDate = new DateTime(1998, 4, 4), StartDate = new DateTime(2025, 2, 5), EndDate = null, GroupName = "C-25-1", CategoryId = 3, Status = "Обучается" },
            new Student { Id = 8, FullName = "Зайцева Татьяна Сергеевна", Phone = "+7(999)888-99-00", Email = "zaitceva@example.com", BirthDate = new DateTime(2003, 6, 18), StartDate = new DateTime(2025, 3, 1), EndDate = null, GroupName = "B-25-2", CategoryId = 2, Status = "Обучается" },
            new Student { Id = 9, FullName = "Иванов Кирилл Денисович", Phone = "+7(999)999-00-11", Email = "ivanov_k@example.com", BirthDate = new DateTime(2000, 9, 22), StartDate = new DateTime(2025, 1, 10), EndDate = new DateTime(2025, 5, 10), GroupName = "A-25-1", CategoryId = 1, Status = "Завершил" },
            new Student { Id = 10, FullName = "Козлова Мария Петровна", Phone = "+7(999)000-11-22", Email = "kozlova@example.com", BirthDate = new DateTime(2002, 2, 14), StartDate = new DateTime(2025, 2, 15), EndDate = null, GroupName = "B-25-2", CategoryId = 2, Status = "Обучается" }
        );

        // ========== 5. Course (10 шт) ==========
        modelBuilder.Entity<Course>().HasData(
            new Course { Id = 1, Name = "Подготовка водителей категории B", CategoryId = 2, TheoryHours = 130, PracticeHours = 56, Cost = 35000m, Description = "Полный курс обучения на легковой автомобиль" },
            new Course { Id = 2, Name = "Подготовка водителей категории A", CategoryId = 1, TheoryHours = 100, PracticeHours = 40, Cost = 28000m, Description = "Обучение управлению мотоциклом" },
            new Course { Id = 3, Name = "Подготовка водителей категории C", CategoryId = 3, TheoryHours = 160, PracticeHours = 70, Cost = 45000m, Description = "Курс для грузовых автомобилей" },
            new Course { Id = 4, Name = "Повышение квалификации B->B1", CategoryId = 7, TheoryHours = 40, PracticeHours = 20, Cost = 15000m, Description = "Переподготовка на трициклы" },
            new Course { Id = 5, Name = "Подготовка водителей категории D", CategoryId = 4, TheoryHours = 200, PracticeHours = 80, Cost = 55000m, Description = "Управление автобусами" },
            new Course { Id = 6, Name = "Экспресс-курс категории B", CategoryId = 2, TheoryHours = 80, PracticeHours = 40, Cost = 25000m, Description = "Интенсив для опытных водителей" },
            new Course { Id = 7, Name = "Подготовка водителей категории A1", CategoryId = 6, TheoryHours = 80, PracticeHours = 30, Cost = 20000m, Description = "Лёгкие мотоциклы до 125 см³" },
            new Course { Id = 8, Name = "Переподготовка C->C1", CategoryId = 8, TheoryHours = 50, PracticeHours = 25, Cost = 18000m, Description = "Лёгкие грузовики" },
            new Course { Id = 9, Name = "Курс безопасности вождения", CategoryId = 2, TheoryHours = 30, PracticeHours = 10, Cost = 12000m, Description = "Контраварийное вождение" },
            new Course { Id = 10, Name = "Подготовка к теоретическому экзамену", CategoryId = 2, TheoryHours = 40, PracticeHours = 0, Cost = 8000m, Description = "Только теория ПДД" }
        );

        // ========== 6. Schedule (10 шт) ==========
        modelBuilder.Entity<Schedule>().HasData(
            new Schedule { Id = 1, Date = new DateTime(2025, 4, 1), TimeStart = new TimeSpan(9, 0, 0), TimeEnd = new TimeSpan(11, 0, 0), Type = "Теория", GroupName = "B-25-1", InstructorId = 2, CarId = null, Classroom = "Ауд. 101", Topic = "ПДД: общие положения" },
            new Schedule { Id = 2, Date = new DateTime(2025, 4, 2), TimeStart = new TimeSpan(14, 0, 0), TimeEnd = new TimeSpan(16, 0, 0), Type = "Практика", GroupName = "B-25-1", InstructorId = 1, CarId = 1, Classroom = null, Topic = "Первое вождение" },
            new Schedule { Id = 3, Date = new DateTime(2025, 4, 3), TimeStart = new TimeSpan(10, 0, 0), TimeEnd = new TimeSpan(12, 0, 0), Type = "Теория", GroupName = "A-25-1", InstructorId = 4, CarId = null, Classroom = "Ауд. 202", Topic = "Устройство мотоцикла" },
            new Schedule { Id = 4, Date = new DateTime(2025, 4, 4), TimeStart = new TimeSpan(15, 0, 0), TimeEnd = new TimeSpan(17, 0, 0), Type = "Практика", GroupName = "C-25-1", InstructorId = 3, CarId = 3, Classroom = null, Topic = "Управление грузовиком" },
            new Schedule { Id = 5, Date = new DateTime(2025, 4, 5), TimeStart = new TimeSpan(9, 0, 0), TimeEnd = new TimeSpan(11, 0, 0), Type = "Теория", GroupName = "B-25-2", InstructorId = 10, CarId = null, Classroom = "Ауд. 101", Topic = "Медицинская помощь" },
            new Schedule { Id = 6, Date = new DateTime(2025, 4, 8), TimeStart = new TimeSpan(12, 0, 0), TimeEnd = new TimeSpan(14, 0, 0), Type = "Практика", GroupName = "B-25-2", InstructorId = 7, CarId = 4, Classroom = null, Topic = "Парковка" },
            new Schedule { Id = 7, Date = new DateTime(2025, 4, 9), TimeStart = new TimeSpan(11, 0, 0), TimeEnd = new TimeSpan(13, 0, 0), Type = "Теория", GroupName = "B-25-1", InstructorId = 2, CarId = null, Classroom = "Ауд. 101", Topic = "Дорожные знаки" },
            new Schedule { Id = 8, Date = new DateTime(2025, 4, 10), TimeStart = new TimeSpan(16, 0, 0), TimeEnd = new TimeSpan(18, 0, 0), Type = "Практика", GroupName = "B-25-1", InstructorId = 1, CarId = 6, Classroom = null, Topic = "Вождение в городе" },
            new Schedule { Id = 9, Date = new DateTime(2025, 4, 11), TimeStart = new TimeSpan(9, 0, 0), TimeEnd = new TimeSpan(11, 0, 0), Type = "Теория", GroupName = "C-25-1", InstructorId = 2, CarId = null, Classroom = "Ауд. 203", Topic = "Правила перевозки грузов" },
            new Schedule { Id = 10, Date = new DateTime(2025, 4, 12), TimeStart = new TimeSpan(14, 0, 0), TimeEnd = new TimeSpan(16, 0, 0), Type = "Практика", GroupName = "A-25-1", InstructorId = 4, CarId = null, Classroom = null, Topic = "Упражнения на площадке" }
        );

        // ========== 7. Payment (10 шт) ==========
        modelBuilder.Entity<Payment>().HasData(
            new Payment { Id = 1, StudentId = 1, Amount = 35000m, PaymentDate = new DateTime(2025, 1, 15), Type = "Наличные", Status = "Оплачено", Comment = "Полная стоимость курса B" },
            new Payment { Id = 2, StudentId = 2, Amount = 17500m, PaymentDate = new DateTime(2025, 1, 20), Type = "Карта", Status = "Частично", Comment = "Первая половина" },
            new Payment { Id = 3, StudentId = 3, Amount = 28000m, PaymentDate = new DateTime(2025, 1, 10), Type = "Наличные", Status = "Оплачено", Comment = "Категория A" },
            new Payment { Id = 4, StudentId = 4, Amount = 22500m, PaymentDate = new DateTime(2025, 2, 20), Type = "Рассрочка", Status = "Частично", Comment = "50% предоплата" },
            new Payment { Id = 5, StudentId = 5, Amount = 35000m, PaymentDate = new DateTime(2025, 1, 25), Type = "Карта", Status = "Оплачено", Comment = "Полная оплата" },
            new Payment { Id = 6, StudentId = 6, Amount = 20000m, PaymentDate = new DateTime(2025, 1, 5), Type = "Наличные", Status = "Оплачено", Comment = "Частично" },
            new Payment { Id = 7, StudentId = 7, Amount = 45000m, PaymentDate = new DateTime(2025, 2, 1), Type = "Карта", Status = "Оплачено", Comment = "Категория C" },
            new Payment { Id = 8, StudentId = 8, Amount = 10000m, PaymentDate = new DateTime(2025, 2, 10), Type = "Наличные", Status = "Не оплачено", Comment = "Аванс" },
            new Payment { Id = 9, StudentId = 9, Amount = 28000m, PaymentDate = new DateTime(2024, 12, 20), Type = "Карта", Status = "Оплачено", Comment = "Категория A (завершил)" },
            new Payment { Id = 10, StudentId = 10, Amount = 35000m, PaymentDate = new DateTime(2025, 2, 5), Type = "Рассрочка", Status = "Частично", Comment = "Первая часть" }
        );

        // ========== 8. Grade (10 шт) ==========
        modelBuilder.Entity<Grade>().HasData(
            new Grade { Id = 1, StudentId = 1, Type = "Теория", Value = "5", Date = new DateTime(2025, 3, 15), Comment = "Экзамен ПДД" },
            new Grade { Id = 2, StudentId = 2, Type = "Практика", Value = "4", Date = new DateTime(2025, 3, 20), Comment = "Вождение в городе" },
            new Grade { Id = 3, StudentId = 3, Type = "Экзамен", Value = "Зачтено", Date = new DateTime(2025, 4, 1), Comment = "Внутренний экзамен" },
            new Grade { Id = 4, StudentId = 4, Type = "Теория", Value = "3", Date = new DateTime(2025, 3, 25), Comment = "Пересдача возможна" },
            new Grade { Id = 5, StudentId = 5, Type = "Практика", Value = "5", Date = new DateTime(2025, 3, 28), Comment = "Отличное вождение" },
            new Grade { Id = 6, StudentId = 6, Type = "Теория", Value = "4", Date = new DateTime(2025, 3, 10), Comment = "Хорошее знание знаков" },
            new Grade { Id = 7, StudentId = 7, Type = "Практика", Value = "3", Date = new DateTime(2025, 4, 2), Comment = "Нужно больше практики" },
            new Grade { Id = 8, StudentId = 8, Type = "Теория", Value = "5", Date = new DateTime(2025, 3, 18), Comment = "Отлично" },
            new Grade { Id = 9, StudentId = 9, Type = "Экзамен", Value = "Не зачтено", Date = new DateTime(2025, 3, 5), Comment = "Грубые ошибки на площадке" },
            new Grade { Id = 10, StudentId = 10, Type = "Теория", Value = "4", Date = new DateTime(2025, 3, 22), Comment = "Хорошо" }
        );

        // ========== 9. Attendance (10 шт) ==========
        modelBuilder.Entity<Attendance>().HasData(
            new Attendance { Id = 1, StudentId = 1, ScheduleId = 1, IsPresent = true, Comment = null },
            new Attendance { Id = 2, StudentId = 2, ScheduleId = 1, IsPresent = true, Comment = null },
            new Attendance { Id = 3, StudentId = 1, ScheduleId = 2, IsPresent = true, Comment = null },
            new Attendance { Id = 4, StudentId = 3, ScheduleId = 3, IsPresent = false, Comment = "Болеет" },
            new Attendance { Id = 5, StudentId = 4, ScheduleId = 4, IsPresent = true, Comment = null },
            new Attendance { Id = 6, StudentId = 5, ScheduleId = 5, IsPresent = true, Comment = null },
            new Attendance { Id = 7, StudentId = 6, ScheduleId = 6, IsPresent = false, Comment = "Опоздал" },
            new Attendance { Id = 8, StudentId = 7, ScheduleId = 4, IsPresent = true, Comment = null },
            new Attendance { Id = 9, StudentId = 8, ScheduleId = 5, IsPresent = true, Comment = null },
            new Attendance { Id = 10, StudentId = 10, ScheduleId = 6, IsPresent = true, Comment = null }
        );
    }
}
