
/*
====================================================================
PROJECT  : Cloud FinOps Cost Optimiser
SPRINT   : Sprint 1
FILE     : 04_TransactionDemo.sql
DATABASE : CloudFinOpsDB

PURPOSE:
Demonstrate transaction management using:
1. BEGIN TRANSACTION
2. INSERT into DailyCostRecord
3. Calculate team expenditure
4. Check budget threshold
5. INSERT into Alert when threshold is crossed
6. COMMIT on success
7. ROLLBACK on failure

BUSINESS RULES:
BR1 - Duplicate daily cost records are prevented.
BR3 - Duplicate budget threshold alerts are prevented.
====================================================================
*/

USE CloudFinOpsDB;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

-- =============================================================
-- 1. INPUT PARAMETERS
-- Resource 1 belongs to Web Apps.
-- Web Apps has a December budget of 550.
-- =============================================================

DECLARE @ResourceId INT = 1;

DECLARE @CostDate DATE = '2026-12-05';

DECLARE @Amount DECIMAL(18,2) = 38.50;

DECLARE @Utilisation DECIMAL(5,2) = 61.00;


-- =============================================================
-- 2. DECLARE VARIABLES
-- =============================================================

DECLARE @TeamId INT;

DECLARE @TeamName NVARCHAR(100);

DECLARE @BudgetId INT;

DECLARE @BudgetAmount DECIMAL(18,2);

DECLARE @Threshold DECIMAL(5,2);

DECLARE @Spent DECIMAL(18,2);

DECLARE @ConsumedPercent DECIMAL(7,2);


-- =============================================================
-- 3. EXECUTE TRANSACTION
-- =============================================================

BEGIN TRY

    BEGIN TRANSACTION;

    PRINT 'Transaction started.';


    -- ---------------------------------------------------------
    -- STEP 1: INSERT DAILY COST RECORD
    -- ---------------------------------------------------------

    INSERT INTO DailyCostRecord
    (
        ResourceId,
        CostDate,
        CostAmount,
        AverageUtilisation
    )
    VALUES
    (
        @ResourceId,
        @CostDate,
        @Amount,
        @Utilisation
    );

    PRINT 'Daily cost record inserted successfully.';


    -- ---------------------------------------------------------
    -- STEP 2: FIND RESOURCE OWNER TEAM
    -- ---------------------------------------------------------

    SELECT
        @TeamId = TeamId,
        @TeamName = TeamName

    FROM vw_ResourceAllocation

    WHERE ResourceId = @ResourceId;


    -- ---------------------------------------------------------
    -- STEP 3: FIND MONTHLY TEAM BUDGET
    -- ---------------------------------------------------------

    SELECT
        @BudgetId = BudgetId,
        @BudgetAmount = BudgetAmount,
        @Threshold = AlertThresholdPercent

    FROM Budget

    WHERE
        TeamId = @TeamId
        AND BudgetMonth =
            DATEFROMPARTS(YEAR(@CostDate), MONTH(@CostDate), 1);


    -- ---------------------------------------------------------
    -- STEP 4: CALCULATE TOTAL MONTHLY SPENDING
    -- ---------------------------------------------------------

    IF @BudgetId IS NOT NULL
    BEGIN

        SELECT
            @Spent = COALESCE(SUM(c.CostAmount), 0)

        FROM DailyCostRecord c

        INNER JOIN vw_ResourceAllocation a
            ON a.ResourceId = c.ResourceId

        WHERE
            a.TeamId = @TeamId
            AND c.CostDate >=
                DATEFROMPARTS(YEAR(@CostDate), MONTH(@CostDate), 1)
            AND c.CostDate <= @CostDate;


        -- Calculate budget consumption percentage.

        SET @ConsumedPercent =
            CAST
            (
                @Spent * 100.0 / @BudgetAmount
                AS DECIMAL(7,2)
            );


        PRINT 'Team: ' + @TeamName;

        PRINT 'Total spending: ' + CAST(@Spent AS NVARCHAR(30));

        PRINT 'Budget: ' + CAST(@BudgetAmount AS NVARCHAR(30));

        PRINT 'Budget consumed: '
            + CAST(@ConsumedPercent AS NVARCHAR(30)) + '%';


        -- -----------------------------------------------------
        -- STEP 5: CHECK ALERT THRESHOLD
        -- -----------------------------------------------------

        IF @ConsumedPercent >= @Threshold

        BEGIN

            -- BR3: Do not create duplicate threshold alerts.

            IF NOT EXISTS
            (
                SELECT 1
                FROM Alert
                WHERE
                    BudgetId = @BudgetId
                    AND ThresholdPercent = @Threshold
            )

            BEGIN

                INSERT INTO Alert
                (
                    BudgetId,
                    ThresholdPercent,
                    ConsumedPercent,
                    Message
                )
                VALUES
                (
                    @BudgetId,
                    @Threshold,
                    @ConsumedPercent,
                    N'Budget threshold crossed for team '
                    + @TeamName
                );

                PRINT 'Budget alert inserted successfully.';

            END

            ELSE

            BEGIN

                PRINT 'Alert already exists for this budget threshold.';

            END

        END

        ELSE

        BEGIN

            PRINT 'Budget threshold has not been crossed.';

        END

    END

    ELSE

    BEGIN

        PRINT 'No monthly budget found for this resource team.';

    END


    -- ---------------------------------------------------------
    -- STEP 6: COMMIT TRANSACTION
    -- ---------------------------------------------------------

    COMMIT TRANSACTION;

    PRINT 'Transaction committed successfully.';

END TRY

BEGIN CATCH

    -- ---------------------------------------------------------
    -- STEP 7: ROLLBACK IF AN ERROR OCCURS
    -- ---------------------------------------------------------

    IF XACT_STATE() <> 0
    BEGIN
        ROLLBACK TRANSACTION;
    END;

    PRINT 'Transaction failed.';

    PRINT 'Error Number: ' + CAST(ERROR_NUMBER() AS NVARCHAR(20));

    PRINT 'Error Message: ' + ERROR_MESSAGE();

END CATCH;
GO


-- =============================================================
-- 4. VERIFY TRANSACTION RESULTS
-- =============================================================

-- Verify inserted cost record.

SELECT *
FROM DailyCostRecord
WHERE
    ResourceId = 1
    AND CostDate = '2026-12-05';


-- Verify alert generated for Web Apps.

SELECT
    al.AlertId,
    t.TeamName,
    al.ThresholdPercent,
    al.ConsumedPercent,
    al.RaisedOn,
    al.Message

FROM Alert al

INNER JOIN Budget b
    ON al.BudgetId = b.BudgetId

INNER JOIN Team t
    ON b.TeamId = t.TeamId

WHERE t.TeamName = N'Web Apps';

GO


-- =============================================================
-- END OF TRANSACTION DEMONSTRATION
-- =============================================================

PRINT 'Transaction demonstration completed.';
GO
