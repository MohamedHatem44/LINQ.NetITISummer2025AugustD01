namespace BeforeLINQ
{
    public static class HelperV01
    {
        /*------------------------------------------------------------------*/
        //public List<Employee> GetEmployeesWithNameStartWith(string val)
        public static IEnumerable<Employee> GetEmployeesWithNameStartWith(string val)
        {
            // External Dep
            List<Employee> employees = Repository.GetEmployees();
            List<Employee> result = new List<Employee>();

            foreach (var item in employees)
            {
                if (item.Name.ToLower().StartsWith(val.ToLower()))
                {
                    result.Add(item);
                }
            }
            return result;
        }
        /*------------------------------------------------------------------*/
        public static IEnumerable<Employee> GetEmployeesWithNameEndWith(string val)
        {
            List<Employee> employees = Repository.GetEmployees();
            List<Employee> result = new List<Employee>();

            foreach (var item in employees)
            {
                if (item.Name.ToLower().EndsWith(val.ToLower()))
                {
                    result.Add(item);
                }
            }
            return result;
        }
        /*------------------------------------------------------------------*/
        public static IEnumerable<Employee> GetEmployeesWithNameContains(string val)
        {
            List<Employee> employees = Repository.GetEmployees();
            List<Employee> result = new List<Employee>();

            foreach (var item in employees)
            {
                if (item.Name.ToLower().Contains(val.ToLower()))
                {
                    result.Add(item);
                }
            }
            return result;
        }
        /*------------------------------------------------------------------*/
    }
}
