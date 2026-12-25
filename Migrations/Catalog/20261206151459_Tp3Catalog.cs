using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CinemaMvc.Migrations.Catalog;

public partial class Tp3Catalog : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Customers");
        migrationBuilder.DropForeignKey(name: "FK_Movies_Genres_GenreId", table: "Movies");
        migrationBuilder.DropIndex(name: "IX_Movies_GenreId", table: "Movies");

        migrationBuilder.Sql("ALTER TABLE Genres ADD COLUMN NewId char(36) NULL");
        migrationBuilder.Sql("ALTER TABLE Movies ADD COLUMN NewGenreId char(36) NULL");
        migrationBuilder.Sql(@"UPDATE Genres SET NewId = CASE Id
            WHEN 1 THEN '84ca0bcd-082c-49cb-aa77-ea2f1f5f8285'
            WHEN 2 THEN '79e6f638-d7e7-4f63-8365-f172cb925381'
            WHEN 3 THEN '3f2b8c4e-5a1d-4e7b-9c60-1d2e3f4a5b6c'
            ELSE CONCAT('00000000-0000-0000-0000-', LPAD(HEX(Id), 12, '0')) END");
        migrationBuilder.Sql("UPDATE Movies m JOIN Genres g ON g.Id = m.GenreId SET m.NewGenreId = g.NewId");
        migrationBuilder.Sql("UPDATE Movies SET NewGenreId = '84ca0bcd-082c-49cb-aa77-ea2f1f5f8285' WHERE NewGenreId IS NULL");

        migrationBuilder.Sql("ALTER TABLE Movies DROP COLUMN GenreId, CHANGE COLUMN NewGenreId GenreId char(36) NOT NULL");

        migrationBuilder.Sql("ALTER TABLE Genres DROP PRIMARY KEY, DROP COLUMN Id, CHANGE COLUMN NewId Id char(36) NOT NULL, ADD PRIMARY KEY (Id)");

        migrationBuilder.Sql(@"UPDATE Genres SET Name = CASE Id
            WHEN '84ca0bcd-082c-49cb-aa77-ea2f1f5f8285' THEN 'Action'
            WHEN '79e6f638-d7e7-4f63-8365-f172cb925381' THEN 'Drame'
            WHEN '3f2b8c4e-5a1d-4e7b-9c60-1d2e3f4a5b6c' THEN 'Science-fiction'
            ELSE Name END");
        migrationBuilder.AlterColumn<string>(name: "Name", table: "Movies", type: "varchar(100)", maxLength: 100, nullable: false, oldClrType: typeof(string), oldType: "longtext");
        migrationBuilder.AlterColumn<string>(name: "Name", table: "Genres", type: "varchar(100)", maxLength: 100, nullable: false, oldClrType: typeof(string), oldType: "longtext");

        migrationBuilder.Sql(@"INSERT IGNORE INTO Movies (Id, Name, GenreId, IsAvailable) VALUES
            (1, 'Inception', '3f2b8c4e-5a1d-4e7b-9c60-1d2e3f4a5b6c', 1),
            (2, 'Gladiator', '84ca0bcd-082c-49cb-aa77-ea2f1f5f8285', 1),
            (3, 'Interstellar', '3f2b8c4e-5a1d-4e7b-9c60-1d2e3f4a5b6c', 1)");
        migrationBuilder.CreateIndex(name: "IX_Movies_GenreId", table: "Movies", column: "GenreId");
        migrationBuilder.AddForeignKey(name: "FK_Movies_Genres_GenreId", table: "Movies", column: "GenreId", principalTable: "Genres", principalColumn: "Id", onDelete: ReferentialAction.Cascade);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(name: "FK_Movies_Genres_GenreId", table: "Movies");
        migrationBuilder.DropIndex(name: "IX_Movies_GenreId", table: "Movies");
        migrationBuilder.Sql("DELETE FROM Movies WHERE Id IN (1, 2, 3)");

        migrationBuilder.AddColumn<int>(name: "OldGenreId", table: "Movies", type: "int", nullable: true);
        migrationBuilder.Sql(@"UPDATE Movies m JOIN Genres g ON g.Id = m.GenreId SET m.OldGenreId = CASE g.Id
            WHEN '84ca0bcd-082c-49cb-aa77-ea2f1f5f8285' THEN 1
            WHEN '79e6f638-d7e7-4f63-8365-f172cb925381' THEN 2
            WHEN '3f2b8c4e-5a1d-4e7b-9c60-1d2e3f4a5b6c' THEN 3
            ELSE CAST(CONV(RIGHT(g.Id, 12), 16, 10) AS UNSIGNED) END");
        migrationBuilder.Sql("UPDATE Movies SET OldGenreId = 1 WHERE OldGenreId IS NULL");
        migrationBuilder.DropColumn(name: "GenreId", table: "Movies");
        migrationBuilder.RenameColumn(name: "OldGenreId", table: "Movies", newName: "GenreId");
        migrationBuilder.AlterColumn<int>(name: "GenreId", table: "Movies", type: "int", nullable: false, oldClrType: typeof(int), oldType: "int", oldNullable: true);

        migrationBuilder.AddColumn<int>(name: "OldId", table: "Genres", type: "int", nullable: true);
        migrationBuilder.Sql(@"UPDATE Genres SET OldId = CASE Id
            WHEN '84ca0bcd-082c-49cb-aa77-ea2f1f5f8285' THEN 1
            WHEN '79e6f638-d7e7-4f63-8365-f172cb925381' THEN 2
            WHEN '3f2b8c4e-5a1d-4e7b-9c60-1d2e3f4a5b6c' THEN 3
            ELSE CAST(CONV(RIGHT(Id, 12), 16, 10) AS UNSIGNED) END");
        migrationBuilder.Sql("UPDATE Genres SET Name = 'Comédie' WHERE Id = '3f2b8c4e-5a1d-4e7b-9c60-1d2e3f4a5b6c'");
        migrationBuilder.Sql("ALTER TABLE Genres DROP PRIMARY KEY, DROP COLUMN Id, CHANGE COLUMN OldId Id int NOT NULL AUTO_INCREMENT, ADD PRIMARY KEY (Id)");
        migrationBuilder.AlterColumn<string>(name: "Name", table: "Movies", type: "longtext", nullable: false, oldClrType: typeof(string), oldType: "varchar(100)", oldMaxLength: 100);
        migrationBuilder.AlterColumn<string>(name: "Name", table: "Genres", type: "longtext", nullable: false, oldClrType: typeof(string), oldType: "varchar(100)", oldMaxLength: 100);
        migrationBuilder.CreateTable(name: "Customers", columns: table => new
        {
            Id = table.Column<int>(type: "int", nullable: false).Annotation("MySQL:ValueGenerationStrategy", MySql.EntityFrameworkCore.Metadata.MySQLValueGenerationStrategy.IdentityColumn),
            Name = table.Column<string>(type: "longtext", nullable: false)
        }, constraints: table => table.PrimaryKey("PK_Customers", x => x.Id)).Annotation("MySQL:Charset", "utf8mb4");
        migrationBuilder.CreateIndex(name: "IX_Movies_GenreId", table: "Movies", column: "GenreId");
        migrationBuilder.AddForeignKey(name: "FK_Movies_Genres_GenreId", table: "Movies", column: "GenreId", principalTable: "Genres", principalColumn: "Id", onDelete: ReferentialAction.Cascade);
    }
}



