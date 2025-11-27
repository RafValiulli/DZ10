namespace FileDZ10.Classes
{
    class Student
    {
        public string Name { get; set; }
        public string Group { get; set; }
        public int MissedEvents { get; set; }

        public Student(string name, string group)
        {
            Name = name;
            Group = group;
            MissedEvents = 0;
        }
        public override string ToString() => $"{Name} ({Group})";
    }
}
