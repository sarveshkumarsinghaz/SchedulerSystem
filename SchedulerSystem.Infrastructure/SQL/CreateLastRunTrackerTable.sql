CREATE TABLE LastRunTracker (
    Id INT PRIMARY KEY IDENTITY(1,1),
    ScheduleId INT NOT NULL,
    LastRunTime DATETIME NOT NULL,
    Status NVARCHAR(50) NOT NULL,
    FOREIGN KEY (ScheduleId) REFERENCES Schedules(Id)
);