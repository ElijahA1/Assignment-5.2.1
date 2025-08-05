namespace Assignment_5._2._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(lastWordLength("fly me to the moon   "));
        }
        static int lastWordLength(string s) 
        {
            s = s.Trim();
            int count = 0;
            foreach (char c in s) 
            {
                count++;
                if (c == ' ') { count = 0; }
            }
            return count;
        }
    }
}
