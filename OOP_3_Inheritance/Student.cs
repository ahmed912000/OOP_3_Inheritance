
namespace OOP_3_Inheritance
{
    internal class Student : Person
    {
        public string Id { get; private set; }
        public string Major { get; private set; }
        public Student(string id,string major, string name, int age ): base(name,age)
        {
            SetId(id);
            SetMajor(major);
        }
        public void SetId(string id)
        {
            if (!String.IsNullOrWhiteSpace(id))
            {
                Id = id;
            }
            else
            {
                Console.WriteLine("invalid Id");
            }
        }
        public void SetMajor(string major) 
        {
            if (!String.IsNullOrWhiteSpace(major))
            {
                Major = major;
            }
            else
            {
                Console.WriteLine("invalid major");
            }
        }
        public void Study()
        {
            Console.WriteLine($"Student {Name} is studying {Major}");
        }
        public override void ShowDetails()
        {
            base.ShowDetails();
            Console.Write($", Id is: {Id}, Studying: {Major}");

        }
        ~Student()
        {
            Console.WriteLine($"Student {Name} destroyed");
        }
    }
}
