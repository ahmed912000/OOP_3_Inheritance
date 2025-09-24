
namespace OOP_3_Inheritance
{
    internal class GraduateStudent : Student
    {
        public string ThesisTitle { get;private set; }
        public string AdvisorName { get; private set; }

        public GraduateStudent(string thesisTitle, string advisorName,string id,string major,string name, int  age):base(id,major,name,age)
        {
            ThesisTitle = thesisTitle;
            AdvisorName = advisorName;
        }

        public void SetTitle(string title)
        {
            if (!String.IsNullOrWhiteSpace(title))
            {
                ThesisTitle = title;
            }
            else
            {
                Console.WriteLine("invalid title");
            }
        }
        public void SetAdvisorName(string name)
        {
            if (!String.IsNullOrWhiteSpace(name))
            {
                AdvisorName = name;
            }
            else
            {
                Console.WriteLine("invalid advisor name");
            }
        }
        public void DefendThesis()
        {
            Console.WriteLine($"Graduate student {Name} defends thesis {ThesisTitle}, supervised by {AdvisorName}");
        }
        public override void ShowDetails()
        {
            base.ShowDetails();
            Console.Write($", these Title: {ThesisTitle}, supervised by {AdvisorName}");
        }
        ~GraduateStudent()
        {
            Console.WriteLine($"GraduateStudent {Name} destroyed");
        }

    }
}
