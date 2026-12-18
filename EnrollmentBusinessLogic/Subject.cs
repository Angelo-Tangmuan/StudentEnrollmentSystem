namespace EnrollmentBusinessLogic
{
    // One subject. The forms get these from the business layer,
    // so they never need to know how the data is stored.
    public class Subject
    {
        public string Code { get; }
        public string Title { get; }
        public int Units { get; }

        public Subject(string code, string title, int units)
        {
            Code = code;
            Title = title;
            Units = units;
        }
    }
}
