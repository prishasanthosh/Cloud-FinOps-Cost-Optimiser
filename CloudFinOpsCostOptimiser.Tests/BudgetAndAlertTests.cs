using CloudFinOpsCostOptimiser.Entity;
using CloudFinOpsCostOptimiser.Exceptions;
using CloudFinOpsCostOptimiser.Services;
using CloudFinOpsCostOptimiser.Util;
using Microsoft.Data.SqlClient;
using NUnit.Framework;

namespace CloudFinOpsCostOptimiser.Tests
{
    [TestFixture]
    public class BudgetAndAlertTests
    {
        private IAccountResourceService _accountResourceService = null!;
        private ICostService _costService = null!;
        private IBudgetService _budgetService = null!;

        private readonly List<int> _createdResourceIds = new();
        private readonly List<int> _createdAccountIds = new();
        private readonly List<int> _createdTeamIds = new();
        private readonly List<int> _createdTagIds = new();

        [SetUp]
        public void SetUp()
        {
            _accountResourceService = new AccountResourceServiceImpl();
            _budgetService = new BudgetServiceImpl();
            _costService = new CostServiceImpl();
        }

        [TearDown]
        public void TearDown()
        {
            SqlConnection conn = DbConnectionUtil.GetConnection();
            foreach (int resId in _createdResourceIds)
            {
                using var cmd = new SqlCommand("DELETE FROM dbo.Resources WHERE resource_id = @id;", conn);
                cmd.Parameters.AddWithValue("@id", resId);
                cmd.ExecuteNonQuery();
            }
            foreach (int tagId in _createdTagIds)
            {
                using var cmd = new SqlCommand("DELETE FROM dbo.Tags WHERE tag_id = @id;", conn);
                cmd.Parameters.AddWithValue("@id", tagId);
                cmd.ExecuteNonQuery();
            }
            foreach (int teamId in _createdTeamIds)
            {
                using var cmd = new SqlCommand("DELETE FROM dbo.Teams WHERE team_id = @id;", conn);
                cmd.Parameters.AddWithValue("@id", teamId);
                cmd.ExecuteNonQuery();
            }
            foreach (int accId in _createdAccountIds)
            {
                using var cmd = new SqlCommand("DELETE FROM dbo.CloudAccounts WHERE account_id = @id;", conn);
                cmd.Parameters.AddWithValue("@id", accId);
                cmd.ExecuteNonQuery();
            }

            _createdResourceIds.Clear();
            _createdTagIds.Clear();
            _createdTeamIds.Clear();
            _createdAccountIds.Clear();
        }

        private (Team team, Resource res) CreateTaggedTeamAndResource()
        {
            string suffix = Guid.NewGuid().ToString("N")[..8];
            var acc = _accountResourceService.RegisterCloudAccount($"TST-ACC-{suffix}", $"Account {suffix}", "Azure");
            _createdAccountIds.Add(acc.AccountId);

            var team = _accountResourceService.RegisterTeam($"Team-{suffix}", "Owner Test", "owner@test.com");
            _createdTeamIds.Add(team.TeamId);

            var res = _accountResourceService.RegisterResource(acc.AccountId, $"res-{suffix}", $"VM-{suffix}", "Compute VM", "centralindia");
            _createdResourceIds.Add(res.ResourceId);

            var tag = _accountResourceService.TagResource(res.ResourceId, "team", team.TeamName);
            _createdTagIds.Add(tag.TagId);

            return (team, res);
        }

        [Test]
        public void TC03_BudgetAlert_CrossedFirstTime_RaisesExactlyOneAlert()
        {
            var (team, res) = CreateTaggedTeamAndResource();
            _budgetService.DefineTeamBudget(team.TeamId, "2097-03", 1000.00m, 80.00m);

            var (_, alert) = _costService.AddDailyCostRecord(res.ResourceId, new DateTime(2097, 3, 5), 850.00m, 70.00m);

            Assert.That(alert, Is.Not.Null);
            Assert.That(alert!.ConsumedPercent, Is.EqualTo(85.00m));
        }

        [Test]
        public void TC03_BudgetAlert_CrossedAgainSameMonth_DoesNotDuplicateAndManualThrows()
        {
            var (team, res) = CreateTaggedTeamAndResource();
            Budget budget = _budgetService.DefineTeamBudget(team.TeamId, "2097-04", 1000.00m, 80.00m);

            // First threshold breach -> raises alert
            var (_, firstAlert) = _costService.AddDailyCostRecord(res.ResourceId, new DateTime(2097, 4, 1), 820.00m, 65.00m);
            // Second spend in same month -> no duplicate alert created
            var (_, secondAlert) = _costService.AddDailyCostRecord(res.ResourceId, new DateTime(2097, 4, 2), 100.00m, 68.00m);

            List<Alert> monthAlerts = _budgetService.GetAlertsForMonth("2097-04")
                .Where(a => a.BudgetId == budget.BudgetId)
                .ToList();

            Assert.That(firstAlert, Is.Not.Null);
            Assert.That(secondAlert, Is.Null);
            Assert.That(monthAlerts.Count, Is.EqualTo(1));

            // Explicit manual trigger throws DuplicateBudgetAlertException (BR3)
            Assert.Throws<DuplicateBudgetAlertException>(() =>
                _budgetService.RaiseManualThresholdAlert(team.TeamId, "2097-04"));
        }

        [Test]
        public void TC05_BudgetCalculations_Dataset1_ReturnsExpectedPercentageAndForecast()
        {
            var (team, res) = CreateTaggedTeamAndResource();
            // April has 30 days; $300 spent in 10 elapsed days => 30% consumed, $30/day * 30 = $900.00 forecast
            _budgetService.DefineTeamBudget(team.TeamId, "2097-04", 1000.00m, 80.00m);
            _costService.AddDailyCostRecord(res.ResourceId, new DateTime(2097, 4, 10), 300.00m, 55.00m);

            BudgetStatusSummary status = _budgetService.GetBudgetStatus(team.TeamId, "2097-04", elapsedDaysOverride: 10);

            Assert.That(status.ConsumedPercent, Is.EqualTo(30.00m));
            Assert.That(status.MonthEndForecast, Is.EqualTo(900.00m));
            Assert.That(status.AlertRaised, Is.False);
        }

        [Test]
        public void TC05_BudgetCalculations_Dataset2_ReturnsExpectedPercentageAndForecast()
        {
            var (team, res) = CreateTaggedTeamAndResource();
            // March has 31 days; $450 spent in 15 elapsed days => 90% of $500 limit, $30/day * 31 = $930.00 forecast
            _budgetService.DefineTeamBudget(team.TeamId, "2097-03", 500.00m, 80.00m);
            _costService.AddDailyCostRecord(res.ResourceId, new DateTime(2097, 3, 15), 450.00m, 72.00m);

            BudgetStatusSummary status = _budgetService.GetBudgetStatus(team.TeamId, "2097-03", elapsedDaysOverride: 15);

            Assert.That(status.ConsumedPercent, Is.EqualTo(90.00m));
            Assert.That(status.MonthEndForecast, Is.EqualTo(930.00m));
            Assert.That(status.AlertRaised, Is.True);
        }

        [Test]
        public void TC08_DefineTeamBudget_InvalidInputs_ThrowsValidationException()
        {
            Assert.Throws<ValidationException>(() =>
                _budgetService.DefineTeamBudget(1, "invalid-month", 500.00m, 80.00m));

            Assert.Throws<ValidationException>(() =>
                _budgetService.DefineTeamBudget(1, "2026-12", -200.00m, 80.00m));
        }
    }
}