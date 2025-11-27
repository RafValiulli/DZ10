using System;
using System.Collections.Generic;

namespace FileDZ10.Classes
{
    class Event
    {
        public string Title { get; set; }
        public DateTime Date { get; set; }
        public Dictionary<string, int> RequiredPerGroup { get; set; }
        public List<Student> Participants { get; set; } = new List<Student>();

        public Event(string title, DateTime date, Dictionary<string, int> required)
        {
            Title = title;
            Date = date;
            RequiredPerGroup = required;
        }
        public override string ToString()
        {
            var participantsStr = string.Join("; ", Participants);
            return $"{Date:dd.MM.yyyy}; {Title}; {participantsStr}";
        }
    }
}
