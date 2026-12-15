using CloudFinOpsCostOptimiser.Entity;
using CloudFinOpsCostOptimiser.Exceptions;
using CloudFinOpsCostOptimiser.Services;
using CloudFinOpsCostOptimiser.Util;
using Microsoft.Data.SqlClient;
using NUnit.Framework;

namespace CloudFinOpsCostOptimiser.Tests
{
    [TestFixture]
    public class RecommendationLifecycleTests
    {
        private IAccountResourceService _accountResourceService = null!;
        private ICostService _costService = null!;
        private IRecommendationService _recommendationService = null!;

        private readonly List<int> _createdResourceIds = new();
        private readonly List<int> _createdAccountIds = new();

        [SetUp]
        public void SetUp()
        {
            _accountResourceService = new AccountResourceServiceImpl();
            _costService = new CostServiceImpl();
            _recommendationService = new RecommendationServiceImpl();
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
            foreach (int accId in _createdAccountIds)
            {
                using var cmd = new SqlCommand("DELETE FROM dbo.CloudAccounts WHERE account_id = @id;", conn);
                cmd.Parameters.AddWithValue("@id", accId);
                cmd.ExecuteNonQuery();
            }

            _createdResourceIds.Clear();
            _createdAccountIds.Clear();
        }

        private Resource CreateTestResource()
        {
            string suffix = Guid.NewGuid().ToString("N")[..8];
            var acc = _accountResourceService.RegisterCloudAccount($"REC-ACC-{suffix}", $"Rec Account {suffix}", "GCP");
            _createdAccountIds.Add(acc.AccountId);

            var res = _accountResourceService.RegisterResource(acc.AccountId, $"rec-res-{suffix}", $"Idle VM {suffix}", "Compute VM", "asia-south1");
            _createdResourceIds.Add(res.ResourceId);
            return res;
        }

        [Test]
        public void TC04_ApplyRecommendation_WhenAccepted_TransitionsToAppliedAndOptimisesResource()
        {
            Resource res = CreateTestResource();
            Recommendation rec = _recommendationService.CreateRecommendation(res.ResourceId, "Rightsize VM", "Downsize idle instance", 120.00m);

            _recommendationService.AcceptRecommendation(rec.RecommendationId);
            Recommendation applied = _recommendationService.ApplyRecommendation(rec.RecommendationId);

            Resource updatedRes = _accountResourceService.GetAllResources().First(r => r.ResourceId == res.ResourceId);

            Assert.That(applied.Status, Is.EqualTo("Applied"));
            Assert.That(updatedRes.Status, Is.EqualTo("Optimised"));
        }

        [Test]
        public void TC04_ApplyRecommendation_WhenOpen_ThrowsInvalidRecommendationStateException()
        {
            Resource res = CreateTestResource();
            Recommendation rec = _recommendationService.CreateRecommendation(res.ResourceId, "Rightsize VM", "Downsize idle instance", 90.00m);

            Assert.Throws<InvalidRecommendationStateException>(() =>
                _recommendationService.ApplyRecommendation(rec.RecommendationId));
        }

        [Test]
        public void TC04_ApplyRecommendation_WhenRejected_ThrowsInvalidRecommendationStateException()
        {
            Resource res = CreateTestResource();
            Recommendation rec = _recommendationService.CreateRecommendation(res.ResourceId, "Rightsize VM", "Downsize idle instance", 90.00m);
            _recommendationService.RejectRecommendation(rec.RecommendationId);

            Assert.Throws<InvalidRecommendationStateException>(() =>
                _recommendationService.ApplyRecommendation(rec.RecommendationId));
        }

        [Test]
        public void TC05_RecommendationLifecycle_OpenToAcceptedToAppliedAndRejected_Succeeds()
        {
            Resource res = CreateTestResource();
            Recommendation r1 = _recommendationService.CreateRecommendation(res.ResourceId, "Type A", "Desc A", 50.00m);
            Recommendation r2 = _recommendationService.CreateRecommendation(res.ResourceId, "Type B", "Desc B", 75.00m);

            Assert.That(r1.Status, Is.EqualTo("Open"));

            r1 = _recommendationService.AcceptRecommendation(r1.RecommendationId);
            Assert.That(r1.Status, Is.EqualTo("Accepted"));

            r1 = _recommendationService.ApplyRecommendation(r1.RecommendationId);
            Assert.That(r1.Status, Is.EqualTo("Applied"));

            r2 = _recommendationService.RejectRecommendation(r2.RecommendationId);
            Assert.That(r2.Status, Is.EqualTo("Rejected"));
        }

        [Test]
        public void FR5_GenerateLowUtilisationRecommendations_CreatesRecommendationForLowUtilResource()
        {
            Resource res = CreateTestResource();
            _costService.AddDailyCostRecord(res.ResourceId, new DateTime(2096, 8, 1), 60.00m, 10.00m);

            List<Recommendation> generated = _recommendationService.GenerateLowUtilisationRecommendations(30.00m);

            Assert.That(generated.Any(r => r.ResourceId == res.ResourceId && r.Status == "Open"), Is.True);
        }
    }
}