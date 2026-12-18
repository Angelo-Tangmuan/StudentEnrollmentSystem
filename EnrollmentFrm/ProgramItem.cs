namespace EnrollmentFrm
{
    // One line in the Program drop-down: shows the full name, remembers the short code.
    internal class ProgramItem
    {
        public string Code { get; }
        public string Name { get; }

        public ProgramItem(string code, string name)
        {
            Code = code;
            Name = name;
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
