
/*
====================================================================
PROJECT  : Cloud FinOps Cost Optimiser
SPRINT   : Sprint 1
FILE     : 02_InsertSampleData.sql
DATABASE : CloudFinOpsDB

PURPOSE:
1. Insert realistic sample data into all nine tables.
2. Demonstrate AWS, Azure and GCP accounts.
3. Demonstrate multiple teams and cloud resources.
4. Demonstrate resource tagging and unallocated resources.
5. Insert daily cloud cost records.
6. Insert monthly budgets and budget alerts.
7. Insert recommendations in different lifecycle states.
8. Verify inserted data using row counts and business queries.

EXECUTION:
Run AFTER 01_CreateTables.sql.

SAMPLE DATA:
CloudAccount       : 5
Team               : 5
Resource           : 13
Tag                : 10
ResourceTag        : 27
DailyCostRecord    : 52
Budget             : 5
Alert              : 3
Recommendation     : 6

TOTAL              : 126 RECORDS
====================================================================
*/

USE CloudFinOpsDB;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY

    BEGIN TRANSACTION;

    -- =========================================================
    -- 1. CLOUD ACCOUNT
    -- =========================================================

    SET IDENTITY_INSERT CloudAccount ON;

    INSERT INTO CloudAccount
    (
        AccountId,
        AccountName,
        Provider,
        ProviderAccountNumber,
        CreatedOn
    )
    VALUES
    (1, N'prod-aws-001', N'AWS', N'111122223333', '2024-01-15'),
    (2, N'dev-aws-002', N'AWS', N'444455556666', '2024-02-10'),
    (3, N'prod-azure-001', N'Azure', N'a1b2c3d4-0001', '2024-03-01'),
    (4, N'analytics-gcp-001', N'GCP', N'finops-analytics-01', '2024-04-20'),
    (5, N'sandbox-azure-002', N'Azure', N'a1b2c3d4-0002', '2024-06-05');

    SET IDENTITY_INSERT CloudAccount OFF;


    -- =========================================================
    -- 2. TEAM
    -- =========================================================

    SET IDENTITY_INSERT Team ON;

    INSERT INTO Team
    (
        TeamId,
        TeamName,
        OwnerName,
        OwnerEmail
    )
    VALUES
    (1, N'Platform', N'Aarav Mehta', N'aarav.mehta@finops.example'),
    (2, N'Data Engineering', N'Diya Nair', N'diya.nair@finops.example'),
    (3, N'Web Apps', N'Kabir Rao', N'kabir.rao@finops.example'),
    (4, N'Machine Learning', N'Meera Iyer', N'meera.iyer@finops.example'),
    (5, N'Security', N'Rohan Das', N'rohan.das@finops.example');

    SET IDENTITY_INSERT Team OFF;


    -- =========================================================
    -- 3. RESOURCE
    -- =========================================================

    SET IDENTITY_INSERT Resource ON;

    INSERT INTO Resource
    (
        ResourceId,
        AccountId,
        ResourceName,
        ResourceType,
        Region,
        IsActive,
        CreatedOn
    )
    VALUES
    (1, 1, N'web-prod-vm-01', N'VM', N'ap-south-1', 1, '2025-01-10'),
    (2, 1, N'web-prod-lb', N'LoadBalancer', N'ap-south-1', 1, '2025-01-10'),
    (3, 1, N'checkout-db-prod', N'Database', N'ap-south-1', 1, '2025-01-10'),
    (4, 3, N'platform-aks-cluster', N'Kubernetes', N'centralindia', 1, '2025-01-10'),
    (5, 2, N'platform-ci-vm', N'VM', N'ap-south-1', 1, '2025-01-10'),
    (6, 4, N'etl-warehouse', N'Database', N'asia-south1', 1, '2025-01-10'),
    (7, 4, N'etl-batch-vm', N'VM', N'asia-south1', 1, '2025-01-10'),
    (8, 4, N'raw-data-bucket', N'Storage', N'asia-south1', 1, '2025-01-10'),
    (9, 5, N'ml-gpu-vm', N'VM', N'centralindia', 1, '2025-01-10'),
    (10, 5, N'ml-model-store', N'Storage', N'centralindia', 1, '2025-01-10'),
    (11, 3, N'sec-log-archive', N'Storage', N'centralindia', 1, '2025-01-10'),
    (12, 5, N'sandbox-test-vm', N'VM', N'centralindia', 1, '2025-01-10'),
    (13, 2, N'legacy-fn-app', N'Function', N'ap-south-1', 1, '2025-01-10');

    SET IDENTITY_INSERT Resource OFF;


    -- =========================================================
    -- 4. TAG
    -- Team tags reference TeamId.
    -- Other tags have TeamId = NULL.
    -- =========================================================

    SET IDENTITY_INSERT Tag ON;

    INSERT INTO Tag
    (
        TagId,
        TagKey,
        TagValue,
        TeamId
    )
    VALUES
    (1, N'team', N'Platform', 1),
    (2, N'team', N'Data Engineering', 2),
    (3, N'team', N'Web Apps', 3),
    (4, N'team', N'Machine Learning', 4),
    (5, N'team', N'Security', 5),
    (6, N'env', N'prod', NULL),
    (7, N'env', N'dev', NULL),
    (8, N'env', N'sandbox', NULL),
    (9, N'project', N'checkout', NULL),
    (10, N'cost-center', N'CC-100', NULL);

    SET IDENTITY_INSERT Tag OFF;


    -- =========================================================
    -- 5. RESOURCE TAG
    -- Resources 12 and 13 intentionally have no team tag.
    -- They should appear as Unallocated in the view.
    -- =========================================================

    INSERT INTO ResourceTag
    (
        ResourceId,
        TagId,
        TaggedOn
    )
    VALUES
    (1, 3, '2025-01-11'),
    (1, 6, '2025-01-11'),
    (1, 9, '2025-01-11'),

    (2, 3, '2025-01-11'),
    (2, 6, '2025-01-11'),

    (3, 3, '2025-01-11'),
    (3, 6, '2025-01-11'),
    (3, 9, '2025-01-11'),

    (4, 1, '2025-01-11'),
    (4, 6, '2025-01-11'),
    (4, 10, '2025-01-11'),

    (5, 1, '2025-01-11'),
    (5, 7, '2025-01-11'),

    (6, 2, '2025-01-11'),
    (6, 6, '2025-01-11'),

    (7, 2, '2025-01-11'),
    (7, 7, '2025-01-11'),

    (8, 2, '2025-01-11'),
    (8, 6, '2025-01-11'),

    (9, 4, '2025-01-11'),
    (9, 8, '2025-01-11'),

    (10, 4, '2025-01-11'),
    (10, 8, '2025-01-11'),

    (11, 5, '2025-01-11'),
    (11, 6, '2025-01-11'),

    (12, 8, '2025-01-11'),

    (13, 7, '2025-01-11');


    -- =========================================================
    -- 6. DAILY COST RECORD
    -- Four days of cost data for 13 resources.
    -- Total: 52 records.
    -- =========================================================

    INSERT INTO DailyCostRecord
    (
        ResourceId,
        CostDate,
        CostAmount,
        AverageUtilisation
    )
    VALUES

    -- Resource 1
    (1, '2026-12-01', 38.69, 61.00),
    (1, '2026-12-02', 39.85, 62.00),
    (1, '2026-12-03', 37.92, 63.00),
    (1, '2026-12-04', 40.23, 64.00),

    -- Resource 2
    (2, '2026-12-01', 12.12, 55.00),
    (2, '2026-12-02', 12.48, 57.00),
    (2, '2026-12-03', 11.88, 54.00),
    (2, '2026-12-04', 12.60, 56.00),

    -- Resource 3
    (3, '2026-12-01', 55.00, 49.00),
    (3, '2026-12-02', 56.65, 47.00),
    (3, '2026-12-03', 53.90, 50.00),
    (3, '2026-12-04', 57.20, 48.00),

    -- Resource 4
    (4, '2026-12-01', 211.05, 73.00),
    (4, '2026-12-02', 217.35, 72.00),
    (4, '2026-12-03', 206.85, 71.00),
    (4, '2026-12-04', 219.45, 70.00),

    -- Resource 5
    (5, '2026-12-01', 45.45, 12.00),
    (5, '2026-12-02', 46.80, 12.00),
    (5, '2026-12-03', 44.55, 12.00),
    (5, '2026-12-04', 47.25, 12.00),

    -- Resource 6
    (6, '2026-12-01', 160.00, 65.00),
    (6, '2026-12-02', 164.80, 66.00),
    (6, '2026-12-03', 156.80, 67.00),
    (6, '2026-12-04', 166.40, 68.00),

    -- Resource 7
    (7, '2026-12-01', 72.36, 9.00),
    (7, '2026-12-02', 74.52, 11.00),
    (7, '2026-12-03', 70.92, 8.00),
    (7, '2026-12-04', 75.24, 10.00),

    -- Resource 8
    (8, '2026-12-01', 28.28, 41.00),
    (8, '2026-12-02', 29.12, 39.00),
    (8, '2026-12-03', 27.72, 42.00),
    (8, '2026-12-04', 29.40, 40.00),

    -- Resource 9
    (9, '2026-12-01', 180.00, 20.00),
    (9, '2026-12-02', 185.40, 19.00),
    (9, '2026-12-03', 176.40, 18.00),
    (9, '2026-12-04', 187.20, 17.00),

    -- Resource 10
    (10, '2026-12-01', 20.10, 33.00),
    (10, '2026-12-02', 20.70, 33.00),
    (10, '2026-12-03', 19.70, 33.00),
    (10, '2026-12-04', 20.90, 33.00),

    -- Resource 11
    (11, '2026-12-01', 25.25, 29.00),
    (11, '2026-12-02', 26.00, 30.00),
    (11, '2026-12-03', 24.75, 31.00),
    (11, '2026-12-04', 26.25, 32.00),

    -- Resource 12
    (12, '2026-12-01', 40.00, 7.00),
    (12, '2026-12-02', 41.20, 9.00),
    (12, '2026-12-03', 39.20, 6.00),
    (12, '2026-12-04', 41.60, 8.00),

    -- Resource 13
    (13, '2026-12-01', 6.03, 23.00),
    (13, '2026-12-02', 6.21, 21.00),
    (13, '2026-12-03', 5.91, 24.00),
    (13, '2026-12-04', 6.27, 22.00);


    -- =========================================================
    -- 7. BUDGET
    -- December 2026 budgets for all five teams.
    -- =========================================================

    SET IDENTITY_INSERT Budget ON;

    INSERT INTO Budget
    (
        BudgetId,
        TeamId,
        BudgetMonth,
        BudgetAmount,
        AlertThresholdPercent
    )
    VALUES
    (1, 1, '2026-12-01', 950, 80),
    (2, 2, '2026-12-01', 1250, 80),
    (3, 3, '2026-12-01', 550, 80),
    (4, 4, '2026-12-01', 1600, 80),
    (5, 5, '2026-12-01', 250, 80);

    SET IDENTITY_INSERT Budget OFF;


    -- =========================================================
    -- 8. ALERT
    -- Platform: 80% and 100% thresholds.
    -- Data Engineering: 80% threshold.
    -- =========================================================

    INSERT INTO Alert
    (
        BudgetId,
        ThresholdPercent,
        ConsumedPercent,
        RaisedOn,
        Message
    )
    VALUES
    (
        1, 80, 81.27,
        '2026-12-03T09:00:00',
        N'Platform has consumed 81.27% of its Dec 2026 budget (threshold 80%)'
    ),
    (
        1, 100, 109.34,
        '2026-12-04T09:00:00',
        N'Platform has consumed 109.34% of its Dec 2026 budget (threshold 100%)'
    ),
    (
        2, 80, 84.44,
        '2026-12-04T09:00:00',
        N'Data Engineering has consumed 84.44% of its Dec 2026 budget (threshold 80%)'
    );


    -- =========================================================
    -- 9. RECOMMENDATION
    -- Different recommendation lifecycle states.
    -- Two recommendations are Applied.
    -- =========================================================

    SET IDENTITY_INSERT Recommendation ON;

    INSERT INTO Recommendation
    (
        RecommendationId,
        ResourceId,
        Title,
        IdentifiedSavings,
        RealisedSavings,
        Status,
        CreatedOn,
        UpdatedOn
    )
    VALUES

    (
        1, 5,
        N'Rightsize CI VM to a burstable instance (14% average utilisation)',
        600, NULL, N'Open',
        '2026-12-02T10:00:00',
        '2026-12-02T10:00:00'
    ),

    (
        2, 7,
        N'Shut down ETL batch VM outside the nightly window (9% utilisation)',
        1000, NULL, N'Accepted',
        '2026-12-02T10:00:00',
        '2026-12-02T10:00:00'
    ),

    (
        3, 9,
        N'Replace on-demand GPU VM with spot capacity (18% utilisation)',
        2400, 2150, N'Applied',
        '2026-12-01T10:00:00',
        '2026-12-01T10:00:00'
    ),

    (
        4, 12,
        N'Delete idle sandbox test VM (7% utilisation)',
        600, 600, N'Applied',
        '2026-12-01T10:00:00',
        '2026-12-01T10:00:00'
    ),

    (
        5, 13,
        N'Retire legacy function app',
        150, NULL, N'Rejected',
        '2026-12-03T10:00:00',
        '2026-12-03T10:00:00'
    ),

    (
        6, 8,
        N'Move raw data bucket to a cold storage tier',
        200, NULL, N'Open',
        '2026-12-03T10:00:00',
        '2026-12-03T10:00:00'
    );

    SET IDENTITY_INSERT Recommendation OFF;


    -- =========================================================
    -- 10. COMMIT TRANSACTION
    -- =========================================================

    COMMIT TRANSACTION;

    PRINT 'Sample data inserted successfully.';
    PRINT 'All nine tables have been populated.';

END TRY

BEGIN CATCH

    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;

    -- Reset IDENTITY_INSERT settings after a failed insert.
    -- These statements are safe when IDENTITY_INSERT is already OFF.
    BEGIN TRY
        SET IDENTITY_INSERT CloudAccount OFF;
    END TRY
    BEGIN CATCH
    END CATCH;

    BEGIN TRY
        SET IDENTITY_INSERT Team OFF;
    END TRY
    BEGIN CATCH
    END CATCH;

    BEGIN TRY
        SET IDENTITY_INSERT Resource OFF;
    END TRY
    BEGIN CATCH
    END CATCH;

    BEGIN TRY
        SET IDENTITY_INSERT Tag OFF;
    END TRY
    BEGIN CATCH
    END CATCH;

    BEGIN TRY
        SET IDENTITY_INSERT Budget OFF;
    END TRY
    BEGIN CATCH
    END CATCH;

    BEGIN TRY
        SET IDENTITY_INSERT Recommendation OFF;
    END TRY
    BEGIN CATCH
    END CATCH;

    THROW;

END CATCH;
GO


-- =============================================================
-- 11. VERIFY ROW COUNTS
-- =============================================================

SELECT 'CloudAccount' AS TableName, COUNT(*) AS TotalRows FROM CloudAccount
UNION ALL
SELECT 'Team', COUNT(*) FROM Team
UNION ALL
SELECT 'Resource', COUNT(*) FROM Resource
UNION ALL
SELECT 'Tag', COUNT(*) FROM Tag
UNION ALL
SELECT 'ResourceTag', COUNT(*) FROM ResourceTag
UNION ALL
SELECT 'DailyCostRecord', COUNT(*) FROM DailyCostRecord
UNION ALL
SELECT 'Budget', COUNT(*) FROM Budget
UNION ALL
SELECT 'Alert', COUNT(*) FROM Alert
UNION ALL
SELECT 'Recommendation', COUNT(*) FROM Recommendation;
GO


-- =============================================================
-- 12. VERIFY RESOURCE ALLOCATION
-- Resources 12 and 13 should be Unallocated.
-- =============================================================

SELECT *
FROM vw_ResourceAllocation
ORDER BY ResourceId;
GO


-- =============================================================
-- 13. VERIFY DAILY COST RECORDS
-- =============================================================

SELECT
    r.ResourceName,
    c.CostDate,
    c.CostAmount,
    c.AverageUtilisation
FROM DailyCostRecord c
INNER JOIN Resource r
    ON c.ResourceId = r.ResourceId
ORDER BY
    c.CostDate,
    r.ResourceId;
GO


-- =============================================================
-- 14. VERIFY TEAM-WISE COST
-- =============================================================

SELECT
    a.TeamName,
    SUM(c.CostAmount) AS TotalCost,
    COUNT(c.DailyCostRecordId) AS TotalCostRecords
FROM vw_ResourceAllocation a
INNER JOIN DailyCostRecord c
    ON a.ResourceId = c.ResourceId
GROUP BY a.TeamName
ORDER BY TotalCost DESC;
GO


-- =============================================================
-- 15. VERIFY BUDGET CONSUMPTION
-- =============================================================

SELECT
    t.TeamName,
    b.BudgetMonth,
    b.BudgetAmount,
    COALESCE(SUM(c.CostAmount), 0) AS TotalSpent,

    CAST
    (
        COALESCE(SUM(c.CostAmount), 0)
        * 100.0 / b.BudgetAmount
        AS DECIMAL(7,2)
    ) AS ConsumedPercent,

    b.AlertThresholdPercent

FROM Budget b

INNER JOIN Team t
    ON b.TeamId = t.TeamId

LEFT JOIN Tag tg
    ON tg.TeamId = t.TeamId

LEFT JOIN ResourceTag rt
    ON rt.TagId = tg.TagId

LEFT JOIN DailyCostRecord c
    ON c.ResourceId = rt.ResourceId
    AND c.CostDate >= b.BudgetMonth
    AND c.CostDate < DATEADD(MONTH, 1, b.BudgetMonth)

GROUP BY
    t.TeamName,
    b.BudgetMonth,
    b.BudgetAmount,
    b.AlertThresholdPercent

ORDER BY t.TeamName;
GO


-- =============================================================
-- 16. VERIFY RECOMMENDATION STATUS
-- =============================================================

SELECT
    Status,
    COUNT(*) AS RecommendationCount,
    SUM(IdentifiedSavings) AS TotalIdentifiedSavings,
    SUM(COALESCE(RealisedSavings, 0)) AS TotalRealisedSavings
FROM Recommendation
GROUP BY Status
ORDER BY Status;
GO


-- =============================================================
-- 17. FINAL SUCCESS MESSAGE
-- =============================================================

PRINT '==============================================';
PRINT 'CLOUD FINOPS COST OPTIMISER - SPRINT 1';
PRINT 'SAMPLE DATA VERIFICATION COMPLETED';
PRINT '==============================================';
GO
