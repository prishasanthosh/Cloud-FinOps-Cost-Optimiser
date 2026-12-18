using CloudFinOpsCostOptimiser.Entity;
using CloudFinOpsCostOptimiser.Exceptions;
using CloudFinOpsCostOptimiser.Services;
using CloudFinOpsCostOptimiser.Util;
using Microsoft.Data.SqlClient;
using NUnit.Framework;

namespace CloudFinOpsCostOptimiser.Tests
{
    [TestFixture]
    public class ReportAndDemoScenarioTests
    {
        private IAccountResourceService _accountResourceService = null!;
        private ICostService _costService = null!;
        private IBudgetService _budgetService = null!;
        private IRecommendationService _recommendationService = null!;
        private IReportService _reportService = null!;

        private readonly List<int> _createdResourceIds = new();
        private readonly List<int> _createdAccountIds = new();
        private readonly List<int> _createdTeamIds = new();
        private readonly List<int> _createdTagIds = new();

        [SetUp]
        public void SetUp()
        {
            _accountResourceService = new AccountResourceServiceImpl();
            _costService = new CostServiceImpl();
            _budgetService = new BudgetServiceImpl();
            _recommendationService = new RecommendationServiceImpl();
            _reportService = new ReportServiceImpl();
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

        [Test]
        public void TC06_ReportR1_MonthToDateCostPerTeam_ReturnsExpectedTotals()
        {
            string currentMonth = DateTime.Today.ToString("yyyy-MM");
            List<TeamMonthlyCostReport> report = _reportService.GetMonthToDateCostPerTeam(currentMonth);

            Assert.That(report, Is.Not.Empty);
            Assert.That(report.Any(r => r.TeamName == "Unallocated"), Is.True);
            Assert.That(report.All(r => r.MonthToDateCost > 0), Is.True);
        }

        [Test]
        public void TeamAllocationAndResourceSummary_NonTeamTagDoesNotDuplicateCost()
        {
            string suffix = Guid.NewGuid().ToString("N")[..8];
            var account = _accountResourceService.RegisterCloudAccount($"TAG-ACC-{suffix}", $"Tag Account {suffix}", "AWS");
            _createdAccountIds.Add(account.AccountId);
            var team = _accountResourceService.RegisterTeam($"TagTeam-{suffix}", "Tag Owner", "tag@finops.com");
            _createdTeamIds.Add(team.TeamId);
            var resource = _accountResourceService.RegisterResource(
                account.AccountId, $"tagged-res-{suffix}", $"Tagged Resource {suffix}", "Compute VM", "ap-south-1");
            _createdResourceIds.Add(resource.ResourceId);

            var teamTag = _accountResourceService.TagResource(resource.ResourceId, "team", team.TeamName);
            _createdTagIds.Add(teamTag.TagId);
            var metadataTag = _accountResourceService.TagResource(resource.ResourceId, "env", $"Production-{suffix}");
            _createdTagIds.Add(metadataTag.TagId);

            DateTime usageDate = new DateTime(2099, 12, 10);
            _costService.AddDailyCostRecord(resource.ResourceId, usageDate, 375.00m, 60.00m);

            List<TeamMonthlyCostReport> allocation = _costService.GetTeamCostAllocations("2099-12");
            Assert.That(allocation, Has.Count.EqualTo(1));
            Assert.That(allocation[0].TeamName, Is.EqualTo(team.TeamName));
            Assert.That(allocation[0].MonthToDateCost, Is.EqualTo(375.00m));

            List<TeamMonthlyCostReport> reportR1 = _reportService.GetMonthToDateCostPerTeam("2099-12");
            Assert.That(reportR1, Has.Count.EqualTo(1));
            Assert.That(reportR1[0].TeamName, Is.EqualTo(team.TeamName));
            Assert.That(reportR1[0].MonthToDateCost, Is.EqualTo(375.00m));

            using SqlConnection conn = DbConnectionUtil.GetConnection();
            using var cmd = new SqlCommand(@"
                SELECT COUNT(*), MAX(team_name), MAX(total_cost)
                FROM dbo.vw_ResourceCostSummary
                WHERE resource_id = @resourceId;", conn);
            cmd.Parameters.AddWithValue("@resourceId", resource.ResourceId);
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                Assert.That(reader.Read(), Is.True);
                Assert.That(reader.GetInt32(0), Is.EqualTo(1));
                Assert.That(reader.GetString(1), Is.EqualTo(team.TeamName));
                Assert.That(reader.GetDecimal(2), Is.EqualTo(375.00m));
            }
            Assert.That(_accountResourceService.GetAllocatedTeamForResource(resource.ResourceId), Is.EqualTo(team.TeamName));
        }

        [Test]
        public void TC06_ReportR2AndR3_TopExpensiveResourcesAndSavingsSummary_ReturnExpectedResults()
        {
            List<ExpensiveResourceReport> topResources = _reportService.GetTopTenExpensiveResources();
            SavingsSummaryReport savings = _reportService.GetSavingsIdentifiedVsRealised();

            Assert.That(topResources.Count, Is.GreaterThan(0));
            Assert.That(topResources.Count, Is.LessThanOrEqualTo(10));
            for (int i = 1; i < topResources.Count; i++)
            {
                Assert.That(topResources[i - 1].TotalCost, Is.GreaterThanOrEqualTo(topResources[i].TotalCost));
            }

            Assert.That(savings.TotalRecommendations, Is.GreaterThanOrEqualTo(5));
            Assert.That(savings.SavingsIdentified, Is.GreaterThanOrEqualTo(savings.SavingsRealised));
        }

        [Test]
        public void TC07_NonExistentIds_ThrowsEntityNotFoundException()
        {
            const int missingId = 999999;

            Assert.Throws<EntityNotFoundException>(() =>
                _accountResourceService.RegisterResource(missingId, "code", "name", "VM", "ap-south-1"));

            Assert.Throws<EntityNotFoundException>(() =>
                _costService.AddDailyCostRecord(missingId, DateTime.Today, 50.00m, 40.00m));

            Assert.Throws<EntityNotFoundException>(() =>
                _budgetService.DefineTeamBudget(missingId, "2026-12", 500.00m, 80.00m));

            Assert.Throws<EntityNotFoundException>(() =>
                _recommendationService.AcceptRecommendation(missingId));
        }

        [Test]
        public void DemoScenarios_A1AndA2_EndToEndVerification()
        {
            string suffix = Guid.NewGuid().ToString("N")[..8];
            var acc = _accountResourceService.RegisterCloudAccount($"DEMO-ACC-{suffix}", $"Demo Account {suffix}", "AWS");
            _createdAccountIds.Add(acc.AccountId);

            var team = _accountResourceService.RegisterTeam($"DemoTeam-{suffix}", "Demo Owner", "demo@finops.com");
            _createdTeamIds.Add(team.TeamId);

            var taggedRes = _accountResourceService.RegisterResource(acc.AccountId, $"demo-tag-{suffix}", "Tagged App VM", "Compute VM", "ap-south-1");
            var untaggedRes = _accountResourceService.RegisterResource(acc.AccountId, $"demo-untag-{suffix}", "Orphan GPU VM", "GPU Compute", "ap-south-1");
            _createdResourceIds.Add(taggedRes.ResourceId);
            _createdResourceIds.Add(untaggedRes.ResourceId);

            var tag = _accountResourceService.TagResource(taggedRes.ResourceId, "team", team.TeamName);
            _createdTagIds.Add(tag.TagId);

            // Demo A1: Duplicate cost record rejected & untagged resource allocated to 'Unallocated'
            DateTime d1 = new DateTime(2095, 6, 10);
            _costService.AddDailyCostRecord(taggedRes.ResourceId, d1, 500.00m, 60.00m);
            Assert.Throws<DuplicateCostRecordException>(() =>
                _costService.AddDailyCostRecord(taggedRes.ResourceId, d1, 500.00m, 60.00m));

            _costService.AddDailyCostRecord(untaggedRes.ResourceId, d1, 200.00m, 15.00m);
            var juneAllocation = _costService.GetTeamCostAllocations("2095-06");
            Assert.That(juneAllocation.Any(x => x.TeamName == "Unallocated" && x.MonthToDateCost >= 200.00m), Is.True);

            // Demo A2: Crossing 80% budget raises 1 alert; recommendation accepted then applied
            _budgetService.DefineTeamBudget(team.TeamId, "2095-06", 1000.00m, 80.00m);
            var (_, alert1) = _costService.AddDailyCostRecord(taggedRes.ResourceId, new DateTime(2095, 6, 11), 350.00m, 65.00m); // Total = 850 (85%)
            var (_, alert2) = _costService.AddDailyCostRecord(taggedRes.ResourceId, new DateTime(2095, 6, 12), 50.00m, 65.00m);  // Total = 900 (90%)

            Assert.That(alert1, Is.Not.Null);
            Assert.That(alert2, Is.Null);

            var rec = _recommendationService.CreateRecommendation(untaggedRes.ResourceId, "Stop Idle GPU", "Stop orphan GPU VM", 180.00m);
            Assert.Throws<InvalidRecommendationStateException>(() => _recommendationService.ApplyRecommendation(rec.RecommendationId));

            _recommendationService.AcceptRecommendation(rec.RecommendationId);
            var applied = _recommendationService.ApplyRecommendation(rec.RecommendationId);
            Assert.That(applied.Status, Is.EqualTo("Applied"));
        }
    }
}