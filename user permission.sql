---- ------------------------------------save after permission 
ALTER TABLE Member_Sign_Up
ADD Is_SuperAdmin BIT NOT NULL DEFAULT 0;

UPDATE Member_Sign_Up
SET Is_SuperAdmin = 1,
    User_type = 'Admin',
    U_Status = 'Active'
WHERE NIC_Number = '882403211v';

SELECT NIC_Number, Name_with_Initials, User_type, Is_SuperAdmin
FROM Member_Sign_Up
WHERE Is_SuperAdmin = 1;


-----------------------------------------------------------
-- Master list of every permission
CREATE TABLE Permissions (
    PermissionID   INT IDENTITY(1,1) PRIMARY KEY,
    PermissionKey  VARCHAR(100) NOT NULL UNIQUE,
    PermissionName NVARCHAR(200) NOT NULL,
    Category       VARCHAR(50)  NULL,
    SortOrder      INT NOT NULL DEFAULT 0
);

-- Which NIC has which permission
CREATE TABLE UserPermissions (
    UserPermissionID INT IDENTITY(1,1) PRIMARY KEY,
    NIC_Number       VARCHAR(20)  NOT NULL,
    PermissionKey    VARCHAR(100) NOT NULL,
    IsGranted        BIT NOT NULL DEFAULT 1,
    GrantedBy        VARCHAR(20) NULL,
    GrantedOn        DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_UP_Perm FOREIGN KEY (PermissionKey) REFERENCES Permissions(PermissionKey),
    CONSTRAINT UQ_UP_NIC_Key UNIQUE (NIC_Number, PermissionKey)
);
CREATE INDEX IX_UserPermissions_NIC ON UserPermissions(NIC_Number);

-- 3. Role Templates (optional but very useful for bulk assignment)
CREATE TABLE Roles (
    RoleID   INT IDENTITY(1,1) PRIMARY KEY,
    RoleName VARCHAR(50) NOT NULL UNIQUE   -- Admin, Editor, Viewer, etc.
);

CREATE TABLE RolePermissions (
    RoleID        INT NOT NULL,
    PermissionKey VARCHAR(100) NOT NULL,
    PRIMARY KEY (RoleID, PermissionKey)
);

CREATE TABLE UserRoles (
    LoginID VARCHAR(50) NOT NULL,
    RoleID  INT NOT NULL,
    PRIMARY KEY (LoginID, RoleID)
);


DROP TABLE UserRoles;      -- not needed for this simpler model
DROP TABLE RolePermissions;
DROP TABLE Roles;


INSERT INTO Permissions (PermissionKey, PermissionName, Category, SortOrder) VALUES
-- ============ TOP-LEVEL MENUS ============
('PAGE_PERSONNEL',        'Menu: Personnel & Administration', 'Menu',   10),
('PAGE_OPERATIONS',       'Menu: Operation Department',      'Menu',   20),
('PAGE_TRAINING',         'Menu: Training Department',       'Menu',   30),
('PAGE_ELECTRICAL',       'Menu: Electrical Department',     'Menu',   40),
('PAGE_PROVOST',          'Menu: Provost Department',        'Menu',   50),
('PAGE_UNIFORM',          'Menu: Uniform Management',        'Menu',   60),
('PAGE_ENGINEERING',      'Menu: Engineering Department',    'Menu',   70),
('PAGE_LOGISTICS',        'Menu: Logistics Department',      'Menu',   80),
('PAGE_IT',               'Menu: IT Department',             'Menu',   90),
('PAGE_AUDIT',            'Menu: Internal Audit',            'Menu',  100),
('PAGE_LEGAL',            'Menu: Legal Service',             'Menu',  110),
('PAGE_CE',               'Menu: Civil Engineering',         'Menu',  120),

-- ============ PERSONNEL ============
('LINK_PERSONAL_REGISTER',      'Personnel ? Personal Details',        'Link', 210),
('LINK_PERSONAL_REGISTER_EDIT', 'Personnel ? Register/Update',         'Link', 220),
('LINK_SERVICE_RECORD',         'Personnel ? Service Record',          'Link', 230),
('LINK_PERSONNEL_SEARCH',       'Personnel ? Advance Search',          'Link', 240),
('LINK_AUTHORIZED_RECORDS',     'Personnel ? SLCG Registration Authorize', 'Link', 250),
('LINK_DIRECTOR_APPROVAL',      'Personnel ? Director Approval ID Card','Link', 260),

-- ============ OPERATIONS ============
('LINK_DEPLOY_ADD',          'Operations ? Add Deployment',           'Link', 310),
('LINK_DRONE_OP',            'Operations ? Drone Operation',          'Link', 320),
('LINK_FISHING_VESSELS',     'Operations ? Fishing Vessels in Custody','Link',330),
('LINK_LEISURE_BOATS',       'Operations ? Leisure Boats / Yacht',    'Link', 340),
('LINK_LONG_DISTANCE',       'Operations ? Long Distance Vehicle',    'Link', 350),
('LINK_SUSPICIOUS_BOAT',     'Operations ? Suspicious Arrested Boat', 'Link', 360),
('LINK_VESSELS_DISTRESS',    'Operations ? Vessels on Distress (SAR)','Link', 370),
('LINK_WEATHER',             'Operations ? Weather Forecast',         'Link', 380),
('LINK_WHALE_KALPITIYA',     'Operations ? Whale Watching Kalpitiya', 'Link', 390),
('LINK_WHALE_MIRISSA',       'Operations ? Whale Watching Mirissa',   'Link', 400),
('LINK_WHALE_MONITOR',       'Operations ? Whale Watching Monitoring','Link', 410),

-- ============ TRAINING ============
('LINK_COURSE_ENROLL',    'Training ? Course Enrollment',        'Link', 510),
('LINK_COURSE_REPORT',    'Training ? Course Enrollment Report', 'Link', 520),
('LINK_CONF_ENROLL',      'Training ? Conference Enrollment',    'Link', 530),
('LINK_CONF_REPORT',      'Training ? Conference Report',        'Link', 540),
('LINK_ONGOING_TRAINING', 'Training ? Ongoing Training',         'Link', 550),
('LINK_WORKSHOP_MGMT',    'Training ? Workshop Management',      'Link', 560),
('LINK_COURSE_MGMT',      'Training ? Course Management',        'Link', 570),

-- ============ ELECTRICAL ============
('LINK_ELEC_ACCOUNTS',    'Electrical ? Accounts',               'Link', 610),
('LINK_ELEC_MASTER_BILL', 'Electrical ? View Master Bill',       'Link', 620),
('LINK_ELEC_SEND_BILL',   'Electrical ? Send Master Bill',       'Link', 630),

-- ============ PROVOST ============
('LINK_GATE_INOUT',    'Provost ? Gate In/Out Personnel',  'Link', 710),
('LINK_CGP_REPORT',    'Provost ? CGP In/Out Report',      'Link', 720),
('LINK_LAST_RECORD',   'Provost ? Last IN/OUT Personnel',  'Link', 730),
('LINK_COURT_DETAILS', 'Provost ? Court Details',          'Link', 740),

-- ============ UNIFORM ============
('LINK_UNIFORM_CREATE_REQ',    'Uniform ? Create Request',           'Link', 810),
('LINK_UNIFORM_MY_REQ',        'Uniform ? My Requests',              'Link', 820),
('LINK_UNIFORM_HISTORY',       'Uniform ? Uniform History',          'Link', 830),
('LINK_UNIFORM_REPORTS',       'Uniform ? Reports',                  'Link', 840),
('LINK_UNIFORM_STOCK_MAP',     'Uniform ? Stock Mapping',            'Link', 850),
('LINK_UNIFORM_AUTH',          'Uniform ? Stock Authorization',      'Link', 860),
('LINK_UNIFORM_ISSUE',         'Uniform ? Uniform Issue',            'Link', 870),
('LINK_UNIFORM_AUTH_OFFICER',  'Uniform ? Authorize Officer Mgmt',   'Link', 880),
('LINK_UNIFORM_STOCK_ENTRY',   'Uniform ? Stock Entry',              'Link', 890),
('LINK_UNIFORM_STOCK_VIEW',    'Uniform ? Stock View',               'Link', 900),
('LINK_UNIFORM_SIZES',         'Uniform ? Uniform Sizes',            'Link', 910),

-- ============ BUTTONS ============
('BTN_USER_MANAGE',            'Button: Manage User Permissions',    'Button', 1000),
('BTN_ADD',                    'Button: Add',                        'Button', 1010),
('BTN_EDIT',                   'Button: Edit',                       'Button', 1020),
('BTN_DELETE',                 'Button: Delete',                     'Button', 1030),
('BTN_EXPORT',                 'Button: Export to Excel',            'Button', 1040),
('BTN_PRINT',                  'Button: Print',                      'Button', 1050),
('BTN_DEPLOY_ADD',             'Button: Add Deployment (Add_Diployment page)', 'Button', 1100);