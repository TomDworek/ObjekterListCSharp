namespace ObjekterList
{
    class Person
    {
        private string Name { get; set; }
        private int Age { get; set; }
        // Constructor for å initialisere en Person
        internal Person(string name, int age)
        {
            Name = name;
            Age = age;
        }
        public static void AddPeople()
        {
            List<Person> people = new List<Person>();
            Person person1 = new Person("Alice", 25);
            Person person2 = new Person("Bob", 30);
            Person person3 = new Person("Charlie", 28);
            people.Add(person1);
            people.Add(person2);
            people.Add(person3);
            Console.WriteLine("Personer i List:");
            foreach (Person person in people)
            {
                Console.WriteLine($"Navn: {person.Name}, Alder: {person.Age}");
            }
        }
    }

}