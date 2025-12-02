using Dto;
using Entity;

namespace Business
{
    public static class Mapper
    {
        public static VisitorEntryEntity MapVisitoryAddDtoToAddEntity(VisitorEntryAddDto source)
        {
            var target = new VisitorEntryEntity
            {
                Id = Guid.NewGuid(),
                EntranceId = source.EntranceId,
                VisitorName = source.VisitorName,
                VisitorEmail = source.VisitorEmail,
                CompanyName = source.CompanyName,
                TeamCode = source.TeamCode,
                AcceptedRules = source.AcceptedRules,
                CheckInTimeUtc = DateTime.UtcNow // Rule: Every time saved by UTC.
            };

            return target;
        }

        public static VisitorEntryAddViewDto MapVisitorEntryEntityToViewDto(VisitorEntryEntity source)
        {
            var target = new VisitorEntryAddViewDto
            {
                Id = source.Id,
                CheckInTimeUtc = source.CheckInTimeUtc
            };

            return target;
        }
    }

}
