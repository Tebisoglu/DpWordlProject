namespace Dto
{
    public record VisitorEntryViewDto
    {
        public Guid Id { get; set; }
        public string EntranceId { get; set; } 
        public string VisitorName { get; set; } 
        public string VisitorEmail { get; set; } 
        public string CompanyName { get; set; } 
        public string TeamCode { get; set; } 
        public bool AcceptedRules { get; set; }
        public DateTime CheckInTimeUtc { get; set; }
    }


    public record VisitorEntryAddDto
    {
        public string EntranceId { get; set; }
        public string VisitorName { get; set; }
        public string VisitorEmail { get; set; } 
        public string CompanyName { get; set; }
        public string TeamCode { get; set; } 
        public bool AcceptedRules { get; set; }
        public DateTime CheckInTimeUtc { get; set; }
    }

    public record VisitorEntryAddViewDto
    {
        public Guid Id { get; set; }
        public DateTime CheckInTimeUtc { get; set; }
    }
}
