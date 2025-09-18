BEGIN TRANSACTION;

-- Declare variable to hold the new UserId (GUID)
DECLARE @NewUserId UNIQUEIDENTIFIER;
SET @NewUserId = NEWID();

-- Insert into Users table and capture the new GUID
INSERT INTO Users (
    Id, ClientId, CreatedAt, FirstName, LastName, Status, UserType, Location,
    PinCode, PinLockedCount, ExpireAt, BiometricKey, UserName, NormalizedUserName,
    Email, NormalizedEmail, EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp,
    PhoneNumber, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnd, LockoutEnabled,
    AccessFailedCount, DeviceId, OperatingSystem, PasswordLockedCount, PinAccessFailedCount,
    TwoFactorLoginExpireAt, TwoFactorScopeExpireAt, LastLoginDate
)
VALUES (
    @NewUserId,
	7, 
	'2025-02-12 13:07:02.6719741',
	'Admin', 
	'Admin', 
	1,
	0,
	NULL,
    'zNeZxpXZ7+2aa+szmNj7U7N3vER3jI1WB/e8zGnONqSoTBO4eiC7jDyyKS1Asix1',
    0, 
	'2025-03-14 16:05:52.2059292',
	NULL,
    'IdentityAdmin_mfayed@valu.com.eg', 
	'IdentityAdmin_MFAYED@VALU.COM.EG',
    'IdentityAdmin_mfayed@valu.com.eg', 'IdentityAdmin_MFAYED@VALU.COM.EG',
    0,
	'An4PMWgHUVjYJnjjOuNXyNegDZ0G2dWc8DMMeVoyxJtYMORviLTVECQUHLA0adSM',

    'OEJSFSIGK6CF4GF4WIBZNDF5R6FUXJ5J',
	'283cb8a6-a18a-4cb3-9f7c-78385ed588e7',
    'IdentityAdmin_01157390627',
	0,
	1,
	NULL,
	1,
	0,
	'string',
	'string',
	0,
	0,
	NULL,
	NULL,
    '2025-02-16 12:37:12.1318180'
);

-- Insert into Roles table
INSERT INTO Roles (Id, CreatedBy, CreatedAt, Name, NormalizedName, ConcurrencyStamp)
VALUES (
    '0601F18C-FD45-439F-9225-E3F50A6252E3',
    @NewUserId,  -- Correctly references the new user's ID
    '2025-02-11 15:26:28.1909829',
    'IdentityAdmin_Admin',
    'IdentityAdmin_ADMIN',
    NULL
),
 (
    '0601F18C-FD45-439F-9225-E3F50A6252E4',
    @NewUserId,  -- Correctly references the new user's ID
    '2025-02-11 15:26:28.1909829',
    'DashBoardAdmin',
    'DASHBOARDADMIN',
    NULL
),


-- Insert into UserRoles table
INSERT INTO UserRoles (UserId, RoleId)
VALUES (
    @NewUserId,
    '0601F18C-FD45-439F-9225-E3F50A6252E3'
),


-- Commit the transaction if all inserts are successful
COMMIT;


select * from users where email   like'%mfayed@valu.com.eg%'

select ema from users where ClientId is null

