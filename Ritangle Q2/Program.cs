namespace Ritangle_Q2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            char[] letters = { 'R', 'I', 'T', 'A', 'N', 'G', 'L', 'E' };
            string[] perm = new string[40320];
            int index = 0;

            for (int a = 0; a < letters.Length; a++)
            {
                for (int b = 0; b < letters.Length; b++)
                {
                    if (b == a) continue;
                    for (int c = 0; c < letters.Length; c++)
                    {
                        if (c == a || c == b) continue;
                        for (int d = 0; d < letters.Length; d++)
                        {
                            if (d == a || d == b || d == c) continue;
                            for (int e = 0; e < letters.Length; e++)
                            {
                                if (e == a || e == b || e == c || e == d) continue;
                                for (int f = 0; f < letters.Length; f++)
                                {
                                    if (f == a || f == b || f == c || f == d || f == e) continue;
                                    for (int g = 0; g < letters.Length; g++)
                                    {
                                        if (g == a || g == b || g == c || g == d || g == e || g == f) continue;
                                        for (int h = 0; h < letters.Length; h++)
                                        {
                                            if (h == a || h == b || h == c || h == d || h == e || h == f || h == g) continue;
                                            perm[index] = "" + letters[a] + letters[b] + letters[c] + letters[d] + letters[e] + letters[f] + letters[g] + letters[h];
                                            index++;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}
