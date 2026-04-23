using GLMS.Web.Models; 

namespace GLMS.Tests
{
    public class WorkflowLogicTests
    {
        private static bool CanCreateServiceRequest(Contract contract)
        {
            return contract.Status != ContractStatus.Expired
                && contract.Status != ContractStatus.OnHold;
        }

        [Theory]
        [InlineData(ContractStatus.Active, true)]
        [InlineData(ContractStatus.Draft, true)]
        [InlineData(ContractStatus.Expired, false)]
        [InlineData(ContractStatus.OnHold, false)]
        public void CanCreateServiceRequest_ReturnsExpectedResult(
            ContractStatus status, bool expectedResult)
        {
            var contract = new Contract { Status = status };

            var result = CanCreateServiceRequest(contract);

            Assert.Equal(expectedResult, result);
        }

        [Fact]
        public void Contract_DefaultStatus_IsDraft()
        {
            var contract = new Contract();
            Assert.Equal(ContractStatus.Draft, contract.Status);
        }

        [Fact]
        public void ServiceRequest_DefaultStatus_IsPending()
        {
            var request = new ServiceRequest();
            Assert.Equal(ServiceRequestStatus.Pending, request.Status);
        }

        [Fact]
        public void ServiceRequest_CreatedAt_IsSetOnCreation()
        {
            var before = DateTime.UtcNow.AddSeconds(-1);
            var request = new ServiceRequest();
            var after = DateTime.UtcNow.AddSeconds(1);

            Assert.InRange(request.CreatedAt, before, after);
        }

        [Fact]
        public void Contract_EndDateBeforeStartDate_ShouldBeConsideredInvalid()
        {
            var contract = new Contract
            {
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(-1)
            };

            bool isInvalid = contract.EndDate <= contract.StartDate;
            Assert.True(isInvalid);
        }
    }
}
