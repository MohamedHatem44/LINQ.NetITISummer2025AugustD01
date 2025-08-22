/// Class Static
/// Function Static
/// this

namespace LINQDemoD01
{
    public static class ExtentionMethod
    {
        /*------------------------------------------------------------------*/
        public static int GetWordCountEx(this string word)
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
