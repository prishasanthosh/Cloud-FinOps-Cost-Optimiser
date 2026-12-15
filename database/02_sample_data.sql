-- ============================================================================
-- Cloud FinOps Cost Optimiser - Sample Data Script (T-SQL)
-- >= 5 rows in every master table, 18 rows in DailyCostRecords
-- ============================================================================

USE CloudFinOpsDb;
GO

-- 1. CloudAccounts (5 rows)
INSERT INTO dbo.CloudAccounts (account_code, account_name, provider, status) VALUES
('AWS-PROD-001', N'Production Core AWS',        'AWS',   'Active'),
('AWS-DEV-002',  N'Development Sandbox AWS',    'AWS',   'Active'),
('AZ-DATA-003',  N'Enterprise Data Lake Azure', 'Azure', 'Active'),
('AZ-APP-004',   N'Customer Portal Azure',      'Azure', 'Active'),
('GCP-AI-005',   N'ML & Analytics GCP',         'GCP',   'Active');
GO

-- 2. Teams (5 rows)
INSERT INTO dbo.Teams (team_name, owner_name, owner_email) VALUES
(N'Platform Engineering', N'Arjun Mehta',  N'arjun.mehta@finopsdemo.com'),
(N'Data Science',         N'Priya Nair',   N'priya.nair@finopsdemo.com'),
(N'Payments Core',        N'Vikram Rao',   N'vikram.rao@finopsdemo.com'),
(N'Customer Web',         N'Sneha Kapoor', N'sneha.kapoor@finopsdemo.com'),
(N'Security Ops',         N'Karthik Iyer', N'karthik.iyer@finopsdemo.com');
GO

-- 3. Resources (6 rows — Resource 6 is untagged for BR2 / Demo A1)
INSERT INTO dbo.Resources (account_id, resource_code, resource_name, resource_type, region, status) VALUES
(1, 'i-0a1b2c3d4e01',  N'prod-payment-api-vm',    'Compute VM',       'ap-south-1',   'Running'),
(1, 'rds-prod-pay-02', N'prod-payment-sql-db',    'Managed Database', 'ap-south-1',   'Running'),
(3, 'az-synapse-03',   N'analytics-warehouse-01', 'Data Warehouse',   'centralindia', 'Running'),
(4, 'az-app-web-04',   N'portal-frontend-aks',    'Kubernetes Node',  'centralindia', 'Running'),
(2, 'i-0devidle0005',  N'dev-legacy-batch-vm',    'Compute VM',       'ap-south-1',   'Running'),
(5, 'gcp-gpu-untag06', N'orphan-ml-training-vm',  'GPU Compute',      'asia-south1',  'Running');
GO

-- 4. Tags (6 rows — team tags link to Teams.team_id; non-team tags leave team_id NULL)
INSERT INTO dbo.Tags (team_id, tag_key, tag_value) VALUES
(1,    'team', N'Platform Engineering'),
(2,    'team', N'Data Science'),
(3,    'team', N'Payments Core'),
(4,    'team', N'Customer Web'),
(5,    'team', N'Security Ops'),
(NULL, 'env',  N'Production');
GO

-- 5. ResourceTags (6 rows — Resource 6 has no team tag -> 'Unallocated')
INSERT INTO dbo.ResourceTags (resource_id, tag_id) VALUES
(1, 3), -- prod-payment-api-vm -> Payments Core
(1, 6), -- prod-payment-api-vm -> Production
(2, 3), -- prod-payment-sql-db -> Payments Core
(3, 2), -- analytics-warehouse-01 -> Data Science
(4, 4), -- portal-frontend-aks -> Customer Web
(5, 1); -- dev-legacy-batch-vm -> Platform Engineering
GO

-- 6. DailyCostRecords (18 rows across the 6 resources in the current month)
DECLARE @BaseDate DATE = DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1);

INSERT INTO dbo.DailyCostRecords (resource_id, usage_date, cost_amount, avg_utilisation) VALUES
-- Resource 1 (Payments Core): 3 days
(1, @BaseDate,                  120.00, 74.50),
(1, DATEADD(DAY, 1, @BaseDate), 125.00, 78.20),
(1, DATEADD(DAY, 2, @BaseDate), 130.00, 81.00),

-- Resource 2 (Payments Core): 3 days (Payments Core MTD = 785.00 / 1000.00 = 78.5%)
(2, @BaseDate,                  135.00, 68.00),
(2, DATEADD(DAY, 1, @BaseDate), 140.00, 71.50),
(2, DATEADD(DAY, 2, @BaseDate), 135.00, 69.00),

-- Resource 3 (Data Science): 3 days (MTD = 630.00)
(3, @BaseDate,                  210.00, 84.00),
(3, DATEADD(DAY, 1, @BaseDate), 205.00, 82.50),
(3, DATEADD(DAY, 2, @BaseDate), 215.00, 86.00),

-- Resource 4 (Customer Web): 3 days (MTD = 285.00)
(4, @BaseDate,                   95.00, 61.00),
(4, DATEADD(DAY, 1, @BaseDate),  92.00, 59.50),
(4, DATEADD(DAY, 2, @BaseDate),  98.00, 63.00),

-- Resource 5 (Platform Engineering - low utilisation): 3 days (MTD = 180.00)
(5, @BaseDate,                   60.00, 12.50),
(5, DATEADD(DAY, 1, @BaseDate),  60.00, 11.00),
(5, DATEADD(DAY, 2, @BaseDate),  60.00, 14.20),

-- Resource 6 (Unallocated - no team tag): 3 days (MTD = 450.00)
(6, @BaseDate,                  150.00, 18.00),
(6, DATEADD(DAY, 1, @BaseDate), 150.00, 16.50),
(6, DATEADD(DAY, 2, @BaseDate), 150.00, 19.00);
GO

-- 7. Budgets (5 rows for the current month)
DECLARE @MonthStr CHAR(7) = FORMAT(GETDATE(), 'yyyy-MM');

INSERT INTO dbo.Budgets (team_id, budget_month, monthly_limit, threshold_percent) VALUES
(1, @MonthStr,  500.00, 80.00), -- Platform Engineering (36.0%)
(2, @MonthStr,  750.00, 80.00), -- Data Science (84.0% -> threshold crossed)
(3, @MonthStr, 1000.00, 80.00), -- Payments Core (78.5% -> adding >= $15 crosses 80%)
(4, @MonthStr,  600.00, 80.00), -- Customer Web (47.5%)
(5, @MonthStr,  400.00, 80.00); -- Security Ops (0.0%)
GO

-- 8. Alerts (5 rows)
DECLARE @CurrMonth CHAR(7) = FORMAT(GETDATE(), 'yyyy-MM');
DECLARE @PrevMonth1 CHAR(7) = FORMAT(DATEADD(MONTH, -1, GETDATE()), 'yyyy-MM');
DECLARE @PrevMonth2 CHAR(7) = FORMAT(DATEADD(MONTH, -2, GETDATE()), 'yyyy-MM');

INSERT INTO dbo.Alerts (budget_id, alert_month, threshold_percent, actual_spend, consumed_percent, message) VALUES
(2, @CurrMonth,  80.00, 630.00, 84.00, N'Data Science crossed 80.00% of monthly budget ($630.00 / $750.00).'),
(1, @PrevMonth1, 80.00, 420.00, 84.00, N'Historical: Platform Engineering crossed 80.00% threshold.'),
(3, @PrevMonth1, 80.00, 850.00, 85.00, N'Historical: Payments Core crossed 80.00% threshold.'),
(4, @PrevMonth1, 80.00, 510.00, 85.00, N'Historical: Customer Web crossed 80.00% threshold.'),
(5, @PrevMonth2, 80.00, 340.00, 85.00, N'Historical: Security Ops crossed 80.00% threshold.');
GO

-- 9. Recommendations (5 rows across Open, Accepted, Applied, Rejected states)
INSERT INTO dbo.Recommendations (resource_id, recommendation_type, description, estimated_monthly_savings, status, updated_at) VALUES
(5, N'Rightsize VM',         N'Downsize dev-legacy-batch-vm from Standard_D4s to Standard_B2ms (avg util 12.6%).', 110.00, 'Open',     NULL),
(6, N'Schedule Auto-Stop',   N'Stop orphan-ml-training-vm outside business hours (avg util 17.8%).',                220.00, 'Accepted', SYSDATETIME()),
(4, N'Reserved Instance',    N'Switch portal-frontend-aks nodes to 1-year reserved pricing.',                       85.00, 'Applied',  SYSDATETIME()),
(1, N'Storage Tiering',      N'Move cold logs on prod-payment-api-vm to infrequent access tier.',                   40.00, 'Applied',  SYSDATETIME()),
(3, N'Pause Idle Warehouse', N'Auto-pause analytics-warehouse-01 after 30 mins of inactivity.',                     95.00, 'Rejected', SYSDATETIME());
GO