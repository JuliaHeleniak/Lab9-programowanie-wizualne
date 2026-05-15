using Avalonia.Threading;
using ReactiveUI;
using System;
using System.Data.SQLite;
using System.Reactive;
using System.Windows.Input;

namespace Lab9.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private string connectionString = @"Data Source=wnioski.db;Version=3;";

        private string _city;
        public string City { get => _city; set => this.RaiseAndSetIfChanged(ref _city, value); }

        private DateTimeOffset? _requestDate = DateTimeOffset.Now;
        public DateTimeOffset? RequestDate { get => _requestDate; set => this.RaiseAndSetIfChanged(ref _requestDate, value); }

        private string _albumNumber;
        public string AlbumNumber { get => _albumNumber; set => this.RaiseAndSetIfChanged(ref _albumNumber, value); }

        private string _studentName;
        public string StudentName { get => _studentName; set => this.RaiseAndSetIfChanged(ref _studentName, value); }

        private string _semester;
        public string Semester { get => _semester; set => this.RaiseAndSetIfChanged(ref _semester, value); }

        private string _studyYear;
        public string StudyYear { get => _studyYear; set => this.RaiseAndSetIfChanged(ref _studyYear, value); }

        private string _fieldOfStudy;
        public string FieldOfStudy { get => _fieldOfStudy; set => this.RaiseAndSetIfChanged(ref _fieldOfStudy, value); }

        private string _degree;
        public string Degree { get => _degree; set => this.RaiseAndSetIfChanged(ref _degree, value); }

        private string _subjectName;
        public string SubjectName { get => _subjectName; set => this.RaiseAndSetIfChanged(ref _subjectName, value); }

        private string _ectsPoints;
        public string EctsPoints { get => _ectsPoints; set => this.RaiseAndSetIfChanged(ref _ectsPoints, value); }

        private string _professorName;
        public string ProfessorName { get => _professorName; set => this.RaiseAndSetIfChanged(ref _professorName, value); }

        private string _justification;
        public string Justification { get => _justification; set => this.RaiseAndSetIfChanged(ref _justification, value); }

        private bool _isApproved;
        public bool IsApproved { get => _isApproved; set => this.RaiseAndSetIfChanged(ref _isApproved, value); }

        private string _committeeMembers;
        public string CommitteeMembers { get => _committeeMembers; set => this.RaiseAndSetIfChanged(ref _committeeMembers, value); }

        private DateTimeOffset? _decisionDate = DateTimeOffset.Now;
        public DateTimeOffset? DecisionDate { get => _decisionDate; set => this.RaiseAndSetIfChanged(ref _decisionDate, value); }

        private string _statusMessage;
        public string StatusMessage { get => _statusMessage; set => this.RaiseAndSetIfChanged(ref _statusMessage, value); }

        public ReactiveCommand<Unit, Unit> SaveCommand { get; }
        public ReactiveCommand<Unit, Unit> ReadCommand { get; }

        public MainWindowViewModel()
        {
            InitializeDatabase();
            SaveCommand = ReactiveCommand.Create(SaveData, outputScheduler: RxApp.MainThreadScheduler);
            ReadCommand = ReactiveCommand.Create(ReadData, outputScheduler: RxApp.MainThreadScheduler);
        }

        private void InitializeDatabase()
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string createTableQuery = @"CREATE TABLE IF NOT EXISTS Wnioski (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    City TEXT, RequestDate TEXT, Album TEXT, Name TEXT, 
                    Semester TEXT, Year TEXT, Field TEXT, Degree TEXT,
                    Subject TEXT, Ects TEXT, Professor TEXT, Justification TEXT,
                    Approved INTEGER, Committee TEXT, DecisionDate TEXT)";
                var command = new SQLiteCommand(createTableQuery, connection);
                command.ExecuteNonQuery();
            }
        }

        private void SaveData()
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    string query = @"INSERT INTO Wnioski (City, RequestDate, Album, Name, Semester, Year, Field, Degree, Subject, Ects, Professor, Justification, Approved, Committee, DecisionDate) 
                                    VALUES (@City, @RD, @Album, @Name, @Sem, @Year, @Field, @Deg, @Sub, @Ects, @Prof, @Just, @App, @Comm, @DD)";

                    var cmd = new SQLiteCommand(query, connection);
                    cmd.Parameters.AddWithValue("@City", City);
                    cmd.Parameters.AddWithValue("@RD", RequestDate?.ToString());
                    cmd.Parameters.AddWithValue("@Album", AlbumNumber);
                    cmd.Parameters.AddWithValue("@Name", StudentName);
                    cmd.Parameters.AddWithValue("@Sem", Semester);
                    cmd.Parameters.AddWithValue("@Year", StudyYear);
                    cmd.Parameters.AddWithValue("@Field", FieldOfStudy);
                    cmd.Parameters.AddWithValue("@Deg", Degree);
                    cmd.Parameters.AddWithValue("@Sub", SubjectName);
                    cmd.Parameters.AddWithValue("@Ects", EctsPoints);
                    cmd.Parameters.AddWithValue("@Prof", ProfessorName);
                    cmd.Parameters.AddWithValue("@Just", Justification);
                    cmd.Parameters.AddWithValue("@App", IsApproved ? 1 : 0);
                    cmd.Parameters.AddWithValue("@Comm", CommitteeMembers);
                    cmd.Parameters.AddWithValue("@DD", DecisionDate?.ToString());

                    connection.Open();
                    cmd.ExecuteNonQuery();

                    Dispatcher.UIThread.Post(() => {
                        StatusMessage = "Dane zostały pomyślnie zapisane!";
                    });
                }
            }
            catch (Exception ex)
            {
                Dispatcher.UIThread.Post(() => {
                    StatusMessage = "Błąd zapisu: " + ex.Message;
                });
            }
        }

        private void ReadData()
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    string query = "SELECT * FROM Wnioski ORDER BY Id DESC LIMIT 1";
                    var cmd = new SQLiteCommand(query, connection);
                    connection.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var city = reader.IsDBNull(1) ? "" : reader.GetString(1);
                            var album = reader.IsDBNull(3) ? "" : reader.GetString(3);
                            var name = reader.IsDBNull(4) ? "" : reader.GetString(4);

                            Dispatcher.UIThread.Post(() => {
                                City = city;
                                AlbumNumber = album;
                                StudentName = name;
                                StatusMessage = "Wczytano ostatni rekord.";
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Dispatcher.UIThread.Post(() => {
                    StatusMessage = "Błąd odczytu: " + ex.Message;
                });
            }
        }
    }
}