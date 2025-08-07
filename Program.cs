namespace oop3_part1
{/******************************************************************************

                     Tak3 class

*******************************************************************************/

    using System;




    [Flags] //ده بيخلين  اتعامل  معاهم  على  انهم  bits  = 1byte = 8bit ;
    enum Permissions : byte
    {
        Delete = 1,
        Execute = 2,
        Read = 4,
        Write = 8

    }

    enum Genders
    {
        Male,
        Female
    }

    enum SecurityLevel
    {

        Guest,
        Developer,
        secretary,
        DBA


    }

    class HiringDate
    {
        #region Properties

        public int Day { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        #endregion

        #region Constructor
        public HiringDate(int day, int month, int year)
        {
            Day = day;
            Month = month;
            Year = year;
        }
        #endregion


        #region Method
        public override string ToString()
        {
            return $"{Day:D2}/{Month:D2}/{Year}";
        }

        #endregion

    }



    class Employee
    {
        #region Properties

        public int Id { get; set; }
        public string Name { get; set; }
        public SecurityLevel Security { get; set; }   //من نوع الانم  سكيورتي ليفيل 
        public double Salary { get; set; }
        public HiringDate HireDate { get; set; }
        public Genders Gender { get; set; }
        public Permissions Permission { get; set; }



        #endregion

        #region Constructor

        public Employee(int id, string name, SecurityLevel security, double salary, HiringDate hiredate, Genders gender, Permissions permission)
        {

            Id = id;
            Name = name;
            Security = security;
            Salary = salary;
            HireDate = hiredate;
            Gender = gender;
            Permission = permission;
        }

        #endregion

        #region Method

        public override string ToString()
        {
            return $"id : {Id} \nName : {Name} \nSecurity Level : {Security} \nsalary : {Salary:c} \nHire Date: {HireDate}  \nGender: {Gender} \nPermission : {Permission}\n\n";
        }

        #endregion


    }








    class HelloWorld
    {
        static void Main()
        {
            Console.WriteLine("---------------------------Q1------------------------------");

            int id;
            do
            {
                Console.Write("Enter ID: ");
            } while (!int.TryParse(Console.ReadLine(), out id));



            Console.WriteLine("enter user name ");
            string name = Console.ReadLine();

            bool isParsed;


            SecurityLevel userSecLevel;
            do
            {
                Console.WriteLine("enter user SecurityLevel (guest, Developer, secretary and DBA)");
                isParsed = Enum.TryParse<SecurityLevel>(Console.ReadLine(), true, out userSecLevel);
            }
            while (!isParsed);




            double salary;
            do
            {
                Console.Write("Enter Salary: ");
            } while (!double.TryParse(Console.ReadLine(), out salary)); //طول ما  هو بترو هيشتغل  فلما  يكون بفولس  ويرجع  صفر اعمله نوت  فولس  بحيث  يرجعني  فاللوب  تاني اول ما اكتب  قيمه ترو هيخليها فولس  ويخرجني 



            //   Console.WriteLine("enter user HiringDate ");
            //   int hiringDate=int.Parse(Console.ReadLine());


            //   Console.WriteLine("enter user Gender  ");
            //   Genders Gen = (Genders)Enum.Parse(typeof(Genders), Console.ReadLine(), true);


            //عشان  اليوزر  ما  يدخلش  اي حاجه 
            Genders usergender;
            do
            {
                Console.Write("enter user Gender (Female ,Male): ");
                isParsed = Enum.TryParse<Genders>(Console.ReadLine(), true, out usergender);
            }
            while (!isParsed);

            Permissions per;
            do
            {
                Console.Write("enter user Permission ");
                isParsed = Enum.TryParse<Permissions>(Console.ReadLine(), true, out per);
            }
            while (!isParsed);






            Console.WriteLine("Enter hiring  date \n ");
            int day;
            do
            {
                Console.Write("day :");
            } while (!int.TryParse(Console.ReadLine(), out day));


            int mounth;
            do
            {
                Console.Write("mounth :");
            } while (!int.TryParse(Console.ReadLine(), out mounth));

            int year;
            do
            {
                Console.Write("year :");
            } while (!int.TryParse(Console.ReadLine(), out year));



            Console.WriteLine("\n\n");

            HiringDate hireDate = new HiringDate(day, mounth, year);
            Employee employeeobj = new Employee(id, name, userSecLevel, salary, hireDate, usergender, per);

            Console.WriteLine(employeeobj);

            Console.WriteLine("\n\n");

            Console.WriteLine("---------------------------Q3------------------------------");
            Employee[] EmpArr = new Employee[3];   //كده عملنا اراي  من تلت  عناصر  اوبجيكت من الايمبلوي 

            EmpArr[0] = new Employee(   //ونحط  فكل    عنصر  فيهم     الداتا 
                1,
                "Aya Yahya",
                SecurityLevel.DBA,
                30000,
                new HiringDate(6, 8, 2025),
                Genders.Female,
                // Permission = ((Permissions)15)
                (Permissions)12
            );

            EmpArr[1] = new Employee(
                2,
                "Ahmed Ali",
                SecurityLevel.Guest,
                10000,
                new HiringDate(1, 1, 2024),
                Genders.Male,
                (Permissions)4
            );

            EmpArr[2] = new Employee(
                3,
                "Security Officer",
                SecurityLevel.secretary,
                40000,
                new HiringDate(10, 5, 2023),
                Genders.Male,
                (Permissions)15// Full permissions
            );

            foreach (var emp in EmpArr)
            {
                Console.WriteLine("-----------");
                Console.WriteLine(emp);
            }



        }
    }
}
