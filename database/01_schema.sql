-- ============================================================================
-- Cloud FinOps Cost Optimiser - Database Schema (T-SQL / SQL Server)
-- Normalised to Third Normal Form (3NF) - Unified 9-Table Relational Schema
-- ============================================================================

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'CloudFinOpsDb')
BEGIN
    CREATE DATABASE CloudFinOpsDb;
END
GO

USE CloudFinOpsDb;
GO

IF OBJECT_ID('dbo.vw_TeamMonthlyCost', 'V') IS NOT NULL DROP VIEW dbo.vw_TeamMonthlyCost;
IF OBJECT_ID('dbo.vw_ResourceCostSummary', 'V') IS NOT NULL DROP VIEW dbo.vw_ResourceCostSummary;
GO

IF OBJECT_ID('dbo.Alerts', 'U') IS NOT NULL DROP TABLE dbo.Alerts;
IF OBJECT_ID('dbo.Budgets', 'U') IS NOT NULL DROP TABLE dbo.Budgets;
IF OBJECT_ID('dbo.Recommendations', 'U') IS NOT NULL DROP TABLE dbo.Recommendations;
IF OBJECT_ID('dbo.DailyCostRecords', 'U') IS NOT NULL DROP TABLE dbo.DailyCostRecords;
IF OBJECT_ID('dbo.ResourceTags', 'U') IS NOT NULL DROP TABLE dbo.ResourceTags;
IF OBJECT_ID('dbo.Tags', 'U') IS NOT NULL DROP TABLE dbo.Tags;
IF OBJECT_ID('dbo.Resources', 'U') IS NOT NULL DROP TABLE dbo.Resources;
IF OBJECT_ID('dbo.Teams', 'U') IS NOT NULL DROP TABLE dbo.Teams;
IF OBJECT_ID('dbo.CloudAccounts', 'U') IS NOT NULL DROP TABLE dbo.CloudAccounts;
GO

-- 1. CloudAccounts
CREATE TABLE dbo.CloudAccounts (
    account_id      INT IDENTITY(1,1)   NOT NULL,
    account_code    VARCHAR(50)         NOT NULL,
    account_name    NVARCHAR(100)       NOT NULL,
    provider        VARCHAR(30)         NOT NULL,
    status          VARCHAR(20)         NOT NULL CONSTRAINT DF_CloudAccounts_Status DEFAULT 'Active',
    CONSTRAINT PK_CloudAccounts PRIMARY KEY (account_id),
    CONSTRAINT UQ_CloudAccounts_Code UNIQUE (account_code),
    CONSTRAINT CK_CloudAccounts_Status CHECK (status IN ('Active', 'Inactive', 'Suspended'))
);
GO

-- 2. Teams
CREATE TABLE dbo.Teams (
    team_id         INT IDENTITY(1,1)   NOT NULL,
    team_name       NVARCHAR(100)       NOT NULL,
    owner_name      NVARCHAR(100)       NOT NULL,
    owner_email     NVARCHAR(150)       NOT NULL,
    CONSTRAINT PK_Teams PRIMARY KEY (team_id),
    CONSTRAINT UQ_Teams_Name UNIQUE (team_name)
);
GO

-- 3. Resources (1:N from CloudAccounts)
CREATE TABLE dbo.Resources (
    resource_id     INT IDENTITY(1,1)   NOT NULL,
    account_id      INT                 NOT NULL,
    resource_code   VARCHAR(80)         NOT NULL,
    resource_name   NVARCHAR(100)       NOT NULL,
    resource_type   VARCHAR(50)         NOT NULL,
    region          VARCHAR(50)         NOT NULL,
    status          VARCHAR(20)         NOT NULL CONSTRAINT DF_Resources_Status DEFAULT 'Running',
    CONSTRAINT PK_Resources PRIMARY KEY (resource_id),
    CONSTRAINT UQ_Resources_Code UNIQUE (resource_code),
    CONSTRAINT FK_Resources_CloudAccounts FOREIGN KEY (account_id)
        REFERENCES dbo.CloudAccounts(account_id),
    CONSTRAINT CK_Resources_Status CHECK (status IN ('Running', 'Stopped', 'Optimised', 'Terminated'))
);
GO

-- 4. Tags (Linked to Teams via nullable team_id when tag_key = 'team')
CREATE TABLE dbo.Tags (
    tag_id          INT IDENTITY(1,1)   NOT NULL,
    team_id         INT                 NULL,
    tag_key         VARCHAR(50)         NOT NULL,
    tag_value       NVARCHAR(100)       NOT NULL,
    CONSTRAINT PK_Tags PRIMARY KEY (tag_id),
    CONSTRAINT UQ_Tags_KeyValue UNIQUE (tag_key, tag_value),
    CONSTRAINT FK_Tags_Teams FOREIGN KEY (team_id)
        REFERENCES dbo.Teams(team_id)
);
GO

-- 5. ResourceTags (Junction table for M:N between Resources and Tags)
CREATE TABLE dbo.ResourceTags (
    resource_id     INT                 NOT NULL,
    tag_id          INT                 NOT NULL,
    assigned_at     DATETIME2           NOT NULL CONSTRAINT DF_ResourceTags_AssignedAt DEFAULT SYSDATETIME(),
    CONSTRAINT PK_ResourceTags PRIMARY KEY (resource_id, tag_id),
    CONSTRAINT FK_ResourceTags_Resources FOREIGN KEY (resource_id)
        REFERENCES dbo.Resources(resource_id) ON DELETE CASCADE,
    CONSTRAINT FK_ResourceTags_Tags FOREIGN KEY (tag_id)
        REFERENCES dbo.Tags(tag_id) ON DELETE CASCADE
);
GO

-- 6. DailyCostRecords (1:N from Resources; BR1 enforced by UQ_DailyCost_Resource_Date)
CREATE TABLE dbo.DailyCostRecords (
    cost_id         INT IDENTITY(1,1)   NOT NULL,
    resource_id     INT                 NOT NULL,
    usage_date      DATE                NOT NULL,
    cost_amount     DECIMAL(18,2)       NOT NULL,
    avg_utilisation DECIMAL(5,2)        NOT NULL,
    CONSTRAINT PK_DailyCostRecords PRIMARY KEY (cost_id),
    CONSTRAINT FK_DailyCostRecords_Resources FOREIGN KEY (resource_id)
        REFERENCES dbo.Resources(resource_id) ON DELETE CASCADE,
    CONSTRAINT UQ_DailyCost_Resource_Date UNIQUE (resource_id, usage_date),
    CONSTRAINT CK_DailyCost_Amount CHECK (cost_amount >= 0),
    CONSTRAINT CK_DailyCost_Utilisation CHECK (avg_utilisation >= 0 AND avg_utilisation <= 100)
);
GO

-- 7. Budgets (1:N from Teams)
CREATE TABLE dbo.Budgets (
    budget_id           INT IDENTITY(1,1)   NOT NULL,
    team_id             INT                 NOT NULL,
    budget_month        CHAR(7)             NOT NULL,
    monthly_limit       DECIMAL(18,2)       NOT NULL,
    threshold_percent   DECIMAL(5,2)        NOT NULL CONSTRAINT DF_Budgets_Threshold DEFAULT 80.00,
    CONSTRAINT PK_Budgets PRIMARY KEY (budget_id),
    CONSTRAINT FK_Budgets_Teams FOREIGN KEY (team_id)
        REFERENCES dbo.Teams(team_id) ON DELETE CASCADE,
    CONSTRAINT UQ_Budgets_Team_Month UNIQUE (team_id, budget_month),
    CONSTRAINT CK_Budgets_Limit CHECK (monthly_limit > 0),
    CONSTRAINT CK_Budgets_Threshold CHECK (threshold_percent > 0 AND threshold_percent <= 100)
);
GO

-- 8. Alerts (1:N from Budgets; BR3 enforced by UQ_Alerts_Budget_Month_Threshold)
CREATE TABLE dbo.Alerts (
    alert_id            INT IDENTITY(1,1)   NOT NULL,
    budget_id           INT                 NOT NULL,
    alert_month         CHAR(7)             NOT NULL,
    threshold_percent   DECIMAL(5,2)        NOT NULL,
    actual_spend        DECIMAL(18,2)       NOT NULL,
    consumed_percent    DECIMAL(5,2)        NOT NULL,
    message             NVARCHAR(255)       NOT NULL,
    raised_at           DATETIME2           NOT NULL CONSTRAINT DF_Alerts_RaisedAt DEFAULT SYSDATETIME(),
    CONSTRAINT PK_Alerts PRIMARY KEY (alert_id),
    CONSTRAINT FK_Alerts_Budgets FOREIGN KEY (budget_id)
        REFERENCES dbo.Budgets(budget_id) ON DELETE CASCADE,
    CONSTRAINT UQ_Alerts_Budget_Month_Threshold UNIQUE (budget_id, alert_month, threshold_percent)
);
GO

-- 9. Recommendations (1:N from Resources)
CREATE TABLE dbo.Recommendations (
    recommendation_id           INT IDENTITY(1,1)   NOT NULL,
    resource_id                 INT                 NOT NULL,
    recommendation_type         NVARCHAR(100)       NOT NULL,
    description                 NVARCHAR(255)       NOT NULL,
    estimated_monthly_savings   DECIMAL(18,2)       NOT NULL,
    status                      VARCHAR(20)         NOT NULL CONSTRAINT DF_Recommendations_Status DEFAULT 'Open',
    created_at                  DATETIME2           NOT NULL CONSTRAINT DF_Recommendations_CreatedAt DEFAULT SYSDATETIME(),
    updated_at                  DATETIME2           NULL,
    CONSTRAINT PK_Recommendations PRIMARY KEY (recommendation_id),
    CONSTRAINT FK_Recommendations_Resources FOREIGN KEY (resource_id)
        REFERENCES dbo.Resources(resource_id) ON DELETE CASCADE,
    CONSTRAINT CK_Recommendations_Savings CHECK (estimated_monthly_savings >= 0),
    CONSTRAINT CK_Recommendations_Status CHECK (status IN ('Open', 'Accepted', 'Applied', 'Rejected'))
);
GO

-- ============================================================================
-- Views supporting Reports R1 and R2 (BR2: Untagged resources -> 'Unallocated')
-- ============================================================================
CREATE VIEW dbo.vw_TeamMonthlyCost AS
SELECT
    COALESCE(tm.team_name, N'Unallocated') AS team_name,
    FORMAT(dcr.usage_date, 'yyyy-MM') AS usage_month,
    COUNT(DISTINCT dcr.resource_id) AS resource_count,
    SUM(dcr.cost_amount) AS total_cost
FROM dbo.DailyCostRecords dcr
INNER JOIN dbo.Resources r ON dcr.resource_id = r.resource_id
OUTER APPLY (
    SELECT TOP 1 tm.team_id, tm.team_name
    FROM dbo.ResourceTags rt
    INNER JOIN dbo.Tags tg
        ON tg.tag_id = rt.tag_id
       AND LOWER(tg.tag_key) = 'team'
    INNER JOIN dbo.Teams tm
        ON tm.team_id = tg.team_id
    WHERE rt.resource_id = r.resource_id
    ORDER BY rt.tag_id DESC
) teamAlloc
GROUP BY COALESCE(teamAlloc.team_name, N'Unallocated'), FORMAT(dcr.usage_date, 'yyyy-MM');
GO

CREATE VIEW dbo.vw_ResourceCostSummary AS
SELECT
    r.resource_id,
    r.resource_code,
    r.resource_name,
    r.resource_type,
    ca.account_name,
    COALESCE(teamAlloc.team_name, N'Unallocated') AS team_name,
    COALESCE(SUM(dcr.cost_amount), 0.00) AS total_cost,
    COALESCE(AVG(dcr.avg_utilisation), 0.00) AS overall_avg_utilisation
FROM dbo.Resources r
INNER JOIN dbo.CloudAccounts ca ON r.account_id = ca.account_id
LEFT JOIN dbo.DailyCostRecords dcr ON r.resource_id = dcr.resource_id
OUTER APPLY (
    SELECT TOP 1 tm.team_id, tm.team_name
    FROM dbo.ResourceTags rt
    INNER JOIN dbo.Tags tg
        ON tg.tag_id = rt.tag_id
       AND LOWER(tg.tag_key) = 'team'
    INNER JOIN dbo.Teams tm
        ON tm.team_id = tg.team_id
    WHERE rt.resource_id = r.resource_id
    ORDER BY rt.tag_id DESC
) teamAlloc
GROUP BY
    r.resource_id,
    r.resource_code,
    r.resource_name,
    r.resource_type,
    ca.account_name,
    COALESCE(teamAlloc.team_name, N'Unallocated');
GO