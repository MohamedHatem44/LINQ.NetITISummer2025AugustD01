namespace BeforeLINQ
{
    public static class HelperV02
    {
        /*------------------------------------------------------------------*/
        public static IEnumerable<Employee> FilterByDelegate(IEnumerable<Employee> employees, Predicate<Employee> predicate)
        {
            // External Dep
            //List<Employee> employees = Repository.GetEmployees();
            List<Employee> result = new List<Employee>();

            foreach (var item in employees)
            {
                if (predicate(item) == true)
                {
                    result.Add(item);
                }
            }
            return result;
        }
        /*------------------------------------------------------------------*/
    }
}
