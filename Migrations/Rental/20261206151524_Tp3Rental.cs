using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace CinemaMvc.Migrations.Rental;

public partial class Tp3Rental : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(name: "Name", table: "Customers", type: "varchar(100)", maxLength: 100, nullable: false, oldClrType: typeof(string), oldType: "longtext");
        migrationBuilder.AddColumn<string>(name: "Email", table: "Customers", type: "varchar(256)", maxLength: 256, nullable: false, defaultValue: "");
        migrationBuilder.AddColumn<int>(name: "MembershipTypeId", table: "Customers", type: "int", nullable: true);

        migrationBuilder.CreateTable(name: "MembershipTypes", columns: table => new
        {
            Id = table.Column<int>(type: "int", nullable: false).Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
            Name = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
            DiscountPercent = table.Column<int>(type: "int", nullable: false)
        }, constraints: table => table.PrimaryKey("PK_MembershipTypes", x => x.Id)).Annotation("MySQL:Charset", "utf8mb4");

        migrationBuilder.InsertData(table: "MembershipTypes", columns: new[] { "Id", "DiscountPercent", "Name" }, values: new object[,]
        {
            { 1, 0, "Standard" }, { 2, 10, "Premium" }, { 3, 20, "Gold" }
        });
        migrationBuilder.Sql("UPDATE Customers c LEFT JOIN MembershipTypes mt ON mt.Id = c.MembershipTypeId SET c.MembershipTypeId = 1 WHERE mt.Id IS NULL");
        migrationBuilder.Sql(@"INSERT IGNORE INTO Customers (Id, Name, Email, MembershipTypeId) VALUES
            (1, 'Amal Ben Salah', 'amal@example.com', 2),
            (2, 'Youssef Trabelsi', 'youssef@example.com', 1)");
        migrationBuilder.Sql(@"INSERT IGNORE INTO Customers (Id, Name, Email, MembershipTypeId) SELECT DISTINCT r.CustomerId, CONCAT('Client ', r.CustomerId), CONCAT('client', r.CustomerId, '@migration.invalid'), 1 FROM Rentals r LEFT JOIN Customers c ON c.Id = r.CustomerId WHERE c.Id IS NULL");
        migrationBuilder.AlterColumn<int>(name: "MembershipTypeId", table: "Customers", type: "int", nullable: false, oldClrType: typeof(int), oldType: "int", oldNullable: true);

        migrationBuilder.CreateIndex(name: "IX_Rentals_CustomerId", table: "Rentals", column: "CustomerId");
        migrationBuilder.CreateIndex(name: "IX_Customers_MembershipTypeId", table: "Customers", column: "MembershipTypeId");
        migrationBuilder.AddForeignKey(name: "FK_Customers_MembershipTypes_MembershipTypeId", table: "Customers", column: "MembershipTypeId", principalTable: "MembershipTypes", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
        migrationBuilder.AddForeignKey(name: "FK_Rentals_Customers_CustomerId", table: "Rentals", column: "CustomerId", principalTable: "Customers", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(name: "FK_Customers_MembershipTypes_MembershipTypeId", table: "Customers");
        migrationBuilder.DropForeignKey(name: "FK_Rentals_Customers_CustomerId", table: "Rentals");
        migrationBuilder.DropIndex(name: "IX_Rentals_CustomerId", table: "Rentals");
        migrationBuilder.DropIndex(name: "IX_Customers_MembershipTypeId", table: "Customers");
        migrationBuilder.DropColumn(name: "MembershipTypeId", table: "Customers");
        migrationBuilder.DropColumn(name: "Email", table: "Customers");
        migrationBuilder.DropTable(name: "MembershipTypes");
        migrationBuilder.AlterColumn<string>(name: "Name", table: "Customers", type: "longtext", nullable: false, oldClrType: typeof(string), oldType: "varchar(100)", oldMaxLength: 100);
    }
}
