using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace WordleGuesser
{
    static class Guesser
    {
        private const double greenValue = 2;
        private static bool upperCase = AllWords.allWords[0].ToUpper() == AllWords.allWords[0];

        private static List<int> IndexesOf(string word, char c)
        {
            List<int> ret = new List<int>();
            for (int i = 0; i < word.Length; i++)
            {
                if (word[i] == c)
                    ret.Add(i);
            }
            return ret;
        }

        private static int AmountOf(string word, char c)
        {
            int ret = 0;
            foreach (var x in word)
            {
                if (x == c)
                    ret++;
            }
            return ret;
        }

        public static double GetScore(string guess, string answer)
        {
            double score = 0;
            char[] asCharArray = answer.ToCharArray();
            for (int i = 0; i < 5; i++)
            {
                if (guess[i] == answer[i])
                    score += greenValue;
                else 
                {
                    var ind = Array.IndexOf(asCharArray, guess[i]);
                    if (ind != -1)
                    {
                        asCharArray[ind] = '0';
                        score++;
                    }
                }
            }
            return score;
        }

        //[MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public static double AverageInfo(string[] possibleWords, string wordToCheck)
        {
            double sum = 0;

            for (int i = 0; i < possibleWords.Length; i++)
            {
                sum += GetScore(wordToCheck, possibleWords[i]);
            }

            return sum / possibleWords.Length;
        }

        // Guess is the player's guess for the turn, word is the word being checked to see if it matches the condition.
        public static bool MatchesCond(string word, string guess, int[] guessVals)
        {
            for (int i = 0; i < 5; i++)
            {
                switch (guessVals[i])   
                {
                    case 0:
                        if (AmountOf(word, guess[i]) >= AmountOf(guess, guess[i]))
                            return false;   
                        break;
                    case 1:
                        if (!word.Contains(guess[i]))
                        {
                            return false;
                        }
                        if (word[i] == guess[i])
                        {
                            return false;
                        }
                        break;
                    case 2:
                        if (word[i] != guess[i])
                        {
                            return false;   
                        }
                        break;
                }
            }
            return true;
        }

        public static string[] Guess(string[] words, int[] vals)
        {
            var temp = (string[])AllWords.allWords.Clone();
            temp = temp.Where(x => !words.Contains(x)).ToArray();
            string[] possibleWords = AllWords.allWords;

            for (int i = 0; i < words.Length; i++)
            {
                words[i] = upperCase ? words[i].ToUpper() : words[i].ToLower();
            }

            for (int i = 0; i < words.Length; i++)
            {
                possibleWords = possibleWords.Where(x => MatchesCond(x, words[i], new int[5] { vals[i * 5], vals[i * 5 + 1], vals[i * 5 + 2], vals[i * 5 + 3], vals[i * 5 + 4] })).ToArray();
            }
            
            Dictionary<string, double> valuePairs = new Dictionary<string, double>(temp.Length);

            System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
            sw.Start();

            foreach (string word in temp)
                valuePairs.Add(word, AverageInfo(possibleWords, word));

            sw.Stop();
            
            Array.Sort(temp, (x, y) => valuePairs[y].CompareTo(valuePairs[x]));
            for (int i = 0; i < temp.Length; i++)
                temp[i] += ": " + valuePairs[temp[i]].ToString("F3");

            return temp;    
        }
    }
}
