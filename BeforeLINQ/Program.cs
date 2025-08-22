namespace BeforeLINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*------------------------------------------------------------------*/
            #region V01
            //Console.WriteLine("Get All Employees With Name Start With mo V01: ");
            //var emp1 = HelperV01.GetEmployeesWithNameStartWith("mo");
            //foreach (var item in emp1)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            /*------------------------------------------------------------------*/
            #region V02
            //var emps = Repository.GetEmployees();
            //Console.WriteLine("Get All Employees With Name Start With mo V02: ");
            //Predicate<Employee> predicate = e => e.Name.ToLower().StartsWith("mo"); // How To Filter

            //var emp1 = HelperV02.FilterByDelegate(emps, predicate);
            //var emp2 = HelperV02.FilterByDelegate(emps, e => e.Name.ToLower().StartsWith("mo"));
            //var emp3 = HelperV02.FilterByDelegate(emps, e => e.Name.ToLower().EndsWith("mo"));
            //var emp4 = HelperV02.FilterByDelegate(emps, e => e.Name.ToLower().Contains("mo"));
            //var emp5 = HelperV02.FilterByDelegate(emps, e => e.Age > 25);
            //foreach (var item in emp2)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            /*------------------------------------------------------------------*/
            #region V03
            //var emps = Repository.GetEmployees();
            //Console.WriteLine("Get All Employees With Name Start With mo V03: ");

            //var emp1 = emps.Filter(/* How To Filter */ e => e.Name.ToLower().StartsWith("mo"));
            //var emp2 = emps.Filter(/* How To Filter */ e => e.Name.ToLower().EndsWith("mo"));
            //var emp3 = emps.Filter(/* How To Filter */ e => e.Name.ToLower().Contains("mo"));
            //foreach (var item in emp1)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            /*------------------------------------------------------------------*/
        }
    }
}
