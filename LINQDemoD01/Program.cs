namespace LINQDemoD01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*------------------------------------------------------------------*/
            #region Named Object
            //Student std1 = new Student() { Id = 1, Name = "Mohamed" };
            //Console.WriteLine(std1);   // namespace.classname // override tostring
            //// Named Object => Object Has Reference Name
            //Console.WriteLine(std1.Name);
            //std1.Name = "Omar";
            //Console.WriteLine(std1.Name);
            #endregion
            /*------------------------------------------------------------------*/
            #region Anonymous Object
            //// Object Without Reference Name
            //List<Student> students = new List<Student>()
            //{
            //    new Student() { Id = 1, Name = "Mohamed" },
            //    new Student() { Id = 2, Name = "Ahmed" },
            //    new Student() { Id = 3, Name = "Omer" },
            //    new Student() { Id = 4, Name = "Ali" },
            //};

            //foreach (var item in students)
            //{
            //    Console.WriteLine(item);
            //}

            //new Student(); // Object On the Fly
            #endregion
            /*------------------------------------------------------------------*/
            #region Anonymous Funtion (Delegate)
            ////(int x, int y) => { return x + y; };
            //// input param 2
            //// return int
            //Func<int, int, int> func = (int x, int y) => { return x + y; };

            ///// Delegates
            ///// 3
            ///// 1- Predicate
            ///// 2- Action
            ///// 3- Func

            ///// 1- Predicate => Return Type bool and take only one Param
            //Predicate<Student> predicate = std => std != null;

            ///// 2- Action => Return void and Take from 0 To 16
            //Action action1 = () => Console.WriteLine("Hello");
            //Action<int> action2 = x => Console.WriteLine(x);
            //Action<int, string> action3 = (x, y) => Console.WriteLine(x);

            ///// Invoke
            //action3(1, "Mohamed");
            //action3?.Invoke(1, "Mohamed");

            ///// 3- Func => return type generic (Except Void) and take from 0 to 16 input param

            //Func<int> func1 = () => { return 1; };
            //Func<int, string> func2 = (x) => { return "string"; };
            #endregion
            /*------------------------------------------------------------------*/
            #region Anonymous Type
            ////// var => LINQ
            ////int x;
            ////x = 20;

            ////var z = 10;
            ////z = 1.1;

            ////var y;

            //{
            //    sSN = 1,
            //    fullName = "Mohamed Ali"
            //}

            //var w = new { SSN = 1, FullName = "Mohamed Ali" };
            //Console.WriteLine(w);
            //Console.WriteLine(w.GetType());

            //w.FullName = "Test";
            //// ReadOnly
            //// Return Data 
            #endregion
            /*------------------------------------------------------------------*/
            #region Collections
            ///// Base For All Collections
            ///// 1- ICollection
            ///// 2- IEnumerable

            ///// Class A
            ///// Class A FN1, FN2
            ///// Class B : A
            ///// Class B FN3

            ///// A a = new B(); True
            ///// B b = new A(); False

            //List<int> list = new List<int>();
            //IEnumerable<int> ints = new List<int>();
            ////IEnumerable<int> ints2 = new IEnumerable<int>(); XXXXXXXXXXXXXXXXX Interface
            #endregion
            /*------------------------------------------------------------------*/
            #region Before LINQ
            //List<int> ints = new List<int>() { 1, 2, 3, 4, 5, 6 };
            //List<int> evenNum = new List<int>();

            //foreach (var item in ints)
            //{
            //    if (item % 2 == 0)
            //    {
            //        evenNum.Add(item);
            //    }
            //}

            //foreach (var item in evenNum)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            /*------------------------------------------------------------------*/
            #region LINQ
            // Features Added on Collections
            // 40 Additional Methods (Extention Methods) System.linq
            // "LINQ stands for Language Integrated Query, a Microsoft .NET Framework
            // that provides a standardized way to query data from various data sources using
            // a common syntax within programming languages like C#"
            #endregion
            /*------------------------------------------------------------------*/
            #region Extention Method
            //string str = "Hello World From ITI";
            //int count = Helper.GetWordCount(str);
            //Console.WriteLine(count);

            //int count2 = str.GetWordCountEx();
            //int count3 = ExtentionMethod.GetWordCountEx(str);
            //Console.WriteLine(count2);
            #endregion
            /*------------------------------------------------------------------*/
            #region How to Write LINQ
            // 1- Query Syntax [Limited = 12/40 Method]
            // 2- Method Syntax [Fluent API] [Fluent Syntax] [40]
            #endregion
            /*------------------------------------------------------------------*/
            #region Repository
            var emps = Repository.GetEmployees();
            var depts = Repository.GetDepartments();

            //foreach (var item in emps)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            /*------------------------------------------------------------------*/
            #region Query Syntax
            //// Select * from employee where age > 30

            //var q1 = from emp in emps
            //         where emp.Age > 30
            //         select emp;

            //var q2 = from emp in emps
            //         select emp;

            //var q3 = from emp in emps
            //         where emp.DeptId == 1
            //         select emp;

            //var q4 = from emp in emps
            //         where emp.DeptId == 1 && emp.Age > 25
            //         select emp;

            //var q5 = from emp in emps
            //         where emp.DeptId == 1
            //         orderby emp.Age 
            //         select emp;

            //var q6 = from emp in emps
            //         where emp.DeptId == 1
            //         orderby emp.Age descending
            //         select emp;

            //// Where Always Return IEnumerable<TSource>
            ////Console.WriteLine(q6); XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX

            //foreach (var item in q6)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            /*------------------------------------------------------------------*/
            #region Fluent API [Fluent Syntax] Method Syntax, Lambda Exp => Function Chaining (fn().fn().fn())
            //// namespace System.Linq
            //// public static class Enumerable => Class that Contain All LINQ Methods
            //// public static IEnumerable<TSource> Where<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate);
            //// Select * from employee where age > 30
            //var q1 = emps.Where(e => e.Age > 25);
            //var q2 = Enumerable.Where(emps, e => e.Age > 25);
            //IEnumerable<Employee> q3 = emps.Where(e => e.Age > 25);
            //List<Employee> q4 = emps.Where(e => e.Age > 25) as List<Employee>;
            //List<Employee> q5 = emps.Where(e => e.Age > 25).ToList();
            //Console.WriteLine("-------------------------------------------------");

            //var q6 = emps // 10
            //    .Where(e => e.Age > 25) // 6
            //    .Where(e => e.DeptId == 1); // 2

            //var q7 = emps.Where(e => e.Age > 25 && e.DeptId == 1);

            //var q8 = emps
            //    .Where(e => e.Age > 25)
            //    .OrderByDescending(e => e.Age);

            //var q9 = emps
            //    .Where(e => e.Age > 25)
            //    .OrderBy(e => e.Age);

            //var q10 = emps
            //    .Where(e => e.Age > 25) // 5
            //    .OrderBy(e => e.Age)
            //    .OrderBy(e => e.Name); // XXXXXXXXXXXXXXXXXXXXXXXXX

            //var q11 = emps
            //    .Where(e => e.Age > 25) // 5
            //    .OrderBy(e => e.Age) //2 
            //    .ThenBy(e => e.Name);

            //var q12 = (from emp in emps
            //           select emp).Where(e => e.Age > 25);

            //foreach (var item in q12)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            /*------------------------------------------------------------------*/
            #region Single Object => These Operators return a single element from a sequence
            // First
            // FirstOrDefault
            // Last
            // LastOrDefault
            // Single
            // SingleOrDefault
            // ElementAt
            // ElementAtOrDefault
            // Find => Later In EF

                #region First & FirstOrDefault
                //Employee q1_1 = emps.First();

                //var q1 = emps.First();
                //var q2 = emps.First(e => e.DeptId == 2);

                //var q3 = emps.FirstOrDefault();
                //var q4 = emps.FirstOrDefault(e => e.DeptId == 2);

                ///// First 
                ///// If No Input return 1st Elment in the List
                ///// If Found Element return Element
                ///// If Not Found => System.InvalidOperationException: Sequence contains no matching element
                //var q5 = emps.First(e => e.Salary > 100000);


                /// FirstOrDefault 
                /// If No Input return 1st Elment in the List
                /// If Found Element return Element
                /// If Not Found => return null and No Erorrs
                //var q6 = emps.FirstOrDefault(e => e.Salary > 100000);
                //if (q6 != null)
                //{
                //    Console.WriteLine(q6);
                //}
                //else
                //{
                //    Console.WriteLine("Not Found");
                //}
                #endregion

                #region Last & LastOrDefault
                //var q1 = emps.Last();
                //var q2 = emps.Last(e => e.DeptId == 1);

                //Console.WriteLine(q1);
                //Console.WriteLine(q2);
                //var q3 = emps.LastOrDefault();
                //var q4 = emps.LastOrDefault(e => e.DeptId == 1);

                ///// Last 
                ///// If No Input return last Elment in the List
                ///// If Found Element return Element
                ///// If Not Found => System.InvalidOperationException: Sequence contains no matching element
                //var q5 = emps.Last(e => e.Salary > 100000);


                /// LastOrDefault 
                /// If No Input return last Elment in the List
                /// If Found Element return Element
                /// If Not Found => return null and No Erorrs
                //var q6 = emps.LastOrDefault(e => e.Salary > 100000);
                //if (q6 != null)
                //{
                //    Console.WriteLine(q6);
                //}
                //else
                //{
                //    Console.WriteLine("Not Found");
                //}
                #endregion

                #region Single & SingleOrDefault
                //var q1 = emps.Single(x => x.Id == 1);
                //var q2 = emps.Single(x => x.Id == 100);
                //var q3 = emps.Single(x => x.DeptId == 1);
                //Console.WriteLine(q3);

                /// Single
                /// Found 1 Element retrn Element
                /// Not Found Any Match
                /// System.InvalidOperationException: Sequence contains no matching element
                /// Found More Than One
                /// System.InvalidOperationException: Sequence contains more than one matching element

                //var q4 = emps.SingleOrDefault(x => x.Id == 1);
                //var q5 = emps.SingleOrDefault(x => x.Id == 100);
                //var q6 = emps.SingleOrDefault(x => x.DeptId == 1);
                //Console.WriteLine(q6);

                /// SingleOrDefault
                /// Found 1 Element retrn Element
                /// Not Found Any Match
                /// Null
                /// Found More Than One
                /// System.InvalidOperationException: Sequence contains more than one matching element
                #endregion

                #region ElementAt & ElementAtOrDefualt
                //var q1 = emps.ElementAt(1);
                //var q2 = emps.ElementAtOrDefault(1);
                //Console.WriteLine(q2);

                /// Element
                /// If Index in the range return element
                /// If Index > Range
                /// System.ArgumentOutOfRangeException: Index was out of range.
                /// Must be non-negative and less than the size of the collection.
                //var q3 = emps.ElementAt(100);

                /// ElementAtOrDefault
                /// If Index in the range return element
                /// If Index > Range
                /// Return Null And No Errors
                //var q4 = emps.ElementAtOrDefault(100);
                //Console.WriteLine(q4);
                #endregion

            #endregion
            /*------------------------------------------------------------------*/
        }
    }
}
