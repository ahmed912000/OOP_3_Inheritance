using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_3_Inheritance
{   //1
    internal class Employee
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public Privileges Privilege { get; private set; }
        public char Gender { get; private set; }
        public decimal Salary { get; private set; }
        public HiringDate HiringDate = new HiringDate();
        public Employee(int id, string name, string privilege, int day , int month, int year, char gender, decimal salary)
        {
            SetId(id);
            SetName(name);
            SetPrivilege(privilege);
            SetDate(day,month,year);
            SetGender(gender);
            SetSalary(salary);

        }
        public void SetName(string name)
        {
            Name = name;
        }
        public void SetId(int id)
        {
            Id = id;
        }
        public void SetPrivilege(string p)
        {   if(p.ToUpper() == "SECURITY OFFICER")
            {
                Privilege = Privileges.guest | Privileges.Developer | Privileges.DBA | Privileges.secretary;
            }else if (Enum.TryParse(typeof(Privileges), p, true, out var result))
            {
                Privilege = (Privileges)result;
            }
            else
            {
                Console.WriteLine("Invalid privilege");
            }
        }

        public void SetDate(int day,int month,int year) 
        {

            HiringDate.Day=day;
            HiringDate.Month=month;
            HiringDate.Year=year;

        }
        public void SetGender(char gender)
        {
            char C = char.ToUpper(gender);
            if (C == 'M' || C == 'F')
            {
                Gender = C;
            }
            else
            {
                Console.WriteLine("invalid gender ");
            }
        }
        public void SetSalary(decimal salary)
        {
            if(salary > 0)
            {
                Salary = salary;
            }
            else
            {
                Console.WriteLine("invalid Salary ");
            }
        }
        public override string ToString()
        {
            return String.Format("{0:C}", Salary);
        }


    }
    [Flags]
    public enum Privileges{
        none =0,
        guest =1,
        Developer  =2, 
        secretary = 4,
        DBA =8

    }

}
