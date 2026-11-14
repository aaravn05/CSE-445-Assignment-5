using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace PattyPartyServices
{
    /// <summary>
    /// Implementation of the Number2Words service (Service 20).
    ///
    /// Algorithm overview:
    ///   1. Keep only the digits of the input.
    ///   2. Keep the phone prefix readable: a toll-free prefix (1-800, 1-888, ...) or an area code
    ///      stays as digits, and only the rest of the number is converted, like 1-800-FLOWERS.
    ///   3. Run dynamic programming over the remaining digits. Each digit position can be covered by:
    ///        a) a custom easy-to-remember phrase (PATTY, PARTY, CSE445, ASU, ...)   cost 1
    ///        b) a real English word from App_Data/dictionary.txt                     cost 3
    ///        c) a 0 or 1, which has no letters and stays a digit                     cost 1
    ///        d) a single fallback letter for a digit 2-9 that is not in any word     cost 6
    ///      The DP picks the segmentation with the lowest total cost, which favors few, long,
    ///      meaningful words over leftover single letters.
    ///   4. Words are joined with dashes, so 18007288972789 becomes 1-800-PATTY-PARTY.
    ///
    /// Encoding lookups use a hash table keyed by the digit encoding of each word, so the DP runs in
    /// O(n * L) time where n is the number of digits and L is the maximum word length (12).
    /// </summary>
    public class Number2WordsService : INumber2Words
    {
        /// <summary>Letters printed on each phone key, indexed by digit 0-9 (0 and 1 have no letters).</summary>
        private static readonly string[] KeyLetters =
        {
            "", "", "ABC", "DEF", "GHI", "JKL", "MNO", "PQRS", "TUV", "WXYZ"
        };

        /// <summary>
        /// Our own easy-to-remember words and character/digit strings. They win over dictionary words
        /// with the same encoding. Course strings like CSE445 come from the assignment description.
        /// </summary>
        private static readonly string[] CustomPhrases =
        {
            "PATTY", "PARTY", "BURGER", "BURGERS", "BUNS", "FRIES", "SHAKE", "SHAKES",
            "GRILL", "YUM", "YUMMY", "CHEESE", "SMASH", "COMBO",
            "CSE445", "CSE598", "CSE100", "ASU", "SCIDSE"
        };

        /// <summary>Toll-free area codes. A number like 1-800-xxx keeps "1-800-" as digits.</summary>
        private static readonly HashSet<string> TollFreeCodes = new HashSet<string>
        {
            "800", "888", "877", "866", "855", "844", "833"
        };

        // Segmentation costs used by the dynamic programming step (lower is better).
        private const int CostCustomPhrase = 1;
        private const int CostDictionaryWord = 3;
        private const int CostFixedDigit = 1;
        private const int CostFallbackLetter = 6;

        /// <summary>Longest word we try to match, in digits.</summary>
        private const int MaxWordLength = 12;

        /// <summary>Longest input we accept, to keep the service responsive.</summary>
        private const int MaxInputDigits = 20;

        // Lookup tables: digit encoding -> word. Built once and shared by all requests.
        private static readonly object LoadLock = new object();
        private static Dictionary<string, string> _dictionaryIndex;
        private static Dictionary<string, string> _customIndex;

        /// <summary>
        /// Service operation. Converts a digit string into an easy-to-remember vanity string.
        /// </summary>
        /// <param name="number">Digits to convert. Non-digit characters are ignored.</param>
        /// <returns>The vanity string, or a message starting with "Error:".</returns>
        public string Number2Words(string number)
        {
            if (string.IsNullOrWhiteSpace(number))
            {
                return "Error: please enter a number.";
            }

            // Step 1: keep digits only, so "(800) 287-4377" and "800-287-4377" both work.
            string digits = new string(number.Where(char.IsDigit).ToArray());
            if (digits.Length == 0)
            {
                return "Error: the input does not contain any digits.";
            }
            if (digits.Length > MaxInputDigits)
            {
                return "Error: please enter at most " + MaxInputDigits + " digits.";
            }

            EnsureWordListsLoaded();

            // Step 2: split off a phone prefix that should stay numeric.
            string prefix;
            string body;
            SplitPhonePrefix(digits, out prefix, out body);

            // Step 3 and 4: convert the body with dynamic programming and join with the prefix.
            return prefix + ConvertBody(body);
        }

        /// <summary>
        /// Decides which leading digits stay as digits.
        ///   1 + toll-free code (any length 11+):  "1-800-" kept, the rest converted.
        ///   11 digits starting with 1:            "1-AAA-" kept (country code + area code).
        ///   10 digits:                            "AAA-" kept (area code).
        ///   anything else:                        everything converted (e.g. 273445 becomes CSE445).
        /// </summary>
        /// <param name="digits">Digits-only input.</param>
        /// <param name="prefix">Formatted prefix to keep, possibly empty.</param>
        /// <param name="body">Remaining digits that will be converted to words.</param>
        private static void SplitPhonePrefix(string digits, out string prefix, out string body)
        {
            if (digits.Length >= 11 && digits[0] == '1' && TollFreeCodes.Contains(digits.Substring(1, 3)))
            {
                prefix = "1-" + digits.Substring(1, 3) + "-";
                body = digits.Substring(4);
            }
            else if (digits.Length == 11 && digits[0] == '1')
            {
                prefix = "1-" + digits.Substring(1, 3) + "-";
                body = digits.Substring(4);
            }
            else if (digits.Length == 10)
            {
                prefix = digits.Substring(0, 3) + "-";
                body = digits.Substring(3);
            }
            else
            {
                prefix = "";
                body = digits;
            }
        }

        /// <summary>
        /// Dynamic programming segmentation of a digit string into words, digits and letters.
        /// best[i] holds the lowest cost to convert body[0..i). For each position we try every
        /// segment that could end there and keep the cheapest choice, then rebuild the answer
        /// by walking the back pointers from the end.
        /// </summary>
        /// <param name="body">Digits to convert.</param>
        /// <returns>Converted text with words separated by dashes.</returns>
        private static string ConvertBody(string body)
        {
            int n = body.Length;
            int[] best = new int[n + 1];
            int[] previous = new int[n + 1];        // where the last segment started
            string[] segmentText = new string[n + 1];
            bool[] segmentIsWord = new bool[n + 1];  // words get dashes around them

            for (int i = 1; i <= n; i++)
            {
                best[i] = int.MaxValue;
            }
            best[0] = 0;

            for (int start = 0; start < n; start++)
            {
                if (best[start] == int.MaxValue)
                {
                    continue; // position not reachable (cannot happen, kept for safety)
                }

                // Try word segments, longest first, so ties prefer longer words.
                int longest = Math.Min(MaxWordLength, n - start);
                for (int length = longest; length >= 2; length--)
                {
                    string piece = body.Substring(start, length);
                    string word;

                    if (_customIndex.TryGetValue(piece, out word))
                    {
                        Relax(best, previous, segmentText, segmentIsWord, start, length, CostCustomPhrase, word, true);
                    }
                    if (length >= 3 && _dictionaryIndex.TryGetValue(piece, out word))
                    {
                        Relax(best, previous, segmentText, segmentIsWord, start, length, CostDictionaryWord, word, true);
                    }
                }

                // Single-digit segments.
                char digit = body[start];
                if (digit == '0' || digit == '1')
                {
                    // 0 and 1 have no letters on the keypad, so they always remain digits.
                    Relax(best, previous, segmentText, segmentIsWord, start, 1, CostFixedDigit, digit.ToString(), false);
                }
                else
                {
                    // No word covers this digit: translate it to the first letter on its key.
                    string letter = KeyLetters[digit - '0'].Substring(0, 1);
                    Relax(best, previous, segmentText, segmentIsWord, start, 1, CostFallbackLetter, letter, false);
                }
            }

            // Walk back pointers from the end to recover the chosen segments.
            var segments = new List<KeyValuePair<string, bool>>();
            for (int end = n; end > 0; end = previous[end])
            {
                segments.Add(new KeyValuePair<string, bool>(segmentText[end], segmentIsWord[end]));
            }
            segments.Reverse();

            // Join: words are separated by dashes, single digits/letters next to each other are glued.
            var result = new StringBuilder();
            bool lastWasWord = false;
            for (int k = 0; k < segments.Count; k++)
            {
                bool isWord = segments[k].Value;
                if (result.Length > 0 && (isWord || lastWasWord))
                {
                    result.Append('-');
                }
                result.Append(segments[k].Key);
                lastWasWord = isWord;
            }
            return result.ToString();
        }

        /// <summary>
        /// DP relaxation step: if covering body[start..start+length) with this segment gives a lower
        /// total cost than what is stored for position start+length, record it.
        /// </summary>
        private static void Relax(int[] best, int[] previous, string[] segmentText, bool[] segmentIsWord,
                                  int start, int length, int cost, string text, bool isWord)
        {
            int end = start + length;
            int candidate = best[start] + cost;
            if (candidate < best[end])
            {
                best[end] = candidate;
                previous[end] = start;
                segmentText[end] = text;
                segmentIsWord[end] = isWord;
            }
        }

        /// <summary>
        /// Converts a word into the digits you would press on a phone, e.g. "PATTY" becomes "72889".
        /// Digits inside a word (CSE445) are kept as they are.
        /// </summary>
        /// <param name="word">Uppercase word or character/digit string.</param>
        /// <returns>Digit encoding, or null if the word has characters that are not on a keypad.</returns>
        public static string Encode(string word)
        {
            var sb = new StringBuilder(word.Length);
            foreach (char c in word.ToUpperInvariant())
            {
                if (char.IsDigit(c))
                {
                    sb.Append(c);
                    continue;
                }

                int key = -1;
                for (int d = 2; d <= 9; d++)
                {
                    if (KeyLetters[d].IndexOf(c) >= 0)
                    {
                        key = d;
                        break;
                    }
                }
                if (key < 0)
                {
                    return null; // not a keypad character
                }
                sb.Append((char)('0' + key));
            }
            return sb.ToString();
        }

        /// <summary>
        /// Loads the custom phrase list and the dictionary file once (thread safe) and indexes
        /// both by digit encoding. The dictionary file is ordered from most to least common word,
        /// so when two words share an encoding the more common one is kept.
        /// </summary>
        private static void EnsureWordListsLoaded()
        {
            if (_dictionaryIndex != null)
            {
                return;
            }

            lock (LoadLock)
            {
                if (_dictionaryIndex != null)
                {
                    return;
                }

                var custom = new Dictionary<string, string>();
                foreach (string phrase in CustomPhrases)
                {
                    string code = Encode(phrase);
                    if (code != null && !custom.ContainsKey(code))
                    {
                        custom.Add(code, phrase);
                    }
                }

                var dictionary = new Dictionary<string, string>();
                string path = ServiceCommon.DataFile("dictionary.txt");
                if (File.Exists(path))
                {
                    foreach (string line in File.ReadLines(path))
                    {
                        string word = line.Trim().ToUpperInvariant();
                        if (word.Length < 3 || word.Length > MaxWordLength)
                        {
                            continue;
                        }
                        string code = Encode(word);
                        if (code != null && !dictionary.ContainsKey(code))
                        {
                            dictionary.Add(code, word);
                        }
                    }
                }

                _customIndex = custom;
                _dictionaryIndex = dictionary; // assigned last: it is the "loaded" flag
            }
        }
    }
}
