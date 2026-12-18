namespace EnrollmentFrm
{
    // One line in a list box: shows the text, remembers the subject code.
    internal class SubjectItem
    {
        public string Code { get; }
        public string Text { get; }

        public SubjectItem(string code, string text)
        {
            Code = code;
            Text = text;
        }

        public override string ToString()
        {
            return Text;
        }
    }
}
