namespace BlazorApp1.Components
{
    public class Person
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public static int _count;
        public Person(int id, string name, int age)
        {
            _count++;
            Console.WriteLine($"Создан зкземпляр человека #{_count}");
            Id = id;
            Name = name;
            Age = age;

        }
    }
}
