using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace UTB.SportTeam.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MoreSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Match",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "GoalsAgainst", "GoalsFor" },
                values: new object[] { 2, 2 });

            migrationBuilder.InsertData(
                table: "Match",
                columns: new[] { "Id", "Competition", "GoalsAgainst", "GoalsFor", "IsHomeMatch", "Location", "MatchDate", "Opponent", "TeamId" },
                values: new object[,]
                {
                    { 3, "Krajský přebor", 0, 1, true, "Stadion Letná, Zlín", new DateTime(2026, 11, 1, 14, 0, 0, 0, DateTimeKind.Unspecified), "1. FC Slovácko B", 1 },
                    { 4, "Krajský přebor", 2, 0, false, "FK Kroměříž", new DateTime(2026, 11, 8, 14, 0, 0, 0, DateTimeKind.Unspecified), "FK Kroměříž", 1 },
                    { 5, "Krajský přebor", null, null, true, "Stadion Letná, Zlín", new DateTime(2027, 3, 14, 15, 0, 0, 0, DateTimeKind.Unspecified), "SK Uherský Brod", 1 }
                });

            migrationBuilder.InsertData(
                table: "Player",
                columns: new[] { "Id", "DateOfBirth", "FirstName", "IsActive", "JerseyNumber", "LastName", "PhotoPath", "Position", "TeamId" },
                values: new object[,]
                {
                    { 6, new DateTime(1997, 6, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Petr", true, 12, "Černý", null, 1, 1 },
                    { 7, new DateTime(2000, 2, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "David", true, 5, "Pokorný", null, 2, 1 },
                    { 8, new DateTime(2003, 9, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jakub", true, 7, "Marek", null, 3, 1 },
                    { 9, new DateTime(2001, 4, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Filip", true, 11, "Novotný", null, 4, 1 }
                });

            migrationBuilder.InsertData(
                table: "PlayerMatchStat",
                columns: new[] { "Id", "Assists", "Goals", "MatchId", "MinutesPlayed", "PlayerId", "Rating", "RedCards", "YellowCards" },
                values: new object[,]
                {
                    { 6, 0, 0, 2, 90, 1, 6.5m, 0, 0 },
                    { 7, 1, 1, 2, 90, 4, 7.5m, 0, 1 }
                });

            migrationBuilder.InsertData(
                table: "Team",
                columns: new[] { "Id", "Category", "CoachName", "FoundedYear", "Name", "Sport" },
                values: new object[,]
                {
                    { 2, "Muži B", "Karel Horák", 2005, "FC Zlín Lions B", "Fotbal" },
                    { 3, "Dorost U19", "Jiří Malý", 2010, "FC Zlín Lions U19", "Fotbal" }
                });

            migrationBuilder.InsertData(
                table: "Training",
                columns: new[] { "Id", "DurationMinutes", "Focus", "Location", "Note", "StartTime", "TeamId" },
                values: new object[,]
                {
                    { 3, 90, "Rozehrávka zezadu", "Hřiště Vršava", null, new DateTime(2026, 11, 10, 17, 30, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 4, 90, "Kondice v hale", "Sportovní hala Euronics", null, new DateTime(2026, 12, 15, 17, 30, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 5, 75, "Futsal a technika", "Sportovní hala Euronics", null, new DateTime(2026, 12, 17, 17, 30, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 6, 90, "Start zimní přípravy", "Umělá tráva Vršava", null, new DateTime(2027, 1, 12, 17, 30, 0, 0, DateTimeKind.Unspecified), 1 }
                });

            migrationBuilder.InsertData(
                table: "TrainingAttendance",
                columns: new[] { "Id", "Note", "PerformanceRating", "PlayerId", "Status", "TrainingId" },
                values: new object[,]
                {
                    { 6, null, 7, 1, 1, 2 },
                    { 7, null, 7, 2, 1, 2 },
                    { 8, null, 6, 3, 1, 2 },
                    { 9, null, 9, 4, 1, 2 },
                    { 10, null, null, 5, 4, 2 }
                });

            migrationBuilder.InsertData(
                table: "Match",
                columns: new[] { "Id", "Competition", "GoalsAgainst", "GoalsFor", "IsHomeMatch", "Location", "MatchDate", "Opponent", "TeamId" },
                values: new object[,]
                {
                    { 6, "Krajský přebor", 2, 4, true, "Stadion Letná, Zlín", new DateTime(2026, 10, 31, 10, 30, 0, 0, DateTimeKind.Unspecified), "TJ Vizovice", 2 },
                    { 7, "Krajský přebor", null, null, false, "FC Morkovice", new DateTime(2027, 3, 21, 10, 30, 0, 0, DateTimeKind.Unspecified), "FC Morkovice", 2 },
                    { 8, "Krajská liga dorostu", 3, 2, false, "FC Vsetín U19", new DateTime(2026, 11, 7, 10, 0, 0, 0, DateTimeKind.Unspecified), "FC Vsetín U19", 3 },
                    { 9, "Krajská liga dorostu", null, null, true, "Stadion Letná, Zlín", new DateTime(2027, 3, 20, 10, 0, 0, 0, DateTimeKind.Unspecified), "1. FC Slovácko U19", 3 }
                });

            migrationBuilder.InsertData(
                table: "Player",
                columns: new[] { "Id", "DateOfBirth", "FirstName", "IsActive", "JerseyNumber", "LastName", "PhotoPath", "Position", "TeamId" },
                values: new object[,]
                {
                    { 10, new DateTime(1995, 8, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Roman", true, 1, "Král", null, 1, 2 },
                    { 11, new DateTime(1999, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Michal", true, 3, "Beneš", null, 2, 2 },
                    { 12, new DateTime(1996, 3, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Radek", true, 2, "Doležal", null, 2, 2 },
                    { 13, new DateTime(2002, 7, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vojtěch", true, 6, "Fiala", null, 3, 2 },
                    { 14, new DateTime(2004, 10, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Adam", true, 9, "Sedláček", null, 4, 2 },
                    { 15, new DateTime(2008, 2, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Šimon", true, 1, "Zeman", null, 1, 3 },
                    { 16, new DateTime(2007, 5, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Matyáš", true, 4, "Kolář", null, 2, 3 },
                    { 17, new DateTime(2008, 9, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Daniel", true, 8, "Navrátil", null, 3, 3 },
                    { 18, new DateTime(2007, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patrik", true, 14, "Urban", null, 3, 3 },
                    { 19, new DateTime(2008, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tadeáš", true, 10, "Čermák", null, 4, 3 }
                });

            migrationBuilder.InsertData(
                table: "PlayerMatchStat",
                columns: new[] { "Id", "Assists", "Goals", "MatchId", "MinutesPlayed", "PlayerId", "Rating", "RedCards", "YellowCards" },
                values: new object[,]
                {
                    { 8, 0, 1, 2, 70, 9, 7.0m, 0, 0 },
                    { 9, 1, 0, 2, 90, 8, 6.5m, 0, 0 },
                    { 10, 0, 0, 3, 90, 6, 8.0m, 0, 0 },
                    { 11, 0, 1, 3, 90, 5, 7.5m, 0, 0 },
                    { 12, 1, 0, 3, 85, 4, 7.0m, 0, 0 },
                    { 13, 0, 0, 3, 90, 7, 6.5m, 0, 1 },
                    { 14, 0, 0, 4, 90, 1, 5.5m, 0, 0 },
                    { 15, 0, 0, 4, 90, 4, 6.0m, 0, 0 },
                    { 16, 0, 0, 4, 60, 9, 5.0m, 0, 1 }
                });

            migrationBuilder.InsertData(
                table: "Training",
                columns: new[] { "Id", "DurationMinutes", "Focus", "Location", "Note", "StartTime", "TeamId" },
                values: new object[,]
                {
                    { 7, 90, "Kondice", "Umělá tráva Vršava", null, new DateTime(2026, 12, 16, 18, 0, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 8, 75, "Střelba", "Hřiště Vršava", null, new DateTime(2026, 12, 14, 16, 0, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 9, 75, "Hra v malém prostoru", "Sportovní hala Euronics", null, new DateTime(2026, 12, 18, 16, 0, 0, 0, DateTimeKind.Unspecified), 3 }
                });

            migrationBuilder.InsertData(
                table: "TrainingAttendance",
                columns: new[] { "Id", "Note", "PerformanceRating", "PlayerId", "Status", "TrainingId" },
                values: new object[,]
                {
                    { 11, null, 8, 1, 1, 3 },
                    { 12, null, null, 2, 2, 3 },
                    { 13, null, 7, 3, 1, 3 },
                    { 14, null, 8, 4, 1, 3 },
                    { 15, null, 6, 5, 1, 3 },
                    { 16, null, 7, 6, 1, 3 },
                    { 17, null, null, 7, 3, 3 },
                    { 18, null, 8, 8, 1, 3 },
                    { 19, null, 7, 9, 1, 3 }
                });

            migrationBuilder.InsertData(
                table: "PlayerMatchStat",
                columns: new[] { "Id", "Assists", "Goals", "MatchId", "MinutesPlayed", "PlayerId", "Rating", "RedCards", "YellowCards" },
                values: new object[,]
                {
                    { 17, 0, 3, 6, 90, 14, 9.5m, 0, 0 },
                    { 18, 2, 1, 6, 90, 13, 8.0m, 0, 0 },
                    { 19, 0, 0, 6, 90, 10, 6.5m, 0, 0 },
                    { 20, 0, 2, 8, 90, 19, 8.0m, 0, 0 },
                    { 21, 1, 0, 8, 90, 17, 6.5m, 0, 1 },
                    { 22, 0, 0, 8, 90, 15, 5.5m, 0, 0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Match",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Match",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Match",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Player",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Player",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Player",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Player",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "PlayerMatchStat",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "PlayerMatchStat",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "PlayerMatchStat",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "PlayerMatchStat",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "PlayerMatchStat",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "PlayerMatchStat",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "PlayerMatchStat",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "PlayerMatchStat",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "PlayerMatchStat",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "PlayerMatchStat",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "PlayerMatchStat",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "PlayerMatchStat",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "PlayerMatchStat",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "PlayerMatchStat",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "PlayerMatchStat",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "PlayerMatchStat",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "PlayerMatchStat",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Training",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Training",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Training",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Training",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Training",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Training",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "TrainingAttendance",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "TrainingAttendance",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "TrainingAttendance",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "TrainingAttendance",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "TrainingAttendance",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "TrainingAttendance",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "TrainingAttendance",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "TrainingAttendance",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "TrainingAttendance",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "TrainingAttendance",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "TrainingAttendance",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "TrainingAttendance",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "TrainingAttendance",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "TrainingAttendance",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Match",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Match",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Match",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Match",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Player",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Player",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Player",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Player",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Player",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Player",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Player",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Player",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Player",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Player",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Training",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Team",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Team",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.UpdateData(
                table: "Match",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "GoalsAgainst", "GoalsFor" },
                values: new object[] { null, null });
        }
    }
}
