namespace Application.Models.Common
{
    public class CalendarDetailsModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public DateOnly Start { get; set; }
        public DateOnly End { get; set; }
        public string backgroundColor
        {
            get
            {
                return "#1e88e5";
            }
        }
        public bool AllDay
        {
            get
            {
                return true;
            }
        }
        public object extendedProps { get; set; }
    }
}
