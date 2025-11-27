using System;

namespace FileDZ10.Classes
{
    class Person
    {
        public string Name { get; set; }
        public string Hobby { get; set; }
        public string Reaction { get; set; }

        public Person(string name, string hobby, string reaction)
        {
            Name = name;
            Hobby = hobby;
            Reaction = reaction;
        }
        public bool CheckEvent(string eventName)
        {
            if (eventName.ToLower() == Hobby.ToLower())
            {
                Console.WriteLine($"{Name}: {Reaction}");
                return true;
            }
            return false;
        }
    }
}
