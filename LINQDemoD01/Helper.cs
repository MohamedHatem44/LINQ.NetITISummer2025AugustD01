namespace LINQDemoD01
{
    public static class Helper
    {
        /*------------------------------------------------------------------*/
        public static int GetWordCount(string word)
        {
            if (string.IsNullOrEmpty(word) == false)
            {
                var words = word.Split(' ');
                int count = words.Length;
                return count;
            }
            return 0;
        }
        /*------------------------------------------------------------------*/
    }
}
