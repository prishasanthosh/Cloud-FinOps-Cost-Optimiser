
/*
====================================================================
PROJECT  : Cloud FinOps Cost Optimiser
SPRINT   : Sprint 1
FILE     : 03_ReportQueries.sql
DATABASE : CloudFinOpsDB

REPORTS:
R1 - Month-to-date cost per team
R2 - Top 10 most expensive resources
R3 - Identified savings vs realised savings
R4 - Budget consumption and month-end forecast

DEPENDENCIES:
01_CreateTables.sql
02_InsertSampleData.sql
====================================================================
*/

USE CloudFinOpsDB;
GO

-- =============================================================
-- R1. MONTH-TO-DATE COST PER TEAM
-- Shows total cost and number of billed resources per team.
-- =============================================================

DECLARE @AsOf DATE = '2026-12-04';

SELECT
    a.TeamName,

    COUNT(DISTINCT c.ResourceId) AS ResourcesBilled,

    CAST(SUM(c.CostAmount) AS DECIMAL(18,2))
        AS MonthToDateCost

FROM DailyCostRecord c

INNER JOIN vw_ResourceAllocation a
    ON a.ResourceId = c.ResourceId

WHERE
    c.CostDate >= DATEFROMPARTS(YEAR(@AsOf), MONTH(@AsOf), 1)
    AND c.CostDate <= @AsOf

GROUP BY
    a.TeamName

ORDER BY
    MonthToDateCost DESC;
GO


-- =============================================================
-- R2. TOP 10 MOST EXPENSIVE RESOURCES
-- Identifies resources contributing the highest cloud costs.
-- =============================================================

SELECT TOP (10)

    r.ResourceId,
    r.ResourceName,
    r.ResourceType,

    ca.AccountName,
    ca.Provider,

    a.TeamName,

    CAST(SUM(c.CostAmount) AS DECIMAL(18,2))
        AS TotalCost

FROM DailyCostRecord c

INNER JOIN Resource r
    ON r.ResourceId = c.ResourceId

INNER JOIN CloudAccount ca
    ON ca.AccountId = r.AccountId

INNER JOIN vw_ResourceAllocation a
    ON a.ResourceId = r.ResourceId

GROUP BY
    r.ResourceId,
    r.ResourceName,
    r.ResourceType,
    ca.AccountName,
    ca.Provider,
    a.TeamName

ORDER BY
    TotalCost DESC,
    r.ResourceId;
GO


-- =============================================================
-- R3. IDENTIFIED SAVINGS VS REALISED SAVINGS
--
-- Identified savings:
-- Recommendations that are not Rejected.
--
-- Realised savings:
-- Actual savings from Applied recommendations.
-- =============================================================

SELECT

    a.TeamName,

    CAST
    (
        SUM
        (
            CASE
                WHEN rec.Status <> N'Rejected'
                THEN rec.IdentifiedSavings
                ELSE 0
            END
        )
        AS DECIMAL(18,2)
    ) AS SavingsIdentified,

    CAST
    (
        SUM
        (
            CASE
                WHEN rec.Status = N'Applied'
                THEN rec.RealisedSavings
                ELSE 0
            END
        )
        AS DECIMAL(18,2)
    ) AS SavingsRealised

FROM Recommendation rec

INNER JOIN vw_ResourceAllocation a
    ON a.ResourceId = rec.ResourceId

GROUP BY
    a.TeamName

ORDER BY
    SavingsIdentified DESC;
GO


-- =============================================================
-- R4. BUDGET CONSUMPTION AND MONTH-END FORECAST
--
-- Consumed percentage = Spent / Budget * 100
--
-- Forecast = Average daily spending * Days in month
--
-- This is a simple linear forecast based on spending so far.
-- =============================================================

DECLARE @AsOfDate DATE = '2026-12-04';

SELECT

    t.TeamName,

    b.BudgetMonth,

    b.BudgetAmount,

    s.Spent,

    CAST
    (
        s.Spent * 100.0 / b.BudgetAmount
        AS DECIMAL(7,2)
    ) AS ConsumedPercent,

    CAST
    (
        s.Spent * 1.0 / DAY(@AsOfDate)
        * DAY(EOMONTH(b.BudgetMonth))
        AS DECIMAL(18,2)
    ) AS ForecastMonthEnd,

    CASE
        WHEN s.Spent * 100.0 / b.BudgetAmount >= 100
            THEN N'Over Budget'

        WHEN s.Spent * 100.0 / b.BudgetAmount
             >= b.AlertThresholdPercent
            THEN N'Alert Threshold Crossed'

        ELSE N'Within Budget'
    END AS BudgetStatus

FROM Budget b

INNER JOIN Team t
    ON t.TeamId = b.TeamId

CROSS APPLY
(
    SELECT
        COALESCE(SUM(c.CostAmount), 0) AS Spent

    FROM DailyCostRecord c

    INNER JOIN vw_ResourceAllocation a
        ON a.ResourceId = c.ResourceId

    WHERE
        a.TeamId = b.TeamId
        AND c.CostDate >= b.BudgetMonth
        AND c.CostDate <= @AsOfDate

) s

WHERE
    b.BudgetMonth = '2026-12-01'

ORDER BY
    ConsumedPercent DESC;
GO


-- =============================================================
-- END OF REPORT QUERIES
-- =============================================================

PRINT 'All four Cloud FinOps reports executed successfully.';
GO
