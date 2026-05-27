using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AutoSchool.Migrations
{
    /// <inheritdoc />
    public partial class first : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Instructors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    LicenseNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Specialization = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Instructors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    TheoryHours = table.Column<int>(type: "int", nullable: false),
                    PracticeHours = table.Column<int>(type: "int", nullable: false),
                    Cost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Courses_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    BirthDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GroupName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CategoryId = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Students_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Cars",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Brand = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Model = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PlateNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    InstructorId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cars", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cars_Instructors_InstructorId",
                        column: x => x.InstructorId,
                        principalTable: "Instructors",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Grades",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Grades", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Grades_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payments_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Schedules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TimeStart = table.Column<TimeSpan>(type: "time", nullable: false),
                    TimeEnd = table.Column<TimeSpan>(type: "time", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GroupName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    InstructorId = table.Column<int>(type: "int", nullable: true),
                    CarId = table.Column<int>(type: "int", nullable: true),
                    Classroom = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Topic = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Schedules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Schedules_Cars_CarId",
                        column: x => x.CarId,
                        principalTable: "Cars",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Schedules_Instructors_InstructorId",
                        column: x => x.InstructorId,
                        principalTable: "Instructors",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Attendances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    ScheduleId = table.Column<int>(type: "int", nullable: false),
                    IsPresent = table.Column<bool>(type: "bit", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attendances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Attendances_Schedules_ScheduleId",
                        column: x => x.ScheduleId,
                        principalTable: "Schedules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Attendances_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Cars",
                columns: new[] { "Id", "Brand", "InstructorId", "Model", "PlateNumber", "Status", "Year" },
                values: new object[,]
                {
                    { 7, "Honda", null, "Civic", "К901АМ", "Доступен", 2021 },
                    { 8, "Ford", null, "Focus", "М234НО", "На ТО", 2020 }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Мотоциклы", "A" },
                    { 2, "Легковые автомобили", "B" },
                    { 3, "Грузовые автомобили", "C" },
                    { 4, "Автобусы", "D" },
                    { 5, "Прицепы", "E" },
                    { 6, "Лёгкие мотоциклы", "A1" },
                    { 7, "Трициклы и квадрициклы", "B1" },
                    { 8, "Лёгкие грузовики", "C1" },
                    { 9, "Малые автобусы", "D1" },
                    { 10, "Мопеды", "M" }
                });

            migrationBuilder.InsertData(
                table: "Instructors",
                columns: new[] { "Id", "FullName", "LicenseNumber", "Phone", "Specialization", "Status" },
                values: new object[,]
                {
                    { 1, "Иванов Иван Иванович", "LIC-001", "+7(999)111-11-11", "Вождение B", "Активен" },
                    { 2, "Петрова Мария Сергеевна", "LIC-002", "+7(999)222-22-22", "Теория ПДД", "Активен" },
                    { 3, "Сидоров Алексей Викторович", "LIC-003", "+7(999)333-33-33", "Вождение C", "Активен" },
                    { 4, "Кузнецова Ольга Дмитриевна", "LIC-004", "+7(999)444-44-44", "Вождение A", "Активен" },
                    { 5, "Смирнов Денис Алексеевич", "LIC-005", "+7(999)555-55-55", "Вождение D", "В отпуске" },
                    { 6, "Васильева Екатерина Игоревна", "LIC-006", "+7(999)666-66-66", "Психология вождения", "Активен" },
                    { 7, "Николаев Павел Сергеевич", "LIC-007", "+7(999)777-77-77", "Вождение B", "Активен" },
                    { 8, "Михайлова Анна Викторовна", "LIC-008", "+7(999)888-88-88", "Первая помощь", "Уволен" },
                    { 9, "Егоров Артём Владимирович", "LIC-009", "+7(999)999-99-99", "Вождение C", "Активен" },
                    { 10, "Тимофеева Наталья Петровна", "LIC-010", "+7(999)000-00-00", "Теория ПДД", "Активен" }
                });

            migrationBuilder.InsertData(
                table: "Cars",
                columns: new[] { "Id", "Brand", "InstructorId", "Model", "PlateNumber", "Status", "Year" },
                values: new object[,]
                {
                    { 1, "Hyundai", 1, "Solaris", "А123ВС", "Доступен", 2022 },
                    { 2, "Kia", 1, "Rio", "В456ОР", "На ТО", 2021 },
                    { 3, "KamAZ", 3, "5490", "С789МР", "Доступен", 2020 },
                    { 4, "Lada", 7, "Vesta", "Е012КН", "Доступен", 2023 },
                    { 5, "BMW", 1, "X5", "Х345РО", "Неисправен", 2019 },
                    { 6, "Toyota", 7, "Corolla", "У678СТ", "Доступен", 2022 },
                    { 9, "Nissan", 7, "Qashqai", "О567РР", "Доступен", 2022 },
                    { 10, "Renault", 1, "Logan", "Р890ТТ", "Доступен", 2023 }
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "CategoryId", "Cost", "Description", "Name", "PracticeHours", "TheoryHours" },
                values: new object[,]
                {
                    { 1, 2, 35000m, "Полный курс обучения на легковой автомобиль", "Подготовка водителей категории B", 56, 130 },
                    { 2, 1, 28000m, "Обучение управлению мотоциклом", "Подготовка водителей категории A", 40, 100 },
                    { 3, 3, 45000m, "Курс для грузовых автомобилей", "Подготовка водителей категории C", 70, 160 },
                    { 4, 7, 15000m, "Переподготовка на трициклы", "Повышение квалификации B->B1", 20, 40 },
                    { 5, 4, 55000m, "Управление автобусами", "Подготовка водителей категории D", 80, 200 },
                    { 6, 2, 25000m, "Интенсив для опытных водителей", "Экспресс-курс категории B", 40, 80 },
                    { 7, 6, 20000m, "Лёгкие мотоциклы до 125 см³", "Подготовка водителей категории A1", 30, 80 },
                    { 8, 8, 18000m, "Лёгкие грузовики", "Переподготовка C->C1", 25, 50 },
                    { 9, 2, 12000m, "Контраварийное вождение", "Курс безопасности вождения", 10, 30 },
                    { 10, 2, 8000m, "Только теория ПДД", "Подготовка к теоретическому экзамену", 0, 40 }
                });

            migrationBuilder.InsertData(
                table: "Schedules",
                columns: new[] { "Id", "CarId", "Classroom", "Date", "GroupName", "InstructorId", "TimeEnd", "TimeStart", "Topic", "Type" },
                values: new object[,]
                {
                    { 1, null, "Ауд. 101", new DateTime(2025, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "B-25-1", 2, new TimeSpan(0, 11, 0, 0, 0), new TimeSpan(0, 9, 0, 0, 0), "ПДД: общие положения", "Теория" },
                    { 3, null, "Ауд. 202", new DateTime(2025, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "A-25-1", 4, new TimeSpan(0, 12, 0, 0, 0), new TimeSpan(0, 10, 0, 0, 0), "Устройство мотоцикла", "Теория" },
                    { 5, null, "Ауд. 101", new DateTime(2025, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "B-25-2", 10, new TimeSpan(0, 11, 0, 0, 0), new TimeSpan(0, 9, 0, 0, 0), "Медицинская помощь", "Теория" },
                    { 7, null, "Ауд. 101", new DateTime(2025, 4, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "B-25-1", 2, new TimeSpan(0, 13, 0, 0, 0), new TimeSpan(0, 11, 0, 0, 0), "Дорожные знаки", "Теория" },
                    { 9, null, "Ауд. 203", new DateTime(2025, 4, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "C-25-1", 2, new TimeSpan(0, 11, 0, 0, 0), new TimeSpan(0, 9, 0, 0, 0), "Правила перевозки грузов", "Теория" },
                    { 10, null, null, new DateTime(2025, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "A-25-1", 4, new TimeSpan(0, 16, 0, 0, 0), new TimeSpan(0, 14, 0, 0, 0), "Упражнения на площадке", "Практика" }
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "BirthDate", "CategoryId", "Email", "EndDate", "FullName", "GroupName", "Phone", "StartDate", "Status" },
                values: new object[,]
                {
                    { 1, new DateTime(2000, 5, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "alekseev@example.com", new DateTime(2025, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Алексеев Дмитрий Петрович", "B-25-1", "+7(999)111-22-33", new DateTime(2025, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Обучается" },
                    { 2, new DateTime(2001, 8, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "borisova@example.com", new DateTime(2025, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Борисова Екатерина Андреевна", "B-25-1", "+7(999)222-33-44", new DateTime(2025, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Обучается" },
                    { 3, new DateTime(1999, 11, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "volkov@example.com", new DateTime(2025, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Волков Сергей Николаевич", "A-25-1", "+7(999)333-44-55", new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Обучается" },
                    { 4, new DateTime(2002, 3, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "grigorieva@example.com", null, "Григорьева Анна Владимировна", "C-25-1", "+7(999)444-55-66", new DateTime(2025, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Обучается" },
                    { 5, new DateTime(2000, 7, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "dmitriev@example.com", null, "Дмитриев Илья Олегович", "B-25-2", "+7(999)555-66-77", new DateTime(2025, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Обучается" },
                    { 6, new DateTime(2001, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "egorova@example.com", new DateTime(2025, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Егорова Светлана Викторовна", "B-25-1", "+7(999)666-77-88", new DateTime(2025, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Обучается" },
                    { 7, new DateTime(1998, 4, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "zhukov@example.com", null, "Жуков Максим Александрович", "C-25-1", "+7(999)777-88-99", new DateTime(2025, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Обучается" },
                    { 8, new DateTime(2003, 6, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "zaitceva@example.com", null, "Зайцева Татьяна Сергеевна", "B-25-2", "+7(999)888-99-00", new DateTime(2025, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Обучается" },
                    { 9, new DateTime(2000, 9, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "ivanov_k@example.com", new DateTime(2025, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Иванов Кирилл Денисович", "A-25-1", "+7(999)999-00-11", new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Завершил" },
                    { 10, new DateTime(2002, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "kozlova@example.com", null, "Козлова Мария Петровна", "B-25-2", "+7(999)000-11-22", new DateTime(2025, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Обучается" }
                });

            migrationBuilder.InsertData(
                table: "Attendances",
                columns: new[] { "Id", "Comment", "IsPresent", "ScheduleId", "StudentId" },
                values: new object[,]
                {
                    { 1, null, true, 1, 1 },
                    { 2, null, true, 1, 2 },
                    { 4, "Болеет", false, 3, 3 },
                    { 6, null, true, 5, 5 },
                    { 9, null, true, 5, 8 }
                });

            migrationBuilder.InsertData(
                table: "Grades",
                columns: new[] { "Id", "Comment", "Date", "StudentId", "Type", "Value" },
                values: new object[,]
                {
                    { 1, "Экзамен ПДД", new DateTime(2025, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Теория", "5" },
                    { 2, "Вождение в городе", new DateTime(2025, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Практика", "4" },
                    { 3, "Внутренний экзамен", new DateTime(2025, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "Экзамен", "Зачтено" },
                    { 4, "Пересдача возможна", new DateTime(2025, 3, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "Теория", "3" },
                    { 5, "Отличное вождение", new DateTime(2025, 3, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, "Практика", "5" },
                    { 6, "Хорошее знание знаков", new DateTime(2025, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, "Теория", "4" },
                    { 7, "Нужно больше практики", new DateTime(2025, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, "Практика", "3" },
                    { 8, "Отлично", new DateTime(2025, 3, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, "Теория", "5" },
                    { 9, "Грубые ошибки на площадке", new DateTime(2025, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 9, "Экзамен", "Не зачтено" },
                    { 10, "Хорошо", new DateTime(2025, 3, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, "Теория", "4" }
                });

            migrationBuilder.InsertData(
                table: "Payments",
                columns: new[] { "Id", "Amount", "Comment", "PaymentDate", "Status", "StudentId", "Type" },
                values: new object[,]
                {
                    { 1, 35000m, "Полная стоимость курса B", new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Оплачено", 1, "Наличные" },
                    { 2, 17500m, "Первая половина", new DateTime(2025, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Частично", 2, "Карта" },
                    { 3, 28000m, "Категория A", new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Оплачено", 3, "Наличные" },
                    { 4, 22500m, "50% предоплата", new DateTime(2025, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Частично", 4, "Рассрочка" },
                    { 5, 35000m, "Полная оплата", new DateTime(2025, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Оплачено", 5, "Карта" },
                    { 6, 20000m, "Частично", new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Оплачено", 6, "Наличные" },
                    { 7, 45000m, "Категория C", new DateTime(2025, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Оплачено", 7, "Карта" },
                    { 8, 10000m, "Аванс", new DateTime(2025, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Не оплачено", 8, "Наличные" },
                    { 9, 28000m, "Категория A (завершил)", new DateTime(2024, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Оплачено", 9, "Карта" },
                    { 10, 35000m, "Первая часть", new DateTime(2025, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Частично", 10, "Рассрочка" }
                });

            migrationBuilder.InsertData(
                table: "Schedules",
                columns: new[] { "Id", "CarId", "Classroom", "Date", "GroupName", "InstructorId", "TimeEnd", "TimeStart", "Topic", "Type" },
                values: new object[,]
                {
                    { 2, 1, null, new DateTime(2025, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "B-25-1", 1, new TimeSpan(0, 16, 0, 0, 0), new TimeSpan(0, 14, 0, 0, 0), "Первое вождение", "Практика" },
                    { 4, 3, null, new DateTime(2025, 4, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "C-25-1", 3, new TimeSpan(0, 17, 0, 0, 0), new TimeSpan(0, 15, 0, 0, 0), "Управление грузовиком", "Практика" },
                    { 6, 4, null, new DateTime(2025, 4, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "B-25-2", 7, new TimeSpan(0, 14, 0, 0, 0), new TimeSpan(0, 12, 0, 0, 0), "Парковка", "Практика" },
                    { 8, 6, null, new DateTime(2025, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "B-25-1", 1, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 16, 0, 0, 0), "Вождение в городе", "Практика" }
                });

            migrationBuilder.InsertData(
                table: "Attendances",
                columns: new[] { "Id", "Comment", "IsPresent", "ScheduleId", "StudentId" },
                values: new object[,]
                {
                    { 3, null, true, 2, 1 },
                    { 5, null, true, 4, 4 },
                    { 7, "Опоздал", false, 6, 6 },
                    { 8, null, true, 4, 7 },
                    { 10, null, true, 6, 10 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Attendances_ScheduleId",
                table: "Attendances",
                column: "ScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_Attendances_StudentId",
                table: "Attendances",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_Cars_InstructorId",
                table: "Cars",
                column: "InstructorId");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_CategoryId",
                table: "Courses",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Grades_StudentId",
                table: "Grades",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_StudentId",
                table: "Payments",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_Schedules_CarId",
                table: "Schedules",
                column: "CarId");

            migrationBuilder.CreateIndex(
                name: "IX_Schedules_InstructorId",
                table: "Schedules",
                column: "InstructorId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_CategoryId",
                table: "Students",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Attendances");

            migrationBuilder.DropTable(
                name: "Courses");

            migrationBuilder.DropTable(
                name: "Grades");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "Schedules");

            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "Cars");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Instructors");
        }
    }
}
