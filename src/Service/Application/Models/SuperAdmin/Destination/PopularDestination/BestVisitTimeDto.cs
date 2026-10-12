namespace Application.Models.SuperAdmin.Destination.PopularDestination
{
    public class BestVisitTimeDto
    {
        public Guid Id { get; set; }
        public int Month { get; set; }
        public string? Description { get; set; }
        public Guid PopularDestiationId { get; set; }
    }
}
