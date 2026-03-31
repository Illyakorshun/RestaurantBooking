using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RestaurantBooking.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MenuItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Category = table.Column<string>(type: "TEXT", nullable: false),
                    Price = table.Column<decimal>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    ImageUrl = table.Column<string>(type: "TEXT", nullable: false),
                    IsAvailable = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsPopular = table.Column<bool>(type: "INTEGER", nullable: false),
                    Calories = table.Column<int>(type: "INTEGER", nullable: true),
                    PreparationTime = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MenuItems", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CustomerName = table.Column<string>(type: "TEXT", nullable: false),
                    Rating = table.Column<int>(type: "INTEGER", nullable: false),
                    Comment = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    IsApproved = table.Column<bool>(type: "INTEGER", nullable: false),
                    BookingId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tables",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Capacity = table.Column<int>(type: "INTEGER", nullable: false),
                    Location = table.Column<string>(type: "TEXT", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tables", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Username = table.Column<string>(type: "TEXT", nullable: false),
                    Password = table.Column<string>(type: "TEXT", nullable: false),
                    Role = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Reservations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TableId = table.Column<int>(type: "INTEGER", nullable: false),
                    CustomerName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    CustomerPhone = table.Column<string>(type: "TEXT", nullable: false),
                    CustomerEmail = table.Column<string>(type: "TEXT", nullable: false),
                    Date = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Time = table.Column<string>(type: "TEXT", nullable: false),
                    Guests = table.Column<int>(type: "INTEGER", nullable: false),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false),
                    UserId = table.Column<string>(type: "TEXT", nullable: true),
                    UserId1 = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reservations_Tables_TableId",
                        column: x => x.TableId,
                        principalTable: "Tables",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reservations_Users_UserId1",
                        column: x => x.UserId1,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "MenuItems",
                columns: new[] { "Id", "Calories", "Category", "Description", "ImageUrl", "IsAvailable", "IsPopular", "Name", "PreparationTime", "Price" },
                values: new object[,]
                {
                    { 1, 280, "starter", "Свіжі овочі, оливки, фета, оливкова олія", "", true, true, "Грецький салат", 10, 120m },
                    { 2, 320, "starter", "Тонко нарізана яловичина з пармезаном та руколою", "", true, false, "Карпачо з яловичини", 12, 180m },
                    { 3, 210, "starter", "Хрусткий хліб з томатами, часником та базиліком", "", true, true, "Брускети з томатами", 8, 95m },
                    { 4, 250, "starter", "Ніжний грибний суп з вершками та грінками", "", true, false, "Суп-пюре з грибів", 15, 110m },
                    { 5, 450, "main", "Свіжий салат з куркою гриль, сиром пармезан та соусом цезар", "", true, true, "Цезар з куркою", 15, 185m },
                    { 6, 580, "main", "Паста з беконом, яйцем та сиром пармезан", "", true, true, "Карбонара", 20, 210m },
                    { 7, 720, "main", "Яловичий стейк з овочами гриль та соусом", "", true, true, "Стейк з яловичини", 25, 450m },
                    { 8, 520, "main", "Свіжий лосось з лимоном та запеченими овочами", "", true, true, "Лосось на грилі", 22, 380m },
                    { 9, 610, "main", "Італійський ризото з креветками, мідіями та кальмарами", "", true, false, "Ризото з морепродуктами", 25, 340m },
                    { 10, 680, "main", "Тонке тісто, томатний соус, моцарела, базилік", "", true, true, "Домашня піца Маргарита", 18, 165m },
                    { 11, 590, "main", "Свиняча вирізка з грибами та сиром", "", true, false, "Свинина по-французьки", 30, 290m },
                    { 12, 320, "dessert", "Класичний італійський десерт з маскарпоне та кавою", "", true, true, "Тірамісу", 10, 95m },
                    { 13, 380, "dessert", "Ніжний чізкейк з ягідним соусом", "", true, true, "Чізкейк Нью-Йорк", 10, 85m },
                    { 14, 450, "dessert", "Десерт з рідкою шоколадною начинкою та кулькою морозива", "", true, true, "Шоколадний фондан", 12, 110m },
                    { 15, 280, "dessert", "Вершковий десерт з полуничним соусом", "", true, false, "Панна-котта", 8, 75m },
                    { 16, 120, "drink", "Освіжаючий напій з м'ятою, лаймом та содовою", "", true, true, "Мохіто", 5, 85m },
                    { 17, 95, "drink", "Домашній лимонад з лимоном, м'ятою та медом", "", true, true, "Лимонад домашній", 5, 70m },
                    { 18, 5, "drink", "Класична чорна кава", "", true, true, "Кава Американо", 3, 45m },
                    { 19, 80, "drink", "Кава з ніжною молочною пінкою", "", true, true, "Капучино", 4, 55m },
                    { 20, 5, "drink", "Зелений чай з жасмином", "", true, false, "Чай зелений", 3, 40m },
                    { 21, 150, "drink", "Італійське ігристе вино", "", true, true, "Просекко", 2, 180m },
                    { 22, 0, "special", "Стейк, лосось, пляшка вина та десерт на двох", "", true, true, "Романтичний вечеря", 45, 890m },
                    { 23, 650, "special", "Суп, салат, основна страва та напій (12:00-16:00)", "", true, true, "Бізнес-ланч", 20, 150m }
                });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "BookingId", "Comment", "CreatedAt", "CustomerName", "IsApproved", "Rating" },
                values: new object[,]
                {
                    { 1, null, "Чудовий ресторан! Дуже смачна кухня, привітний персонал. Особливо сподобався стейк та тірамісу. Обов'язково прийду ще!", new DateTime(2026, 3, 21, 19, 30, 33, 227, DateTimeKind.Local).AddTicks(3787), "Олена Петренко", true, 5 },
                    { 2, null, "Гарна атмосфера, смачна їжа. Єдине - довго чекали на замовлення. В іншому все супер!", new DateTime(2026, 3, 23, 19, 30, 33, 227, DateTimeKind.Local).AddTicks(4600), "Іван Коваленко", true, 4 },
                    { 3, null, "Найкращий ресторан у місті! VIP зона просто казка. Дякую за чудовий вечір!", new DateTime(2026, 3, 24, 19, 30, 33, 227, DateTimeKind.Local).AddTicks(4604), "Марія Шевченко", true, 5 },
                    { 4, null, "Стейк танув у роті. Дуже затишно, приємна музика. Рекомендую!", new DateTime(2026, 3, 25, 19, 30, 33, 227, DateTimeKind.Local).AddTicks(4607), "Андрій Мельник", true, 5 },
                    { 5, null, "Гарне місце для романтичної вечері. Єдине - ціни трохи високі, але воно того варте.", new DateTime(2026, 3, 25, 19, 30, 33, 227, DateTimeKind.Local).AddTicks(4611), "Тетяна Лисенко", true, 4 },
                    { 6, null, "Дуже сподобалася тераса! Чудовий вид, смачна паста карбонара. Приємний персонал. 10/10!", new DateTime(2026, 3, 26, 19, 30, 33, 227, DateTimeKind.Local).AddTicks(4614), "Наталія", true, 5 }
                });

            migrationBuilder.InsertData(
                table: "Tables",
                columns: new[] { "Id", "Capacity", "Description", "IsActive", "Location", "Name" },
                values: new object[,]
                {
                    { 1, 2, "Романтичне місце з видом на місто", true, "window", "Столик біля вікна 1" },
                    { 2, 2, "Затишний куточок для двох", true, "window", "Столик біля вікна 2" },
                    { 3, 4, "Окрема зона з диваном", true, "vip", "VIP столик" },
                    { 4, 6, "Великий стіл для всієї родини", true, "family", "Сімейний столик" },
                    { 5, 4, "На свіжому повітрі, чудовий краєвид", true, "terrace", "Тераса 1" },
                    { 6, 2, "Біля бару, ідеально для коктейлів", true, "bar", "Барна стійка" },
                    { 7, 6, "Окрема VIP зона з видом на сцену", true, "vip", "VIP ложа" },
                    { 8, 4, "Тераса з видом на фонтан", true, "terrace", "Тераса 2" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Password", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "admin123", "admin", "admin" },
                    { 2, "manager123", "manager", "manager" },
                    { 3, "user123", "user", "user" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_MenuItems_Category",
                table: "MenuItems",
                column: "Category");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_CustomerPhone",
                table: "Reservations",
                column: "CustomerPhone");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_Date",
                table: "Reservations",
                column: "Date");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_Date_Time_TableId",
                table: "Reservations",
                columns: new[] { "Date", "Time", "TableId" });

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_TableId",
                table: "Reservations",
                column: "TableId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_UserId1",
                table: "Reservations",
                column: "UserId1");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_IsApproved",
                table: "Reviews",
                column: "IsApproved");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MenuItems");

            migrationBuilder.DropTable(
                name: "Reservations");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "Tables");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
