namespace OOP_3_Inheritance
{
    internal class Person
    {
        public string Name { get; private set; }
        public int Age { get; private set; }

        public Person(string name, int age) 
        {
            SetName(name);
            SetAge(age);
        }
        public void SetName(string name) 
        {
            if (String.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("invalid name");
            }
            else
            {
                Name = name;
            }
        }
        public void SetAge(int age) 
        {
            if(age >= 0) 
            {
                Age = age;
            }
            else
            {
                Console.WriteLine("Age can't be negative");
            }
        }
        public virtual void ShowDetails()
        {
            Console.Write($"Name is: {Name}, Age is: {Age} ");
        }
        ~Person() 
        {
            Console.WriteLine($"Person {Name} destroyed");
        }

    }
}
