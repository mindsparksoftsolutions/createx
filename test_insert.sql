INSERT INTO Registrations (
    TeamName, LeaderName, Mobile, College, 
    State, District, Track, Theme, 
    FilePath, Attendance, Accommodation, AccomCount, 
    CreatedAt
) VALUES (
    'TestTeam', 'Test Leader', '1234567890', 'Test College', 
    'Test State', 'Test District', 'Idea', 'Sustainability', 
    '/uploads/test.pdf', 'Yes', 'No', NULL, 
    GETDATE()
);
