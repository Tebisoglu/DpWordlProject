using Business;
using Dto;
using Entity;
using Moq;
using Repository;

namespace VisitorEntranceTest
{
    public class VisitorEntryTest
    {
        private readonly Mock<ITeamRepository> _mockTeamRepo;
        private readonly Mock<IVisitorEntryRepository> _mockVisitorEntryRepo;
        private readonly VisitorEntryBus _vistorEntryBus;

        public VisitorEntryTest()
        {
            _mockTeamRepo = new Mock<ITeamRepository>();
            _mockVisitorEntryRepo = new Mock<IVisitorEntryRepository>();

            _mockTeamRepo.Setup(r => r.GetTeamByCode(It.IsAny<string>()))
                .ReturnsAsync(new TeamEntity { Id = 1, Code = "Test" });

            // thhrow exceptin new insert
            _mockVisitorEntryRepo.Setup(r => r.AddVisitorEntryAsync(It.IsAny<VisitorEntryEntity>()))
                .Returns(Task.CompletedTask);

            // 2. business mock relations
            _vistorEntryBus = new VisitorEntryBus( _mockVisitorEntryRepo.Object, _mockTeamRepo.Object);
        }

        [Fact]
        public async Task CheckInVisitorAsync_ShouldSaveEntry_WhenValidDataProvided()
        {
            // Arrange (Hazırlık)
            var validRequest = new VisitorEntryAddDto
            {
                EntranceId = "VALID-GUID-123",
                VisitorName = "Test Visitor",
                AcceptedRules = true, // Kurala uyuyoruz
                TeamCode = "Finance",
                VisitorEmail = "test@example.com",
                CompanyName = "Test Co."
            };

            // Act 
            await _vistorEntryBus.CheckInVisitorAsync(validRequest);

            // Assert (Doğrulama)
            // 1. Metodun başarılı bir şekilde tamamlandığını ve sonuç döndürdüğünü doğrula
            Assert.True(true);

            // 3. Repo Check
            _mockVisitorEntryRepo.Verify(r => r.AddVisitorEntryAsync(It.Is<VisitorEntryEntity>(
                e => e.AcceptedRules == true && e.EntranceId == "VALID-GUID-123"
            )), Times.Once);
        }
    }
}
