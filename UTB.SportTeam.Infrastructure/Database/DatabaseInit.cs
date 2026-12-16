using UTB.SportTeam.Domain.Entities;

namespace UTB.SportTeam.Infrastructure.Database
{
    /// <summary>
    /// Počáteční (seed) data – vkládají se do DB přes migraci (HasData).
    /// U HasData je nutné zadat Id i cizí klíče ručně a nepoužívat DateTime.Now.
    /// </summary>
    internal class DatabaseInit
    {
        public List<Team> CreateTeams()
        {
            return new List<Team>
            {
                new Team
                {
                    Id = 1,
                    Name = "FC Zlín Lions",
                    Sport = "Fotbal",
                    Category = "Muži A",
                    CoachName = "Petr Novák",
                    FoundedYear = 1998
                }
            };
        }

        public List<Player> CreatePlayers()
        {
            return new List<Player>
            {
                new Player
                {
                    Id = 1,
                    FirstName = "Jan",
                    LastName = "Dvořák",
                    DateOfBirth = new DateTime(2001, 3, 14, 0, 0, 0),
                    JerseyNumber = 1,
                    Position = PlayerPosition.Goalkeeper,
                    IsActive = true,
                    TeamId = 1
                },
                new Player
                {
                    Id = 2,
                    FirstName = "Tomáš",
                    LastName = "Svoboda",
                    DateOfBirth = new DateTime(1999, 7, 2, 0, 0, 0),
                    JerseyNumber = 4,
                    Position = PlayerPosition.Defender,
                    IsActive = true,
                    TeamId = 1
                },
                new Player
                {
                    Id = 3,
                    FirstName = "Lukáš",
                    LastName = "Procházka",
                    DateOfBirth = new DateTime(2000, 11, 21, 0, 0, 0),
                    JerseyNumber = 8,
                    Position = PlayerPosition.Midfielder,
                    IsActive = true,
                    TeamId = 1
                },
                new Player
                {
                    Id = 4,
                    FirstName = "Martin",
                    LastName = "Kučera",
                    DateOfBirth = new DateTime(2002, 5, 9, 0, 0, 0),
                    JerseyNumber = 10,
                    Position = PlayerPosition.Midfielder,
                    IsActive = true,
                    TeamId = 1
                },
                new Player
                {
                    Id = 5,
                    FirstName = "Ondřej",
                    LastName = "Veselý",
                    DateOfBirth = new DateTime(1998, 1, 30, 0, 0, 0),
                    JerseyNumber = 9,
                    Position = PlayerPosition.Forward,
                    IsActive = true,
                    TeamId = 1
                }
            };
        }

        public List<Training> CreateTrainings()
        {
            return new List<Training>
            {
                new Training
                {
                    Id = 1,
                    TeamId = 1,
                    StartTime = new DateTime(2026, 10, 13, 17, 30, 0),
                    DurationMinutes = 90,
                    Location = "Hřiště Vršava",
                    Focus = "Kondice a presink",
                    Note = null
                },
                new Training
                {
                    Id = 2,
                    TeamId = 1,
                    StartTime = new DateTime(2026, 10, 15, 17, 30, 0),
                    DurationMinutes = 75,
                    Location = "Hřiště Vršava",
                    Focus = "Standardní situace",
                    Note = "Příprava na zápas s Otrokovicemi"
                }
            };
        }

        public List<TrainingAttendance> CreateTrainingAttendances()
        {
            return new List<TrainingAttendance>
            {
                new TrainingAttendance
                {
                    Id = 1,
                    TrainingId = 1,
                    PlayerId = 1,
                    Status = AttendanceStatus.Present,
                    PerformanceRating = 7,
                    Note = null
                },
                new TrainingAttendance
                {
                    Id = 2,
                    TrainingId = 1,
                    PlayerId = 2,
                    Status = AttendanceStatus.Present,
                    PerformanceRating = 6,
                    Note = null
                },
                new TrainingAttendance
                {
                    Id = 3,
                    TrainingId = 1,
                    PlayerId = 3,
                    Status = AttendanceStatus.Excused,
                    PerformanceRating = null,
                    Note = "Zkouška ve škole"
                },
                new TrainingAttendance
                {
                    Id = 4,
                    TrainingId = 1,
                    PlayerId = 4,
                    Status = AttendanceStatus.Present,
                    PerformanceRating = 8,
                    Note = null
                },
                new TrainingAttendance
                {
                    Id = 5,
                    TrainingId = 1,
                    PlayerId = 5,
                    Status = AttendanceStatus.Injured,
                    PerformanceRating = null,
                    Note = "Natažený sval"
                }
            };
        }

        public List<Match> CreateMatches()
        {
            return new List<Match>
            {
                new Match
                {
                    Id = 1,
                    TeamId = 1,
                    Opponent = "SK Otrokovice",
                    MatchDate = new DateTime(2026, 10, 18, 15, 0, 0),
                    Location = "Stadion Letná, Zlín",
                    IsHomeMatch = true,
                    Competition = "Krajský přebor",
                    GoalsFor = 3,
                    GoalsAgainst = 1
                },
                new Match
                {
                    Id = 2,
                    TeamId = 1,
                    Opponent = "FC Vsetín",
                    MatchDate = new DateTime(2026, 10, 25, 15, 0, 0),
                    Location = "Vsetín",
                    IsHomeMatch = false,
                    Competition = "Krajský přebor",
                    GoalsFor = 2,
                    GoalsAgainst = 2
                }
            };
        }

        public List<PlayerMatchStat> CreatePlayerMatchStats()
        {
            return new List<PlayerMatchStat>
            {
                new PlayerMatchStat
                {
                    Id = 1,
                    MatchId = 1,
                    PlayerId = 1,
                    MinutesPlayed = 90,
                    Goals = 0,
                    Assists = 0,
                    YellowCards = 0,
                    RedCards = 0,
                    Rating = 7.0m
                },
                new PlayerMatchStat
                {
                    Id = 2,
                    MatchId = 1,
                    PlayerId = 2,
                    MinutesPlayed = 90,
                    Goals = 0,
                    Assists = 1,
                    YellowCards = 1,
                    RedCards = 0,
                    Rating = 6.5m
                },
                new PlayerMatchStat
                {
                    Id = 3,
                    MatchId = 1,
                    PlayerId = 3,
                    MinutesPlayed = 65,
                    Goals = 0,
                    Assists = 0,
                    YellowCards = 0,
                    RedCards = 0,
                    Rating = 6.0m
                },
                new PlayerMatchStat
                {
                    Id = 4,
                    MatchId = 1,
                    PlayerId = 4,
                    MinutesPlayed = 90,
                    Goals = 1,
                    Assists = 2,
                    YellowCards = 0,
                    RedCards = 0,
                    Rating = 8.0m
                },
                new PlayerMatchStat
                {
                    Id = 5,
                    MatchId = 1,
                    PlayerId = 5,
                    MinutesPlayed = 80,
                    Goals = 2,
                    Assists = 0,
                    YellowCards = 0,
                    RedCards = 0,
                    Rating = 8.5m
                }
            };
        }

        // ===== Dalsi ukazkova data (aby aplikace nepusobila prazdne) =====
        // Pomocne metody zkracuji zapis - HasData stale potrebuje vsechna Id a cizi klice rucne.

        public List<Team> CreateMoreTeams()
        {
            return new List<Team>
            {
                new Team { Id = 2, Name = "FC Zlín Lions B", Sport = "Fotbal", Category = "Muži B", CoachName = "Karel Horák", FoundedYear = 2005 },
                new Team { Id = 3, Name = "FC Zlín Lions U19", Sport = "Fotbal", Category = "Dorost U19", CoachName = "Jiří Malý", FoundedYear = 2010 }
            };
        }

        public List<Player> CreateMorePlayers()
        {
            return new List<Player>
            {
                // tym 1 - Muzi A
                NewPlayer(6, "Petr", "Černý", 1997, 6, 12, 12, PlayerPosition.Goalkeeper, 1),
                NewPlayer(7, "David", "Pokorný", 2000, 2, 3, 5, PlayerPosition.Defender, 1),
                NewPlayer(8, "Jakub", "Marek", 2003, 9, 17, 7, PlayerPosition.Midfielder, 1),
                NewPlayer(9, "Filip", "Novotný", 2001, 4, 25, 11, PlayerPosition.Forward, 1),
                // tym 2 - Muzi B
                NewPlayer(10, "Roman", "Král", 1995, 8, 8, 1, PlayerPosition.Goalkeeper, 2),
                NewPlayer(11, "Michal", "Beneš", 1999, 12, 1, 3, PlayerPosition.Defender, 2),
                NewPlayer(12, "Radek", "Doležal", 1996, 3, 19, 2, PlayerPosition.Defender, 2),
                NewPlayer(13, "Vojtěch", "Fiala", 2002, 7, 7, 6, PlayerPosition.Midfielder, 2),
                NewPlayer(14, "Adam", "Sedláček", 2004, 10, 30, 9, PlayerPosition.Forward, 2),
                // tym 3 - dorost U19
                NewPlayer(15, "Šimon", "Zeman", 2008, 2, 11, 1, PlayerPosition.Goalkeeper, 3),
                NewPlayer(16, "Matyáš", "Kolář", 2007, 5, 23, 4, PlayerPosition.Defender, 3),
                NewPlayer(17, "Daniel", "Navrátil", 2008, 9, 4, 8, PlayerPosition.Midfielder, 3),
                NewPlayer(18, "Patrik", "Urban", 2007, 11, 15, 14, PlayerPosition.Midfielder, 3),
                NewPlayer(19, "Tadeáš", "Čermák", 2008, 1, 6, 10, PlayerPosition.Forward, 3)
            };
        }

        public List<Training> CreateMoreTrainings()
        {
            return new List<Training>
            {
                NewTraining(3, 1, new DateTime(2026, 11, 10, 17, 30, 0), 90, "Hřiště Vršava", "Rozehrávka zezadu"),
                NewTraining(4, 1, new DateTime(2026, 12, 15, 17, 30, 0), 90, "Sportovní hala Euronics", "Kondice v hale"),
                NewTraining(5, 1, new DateTime(2026, 12, 17, 17, 30, 0), 75, "Sportovní hala Euronics", "Futsal a technika"),
                NewTraining(6, 1, new DateTime(2027, 1, 12, 17, 30, 0), 90, "Umělá tráva Vršava", "Start zimní přípravy"),
                NewTraining(7, 2, new DateTime(2026, 12, 16, 18, 0, 0), 90, "Umělá tráva Vršava", "Kondice"),
                NewTraining(8, 3, new DateTime(2026, 12, 14, 16, 0, 0), 75, "Hřiště Vršava", "Střelba"),
                NewTraining(9, 3, new DateTime(2026, 12, 18, 16, 0, 0), 75, "Sportovní hala Euronics", "Hra v malém prostoru")
            };
        }

        public List<TrainingAttendance> CreateMoreTrainingAttendances()
        {
            return new List<TrainingAttendance>
            {
                // trenink 2 (15. 10.)
                NewAttendance(6, 2, 1, AttendanceStatus.Present, 7),
                NewAttendance(7, 2, 2, AttendanceStatus.Present, 7),
                NewAttendance(8, 2, 3, AttendanceStatus.Present, 6),
                NewAttendance(9, 2, 4, AttendanceStatus.Present, 9),
                NewAttendance(10, 2, 5, AttendanceStatus.Injured, null),
                // trenink 3 (10. 11.)
                NewAttendance(11, 3, 1, AttendanceStatus.Present, 8),
                NewAttendance(12, 3, 2, AttendanceStatus.Absent, null),
                NewAttendance(13, 3, 3, AttendanceStatus.Present, 7),
                NewAttendance(14, 3, 4, AttendanceStatus.Present, 8),
                NewAttendance(15, 3, 5, AttendanceStatus.Present, 6),
                NewAttendance(16, 3, 6, AttendanceStatus.Present, 7),
                NewAttendance(17, 3, 7, AttendanceStatus.Excused, null),
                NewAttendance(18, 3, 8, AttendanceStatus.Present, 8),
                NewAttendance(19, 3, 9, AttendanceStatus.Present, 7)
            };
        }

        public List<Match> CreateMoreMatches()
        {
            return new List<Match>
            {
                NewMatch(3, 1, "1. FC Slovácko B", new DateTime(2026, 11, 1, 14, 0, 0), true, 1, 0),
                NewMatch(4, 1, "FK Kroměříž", new DateTime(2026, 11, 8, 14, 0, 0), false, 0, 2),
                NewMatch(5, 1, "SK Uherský Brod", new DateTime(2027, 3, 14, 15, 0, 0), true, null, null),
                NewMatch(6, 2, "TJ Vizovice", new DateTime(2026, 10, 31, 10, 30, 0), true, 4, 2),
                NewMatch(7, 2, "FC Morkovice", new DateTime(2027, 3, 21, 10, 30, 0), false, null, null),
                NewMatch(8, 3, "FC Vsetín U19", new DateTime(2026, 11, 7, 10, 0, 0), false, 2, 3),
                NewMatch(9, 3, "1. FC Slovácko U19", new DateTime(2027, 3, 20, 10, 0, 0), true, null, null)
            };
        }

        public List<PlayerMatchStat> CreateMorePlayerMatchStats()
        {
            return new List<PlayerMatchStat>
            {
                // zapas 2 - FC Vsetin 2:2
                NewStat(6, 2, 1, 90, 0, 0, 0, 6.5m),
                NewStat(7, 2, 4, 90, 1, 1, 1, 7.5m),
                NewStat(8, 2, 9, 70, 1, 0, 0, 7.0m),
                NewStat(9, 2, 8, 90, 0, 1, 0, 6.5m),
                // zapas 3 - Slovacko B 1:0
                NewStat(10, 3, 6, 90, 0, 0, 0, 8.0m),
                NewStat(11, 3, 5, 90, 1, 0, 0, 7.5m),
                NewStat(12, 3, 4, 85, 0, 1, 0, 7.0m),
                NewStat(13, 3, 7, 90, 0, 0, 1, 6.5m),
                // zapas 4 - Kromeriz 0:2
                NewStat(14, 4, 1, 90, 0, 0, 0, 5.5m),
                NewStat(15, 4, 4, 90, 0, 0, 0, 6.0m),
                NewStat(16, 4, 9, 60, 0, 0, 1, 5.0m),
                // zapas 6 - Vizovice 4:2 (tym B)
                NewStat(17, 6, 14, 90, 3, 0, 0, 9.5m),
                NewStat(18, 6, 13, 90, 1, 2, 0, 8.0m),
                NewStat(19, 6, 10, 90, 0, 0, 0, 6.5m),
                // zapas 8 - Vsetin U19 2:3 (dorost)
                NewStat(20, 8, 19, 90, 2, 0, 0, 8.0m),
                NewStat(21, 8, 17, 90, 0, 1, 1, 6.5m),
                NewStat(22, 8, 15, 90, 0, 0, 0, 5.5m)
            };
        }

        private static Player NewPlayer(int id, string firstName, string lastName, int year, int month, int day,
                                        int jerseyNumber, PlayerPosition position, int teamId)
        {
            return new Player
            {
                Id = id, FirstName = firstName, LastName = lastName, DateOfBirth = new DateTime(year, month, day),
                JerseyNumber = jerseyNumber, Position = position, IsActive = true, TeamId = teamId
            };
        }

        private static Training NewTraining(int id, int teamId, DateTime start, int minutes, string location, string focus)
        {
            return new Training { Id = id, TeamId = teamId, StartTime = start, DurationMinutes = minutes, Location = location, Focus = focus };
        }

        private static TrainingAttendance NewAttendance(int id, int trainingId, int playerId, AttendanceStatus status, int? rating)
        {
            return new TrainingAttendance { Id = id, TrainingId = trainingId, PlayerId = playerId, Status = status, PerformanceRating = rating };
        }

        private static Match NewMatch(int id, int teamId, string opponent, DateTime date, bool isHome, int? goalsFor, int? goalsAgainst)
        {
            return new Match
            {
                Id = id, TeamId = teamId, Opponent = opponent, MatchDate = date, IsHomeMatch = isHome,
                Location = isHome ? "Stadion Letná, Zlín" : opponent, Competition = teamId == 3 ? "Krajská liga dorostu" : "Krajský přebor",
                GoalsFor = goalsFor, GoalsAgainst = goalsAgainst
            };
        }

        private static PlayerMatchStat NewStat(int id, int matchId, int playerId, int minutes, int goals, int assists, int yellowCards, decimal rating)
        {
            return new PlayerMatchStat
            {
                Id = id, MatchId = matchId, PlayerId = playerId, MinutesPlayed = minutes,
                Goals = goals, Assists = assists, YellowCards = yellowCards, RedCards = 0, Rating = rating
            };
        }
    }
}
