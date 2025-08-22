namespace BeforeLINQ
{
    public static class HelperV03
    {
        /*------------------------------------------------------------------*/
        public static IEnumerable<Employee> Filter(this IEnumerable<Employee> employees, Predicate<Employee> predicate)
        {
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
