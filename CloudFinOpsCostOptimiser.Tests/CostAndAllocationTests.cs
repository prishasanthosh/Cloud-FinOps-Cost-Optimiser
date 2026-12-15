using CloudFinOpsCostOptimiser.Entity;
using CloudFinOpsCostOptimiser.Exceptions;
using CloudFinOpsCostOptimiser.Services;
using CloudFinOpsCostOptimiser.Util;
using Microsoft.Data.SqlClient;
using NUnit.Framework;

namespace CloudFinOpsCostOptimiser.Tests
{
    [TestFixture]
    public class CostAndAllocationTests
    {
        private IAccountResourceService _accountResourceService = null!;
        private ICostService _costService = null!;
        private readonly List<int> _createdResourceIds = new();
        private readonly List<int> _createdAccountIds = new();
        private readonly List<int> _createdTeamIds = new();
        private readonly List<int> _createdTagIds = new();

        [SetUp]
        public void SetUp()
        {
            _accountResourceService = new AccountResourceServiceImpl();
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

        private Resource CreateTestResource()
        {
            string suffix = Guid.NewGuid().ToString("N")[..8];
            var acc = _accountResourceService.RegisterCloudAccount($"TST-ACC-{suffix}", $"Test Account {suffix}", "AWS");
            _createdAccountIds.Add(acc.AccountId);

            var res = _accountResourceService.RegisterResource(acc.AccountId, $"tst-res-{suffix}", $"Test VM {suffix}", "Compute VM", "ap-south-1");
            _createdResourceIds.Add(res.ResourceId);
            return res;
        }

        [Test]
        public void TC01_AddDailyCostRecord_ValidInput_Succeeds()
        {
            Resource res = CreateTestResource();
            DateTime usageDate = new DateTime(2026, 12, 10);

            var (saved, _) = _costService.AddDailyCostRecord(res.ResourceId, usageDate, 145.50m, 64.25m);

            Assert.That(saved.CostId, Is.GreaterThan(0));
            Assert.That(saved.CostAmount, Is.EqualTo(145.50m));
            Assert.That(_costService.GetCostRecordsForResource(res.ResourceId).Count, Is.EqualTo(1));
        }

        [Test]
        public void TC01_AddDailyCostRecord_DuplicateResourceAndDay_ThrowsDuplicateCostRecordException()
        {
            Resource res = CreateTestResource();
            DateTime usageDate = new DateTime(2026, 12, 11);

            _costService.AddDailyCostRecord(res.ResourceId, usageDate, 100.00m, 50.00m);

            Assert.Throws<DuplicateCostRecordException>(() =>
                _costService.AddDailyCostRecord(res.ResourceId, usageDate, 120.00m, 55.00m));
        }

        [Test]
        public void TC02_CostAllocation_UntaggedResource_AllocatesUnderUnallocated()
        {
            Resource untaggedRes = CreateTestResource();
            DateTime usageDate = new DateTime(2099, 1, 15); // Isolated future month for exact assertion

            _costService.AddDailyCostRecord(untaggedRes.ResourceId, usageDate, 250.00m, 40.00m);

            string allocatedTeam = _accountResourceService.GetAllocatedTeamForResource(untaggedRes.ResourceId);
            List<TeamMonthlyCostReport> report = _costService.GetTeamCostAllocations("2099-01");

            Assert.That(allocatedTeam, Is.EqualTo("Unallocated"));
            Assert.That(report.Any(r => r.TeamName == "Unallocated" && r.MonthToDateCost == 250.00m), Is.True);
        }

        [Test]
        public void TC02_TagResource_UnknownTeam_ThrowsTeamAllocationException()
        {
            Resource res = CreateTestResource();

            Assert.Throws<TeamAllocationException>(() =>
                _accountResourceService.TagResource(res.ResourceId, "team", "NonExistentGhostTeam_XYZ"));
        }

        [Test]
        public void TC08_AddDailyCostRecord_InvalidCostOrUtilisation_ThrowsValidationException()
        {
            Resource res = CreateTestResource();

            Assert.Throws<ValidationException>(() =>
                _costService.AddDailyCostRecord(res.ResourceId, DateTime.Today, -10.00m, 50.00m));

            Assert.Throws<ValidationException>(() =>
                _costService.AddDailyCostRecord(res.ResourceId, DateTime.Today, 50.00m, 105.00m));
        }

        [Test]
        public void Optional_ImportCostRecordsFromCsv_ValidFile_ImportsAllRows()
        {
            Resource res = CreateTestResource();
            string tempCsv = Path.Combine(Path.GetTempPath(), $"finops_import_{Guid.NewGuid():N}.csv");

            try
            {
                File.WriteAllLines(tempCsv, new[]
                {
                    "resource_id,usage_date,cost_amount,avg_utilisation",
                    $"{res.ResourceId},2098-05-01,80.00,45.00",
                    $"{res.ResourceId},2098-05-02,90.00,52.00"
                });

                int imported = _costService.ImportCostRecordsFromCsv(tempCsv);

                Assert.That(imported, Is.EqualTo(2));
                Assert.That(_costService.GetCostRecordsForResource(res.ResourceId).Count, Is.EqualTo(2));
            }
            finally
            {
                if (File.Exists(tempCsv)) File.Delete(tempCsv);
            }
        }
    }
}