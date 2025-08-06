CREATE TABLE Schedules (
    Id INT PRIMARY KEY IDENTITY(1,1),
    FormId INT NOT NULL,
    Frequency NVARCHAR(50) NOT NULL,
    PeriodicFrequency NVARCHAR(50) NULL,
    LastRun DATETIME NULL,
    CONSTRAINT FK_Schedules_Forms FOREIGN KEY (FormId) REFERENCES Forms(Id)
);