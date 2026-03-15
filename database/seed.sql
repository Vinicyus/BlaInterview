-- =============================================
-- BlaInterview Seed Data
-- Demo credentials:
--   Email: demo@example.com  Password: demo1234
--   Email: alice@example.com Password: alice123
-- =============================================

USE BlaInterview;
GO

-- Clear existing data (safe for dev)
DELETE FROM [dbo].[Tasks];
DELETE FROM [dbo].[Users];
GO

DECLARE @DemoUserId   UNIQUEIDENTIFIER = '11111111-0000-0000-0000-000000000001';
DECLARE @AliceUserId  UNIQUEIDENTIFIER = '22222222-0000-0000-0000-000000000002';

-- Seed users
-- Passwords are BCrypt hashed.  demo@example.com=demo1234, alice@example.com=alice123
INSERT INTO [dbo].[Users] (Id, Username, Email, PasswordHash, CreatedAt) VALUES
(
    @DemoUserId,
    'demo',
    'demo@example.com',
    '$2a$11$K7bMgKuHVmtqT1FXJNV0a.3bXJIFWh2EWFomRq1ZTbdQMFYrUHNsO',  -- demo1234
    GETUTCDATE()
),
(
    @AliceUserId,
    'alice',
    'alice@example.com',
    '$2a$11$VN0yN7gGpv5/RqjLb3Cc8.bkv1eI3qPkPJ1k8sRK1E6YNnqOA3W..',  -- alice123
    GETUTCDATE()
);

-- Seed tasks for demo user
INSERT INTO [dbo].[Tasks] (Id, Title, Description, Status, DueDate, UserId, CreatedAt, UpdatedAt) VALUES
(
    NEWID(),
    'Set up CI/CD pipeline',
    'Configure GitHub Actions for automated builds and deployments.',
    1,  -- InProgress
    DATEADD(day, 5, GETUTCDATE()),
    @DemoUserId,
    GETUTCDATE(),
    GETUTCDATE()
),
(
    NEWID(),
    'Write API documentation',
    'Document all REST endpoints with request/response examples.',
    0,  -- Pending
    DATEADD(day, 10, GETUTCDATE()),
    @DemoUserId,
    GETUTCDATE(),
    GETUTCDATE()
),
(
    NEWID(),
    'Code review for auth module',
    'Review JWT implementation and password hashing strategy.',
    2,  -- Completed
    DATEADD(day, -2, GETUTCDATE()),
    @DemoUserId,
    GETUTCDATE(),
    GETUTCDATE()
),
(
    NEWID(),
    'Design database schema',
    'Create ER diagram and finalize table structures.',
    2,  -- Completed
    DATEADD(day, -5, GETUTCDATE()),
    @DemoUserId,
    GETUTCDATE(),
    GETUTCDATE()
),
(
    NEWID(),
    'Frontend responsive design',
    'Ensure the React app looks good on mobile and tablet.',
    1,  -- InProgress
    DATEADD(day, 3, GETUTCDATE()),
    @DemoUserId,
    GETUTCDATE(),
    GETUTCDATE()
);

-- Seed tasks for alice
INSERT INTO [dbo].[Tasks] (Id, Title, Description, Status, DueDate, UserId, CreatedAt, UpdatedAt) VALUES
(
    NEWID(),
    'Quarterly report',
    'Prepare Q1 financial summary.',
    0,  -- Pending
    DATEADD(day, 14, GETUTCDATE()),
    @AliceUserId,
    GETUTCDATE(),
    GETUTCDATE()
),
(
    NEWID(),
    'Team retrospective',
    'Schedule and run the sprint retrospective meeting.',
    1,  -- InProgress
    DATEADD(day, 2, GETUTCDATE()),
    @AliceUserId,
    GETUTCDATE(),
    GETUTCDATE()
);
GO

PRINT 'Seed data inserted successfully.';
GO
