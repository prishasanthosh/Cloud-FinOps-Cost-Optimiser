-- ============================================================================
-- Cloud FinOps Cost Optimiser - Report Queries (R1, R2, R3) & Transaction Demo
-- ============================================================================

USE CloudFinOpsDb;
GO

-- ----------------------------------------------------------------------------
-- R1: Month-to-date cost per team (includes 'Unallocated' for untagged resources)
-- ----------------------------------------------------------------------------
SELECT
    team_name AS TeamName,
    usage_month AS BillingMonth,
    resource_count AS ActiveResources,
    total_cost AS MonthToDateCost
FROM dbo.vw_TeamMonthlyCost
WHERE usage_month = FORMAT(GETDATE(), 'yyyy-MM')
ORDER BY total_cost DESC;
GO

-- ----------------------------------------------------------------------------
-- R2: Ten most expensive resources
-- ----------------------------------------------------------------------------
SELECT TOP 10
    resource_id AS ResourceId,
    resource_code AS ResourceCode,
    resource_name AS ResourceName,
    resource_type AS ResourceType,
    account_name AS CloudAccount,
    team_name AS AllocatedTeam,
    total_cost AS TotalCost,
    CAST(overall_avg_utilisation AS DECIMAL(5,2)) AS AvgUtilisationPercent
FROM dbo.vw_ResourceCostSummary
ORDER BY total_cost DESC, resource_id ASC;
GO

-- ----------------------------------------------------------------------------
-- R3: Savings identified versus savings realised
-- ----------------------------------------------------------------------------
SELECT
    COUNT(*) AS TotalRecommendations,
    COALESCE(SUM(CASE WHEN status <> 'Rejected' THEN estimated_monthly_savings ELSE 0.00 END), 0.00) AS SavingsIdentified,
    COALESCE(SUM(CASE WHEN status = 'Applied' THEN estimated_monthly_savings ELSE 0.00 END), 0.00) AS SavingsRealised,
    COALESCE(SUM(CASE WHEN status IN ('Open', 'Accepted') THEN estimated_monthly_savings ELSE 0.00 END), 0.00) AS PendingSavings
FROM dbo.Recommendations;
GO

-- ----------------------------------------------------------------------------
-- Multi-Table Transaction Example (Apply Recommendation + Update Resource Status)
-- ----------------------------------------------------------------------------
BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @RecId INT = 2; -- Accepted recommendation in sample data
    DECLARE @ResId INT;

    SELECT @ResId = resource_id
    FROM dbo.Recommendations
    WHERE recommendation_id = @RecId AND status = 'Accepted';

    IF @ResId IS NULL
    BEGIN
        THROW 50001, 'Recommendation must be in Accepted state before applying.', 1;
    END

    UPDATE dbo.Recommendations
    SET status = 'Applied',
        updated_at = SYSDATETIME()
    WHERE recommendation_id = @RecId;

    UPDATE dbo.Resources
    SET status = 'Optimised'
    WHERE resource_id = @ResId;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO