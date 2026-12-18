namespace Zeiterfassungssoftware.SharedData.Activities
{
    public abstract class ActivityDto
    {
        public Guid Id { get; set; }
        public string Value { get; set; } = string.Empty;
        public bool Favorite { get; set; }

        public override bool Equals(object? obj)
        {
            if (obj is ActivityDto Other)
            {
                string Value = Normalize(this.Value);
                string OtherValue = Normalize(Other.Value);

                return Value.Equals(OtherValue);
            }

            return false;
        }

        public override int GetHashCode() => Normalize(Value).GetHashCode();
        public override string ToString() => Id.ToString();

        private static string Normalize(string input) => input.ToLower().Trim();
    }

    public class ActivityTitleDto : ActivityDto { }

    public class ActivityDescriptionDto : ActivityDto { }
}