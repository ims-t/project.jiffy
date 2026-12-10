using Zeiterfassungssoftware.SharedData.Users;

namespace Zeiterfassungssoftware.SharedData.Times
{
    public class TimeEntryDto
    {
        private const string TIME_FORMAT = "HH:mm";
        //private const string DURATION_FORMAT = @"h\h\ m\m\i\n\ s\s";
        private const string DATE_FORMAT = "dd MMM yyyy";

        private const string NBSP = "\u00A0";

        public Guid Id { get; set; }
        public DateTime Start { get; set; }
        public DateTime? End { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Justification { get; set; } = string.Empty;
        public DateTime? EditedAt { get; set; }
        public string? EditedBy { get; set; }

        public TimeSpan Time => (End != null ? End - Start : DateTime.Now-Start).Value;
        public TimeSpan RequiredTime { get; set; }
        public TimeSpan Overtime => Time - RequiredTime;


        
        public string GetTimeString()
        {
            return FormatTime(Time);
        }

        public static string FormatTime(TimeSpan time)
        {
            var sign = time < TimeSpan.Zero ? "-" : "";
            var duration = time.Duration();

            if (duration.Hours != 0)
                return duration.ToString($"'{sign}'%h'{NBSP}h{NBSP}'%m'{NBSP}min'");

            if (duration.Minutes != 0)
                return duration.ToString($"'{sign}'%m'{NBSP}min'");

            return duration.ToString($"'{sign}'%s'{NBSP}s'");
        }

        public string GetStartString()
        {
            return Start.ToString(TIME_FORMAT);
        }

        public string GetEndString()
        {
            return End?.ToString(TIME_FORMAT) ?? "?";
        }


        public string GetDateString()
        {
            return Start.ToString(DATE_FORMAT);
        }

        public override bool Equals(object? obj)
        {
            if (obj is TimeEntryDto other)
                return other.Id == this.Id;
            return false;
        }

    }
}
