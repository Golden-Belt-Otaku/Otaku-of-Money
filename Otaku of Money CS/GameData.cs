using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace OtakuOfMoney
{
    /// <summary>The otaku question asked on turn 3, 6 or 9, loaded from a text file.</summary>
    public sealed class QuestionCard
    {
        private readonly HashSet<int> correctMachineNumbers = new HashSet<int>();
        private readonly List<string> unmatchedAnswers = new List<string>();

        internal QuestionCard(int turn, string text, string sourceFile)
        {
            Turn = turn;
            Text = text;
            SourceFile = sourceFile;
        }

        /// <summary>The turn the question belongs to: 3, 6 or 9.</summary>
        public int Turn { get; }

        public string Text { get; }

        public string SourceFile { get; }

        /// <summary>Numbers (1 to 20) of the cash machines that are a correct answer.</summary>
        public IEnumerable<int> CorrectMachineNumbers { get { return correctMachineNumbers.OrderBy(n => n); } }

        /// <summary>Answer lines in the file that did not match any cash machine.</summary>
        public IReadOnlyList<string> UnmatchedAnswers { get { return unmatchedAnswers; } }

        /// <summary>False when the file listed no usable answers; the host then judges the answer.</summary>
        public bool HasAnswerKey { get { return correctMachineNumbers.Count > 0; } }

        public bool IsCorrect(int machineNumber)
        {
            return correctMachineNumbers.Contains(machineNumber);
        }

        internal void AddCorrectMachine(int machineNumber)
        {
            correctMachineNumbers.Add(machineNumber);
        }

        internal void AddUnmatchedAnswer(string answer)
        {
            unmatchedAnswers.Add(answer);
        }
    }

    /// <summary>Everything the host loads for a game: the machine names and the three questions.</summary>
    public sealed class GameData
    {
        private readonly Dictionary<int, QuestionCard> questions = new Dictionary<int, QuestionCard>();

        public GameData(string[] machineNames, string machineNamesFile)
        {
            if (machineNames == null) throw new ArgumentNullException(nameof(machineNames));
            if (machineNames.Length != GameSession.MachineCount)
            {
                throw new ArgumentException("Exactly " + GameSession.MachineCount + " cash machine names are needed.");
            }
            MachineNames = machineNames;
            MachineNamesFile = machineNamesFile;
        }

        public string[] MachineNames { get; }

        public string MachineNamesFile { get; }

        /// <summary>The question for turn 3, 6 or 9, or null when no file was loaded for it.</summary>
        public QuestionCard GetQuestion(int turn)
        {
            QuestionCard question;
            return questions.TryGetValue(turn, out question) ? question : null;
        }

        public void SetQuestion(QuestionCard question)
        {
            if (question == null) throw new ArgumentNullException(nameof(question));
            questions[question.Turn] = question;
        }
    }

    /// <summary>Reads the text files of a game.</summary>
    public static class GameDataFiles
    {
        public static readonly int[] QuestionTurns = { 3, 6, 9 };

        /// <summary>
        /// Reads the cash machine names: one name per line, twenty names.
        /// Blank lines are ignored. Extra lines after the twentieth name are ignored.
        /// </summary>
        public static string[] LoadMachineNames(string path)
        {
            int ignored;
            return LoadMachineNames(path, out ignored);
        }

        /// <summary>
        /// Reads the cash machine names and reports how many names after the twentieth were ignored.
        /// Lines that are blank or start with # are not names.
        /// </summary>
        public static string[] LoadMachineNames(string path, out int namesIgnored)
        {
            string[] names = ReadLines(path)
                                 .Select(line => line.Trim())
                                 .Where(line => line.Length > 0 && !line.StartsWith("#", StringComparison.Ordinal))
                                 .ToArray();
            namesIgnored = Math.Max(0, names.Length - GameSession.MachineCount);

            if (names.Length < GameSession.MachineCount)
            {
                throw new InvalidDataException(
                    "The cash machine names file needs " + GameSession.MachineCount +
                    " names (one per line) but only " + names.Length + " were found in:\n" + path);
            }

            return names.Take(GameSession.MachineCount).ToArray();
        }

        /// <summary>
        /// Reads a question file for turn 3, 6 or 9.
        /// <para>Lines that are blank or start with # are ignored. The first remaining line is the
        /// question. Every line after it is a correct answer: a cash machine name (as written in the
        /// names file, upper/lower case does not matter) or a cash machine number from 1 to 20.</para>
        /// <para>A file with a question and no answers is allowed; the host then judges the answer.</para>
        /// </summary>
        public static QuestionCard LoadQuestion(string path, int turn, string[] machineNames)
        {
            List<string> lines = ReadLines(path)
                                     .Select(line => line.Trim())
                                     .Where(line => line.Length > 0 && !IsComment(line))
                                     .ToList();

            if (lines.Count == 0)
            {
                throw new InvalidDataException("The question file is empty:\n" + path);
            }

            string text = StripLabel(lines[0], "Question", "Q");
            if (text.Length == 0)
            {
                throw new InvalidDataException("The question file has no question text:\n" + path);
            }

            var question = new QuestionCard(turn, text, path);

            foreach (string line in lines.Skip(1))
            {
                string answer = StripLabel(line, "Answer", "A");
                if (answer.Length == 0) continue;

                List<int> machineNumbers = FindMachines(answer, machineNames);
                foreach (int machineNumber in machineNumbers)
                {
                    question.AddCorrectMachine(machineNumber);
                }
                if (machineNumbers.Count == 0)
                {
                    question.AddUnmatchedAnswer(answer);
                }
            }

            return question;
        }

        /// <summary>
        /// Looks in a folder for the question file of a turn, using the names
        /// "Cash Machine 3 Question.txt", "Question 3.txt" or "Question3.txt". Returns null if none exists.
        /// </summary>
        public static string FindQuestionFile(string folder, int turn)
        {
            if (string.IsNullOrEmpty(folder)) return null;

            string[] candidates =
            {
                "Cash Machine " + turn + " Question.txt",
                "Question " + turn + ".txt",
                "Question" + turn + ".txt"
            };

            foreach (string candidate in candidates)
            {
                string path = Path.Combine(folder, candidate);
                if (File.Exists(path)) return path;
            }

            return null;
        }

        /// <summary>
        /// Returns the machine numbers (1 to 20) an answer line refers to. A name that is on more than
        /// one machine gives all of those machines. The list is empty when nothing matches.
        /// </summary>
        private static List<int> FindMachines(string answer, string[] machineNames)
        {
            var found = new List<int>();

            // A machine name wins over a number, in case a machine is named something like "86".
            for (int i = 0; i < machineNames.Length; i++)
            {
                if (string.Equals(machineNames[i], answer, StringComparison.OrdinalIgnoreCase))
                {
                    found.Add(i + 1);
                }
            }

            int number;
            if (found.Count == 0 && TryParseMachineNumber(answer, out number) &&
                number >= 1 && number <= machineNames.Length)
            {
                found.Add(number);
            }

            return found;
        }

        /// <summary>Reads "7" or "#7" as a machine number.</summary>
        private static bool TryParseMachineNumber(string text, out int number)
        {
            return int.TryParse(text.TrimStart('#').Trim(), out number);
        }

        /// <summary>A line that starts with # is a note, unless it is a machine number such as "#7".</summary>
        private static bool IsComment(string line)
        {
            int number;
            return line.StartsWith("#", StringComparison.Ordinal) && !TryParseMachineNumber(line, out number);
        }

        /// <summary>
        /// Reads a text file saved as UTF-8 (with or without a byte order mark), as Unicode, or in the
        /// Windows code page of this computer (the "ANSI" choice of Notepad).
        /// </summary>
        private static string[] ReadLines(string path)
        {
            byte[] bytes = File.ReadAllBytes(path);
            string text;

            bool hasByteOrderMark =
                (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF) ||
                (bytes.Length >= 2 && ((bytes[0] == 0xFF && bytes[1] == 0xFE) || (bytes[0] == 0xFE && bytes[1] == 0xFF)));

            if (hasByteOrderMark)
            {
                using (var reader = new StreamReader(new MemoryStream(bytes), Encoding.UTF8, true))
                {
                    text = reader.ReadToEnd();
                }
            }
            else
            {
                try
                {
                    // strict UTF-8: bytes that are not UTF-8 throw instead of turning into "?" marks
                    text = new UTF8Encoding(false, true).GetString(bytes);
                }
                catch (DecoderFallbackException)
                {
                    text = Encoding.Default.GetString(bytes);
                }
            }

            return text.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None);
        }

        /// <summary>Removes an optional "Question:" / "Answer:" style label from the start of a line.</summary>
        private static string StripLabel(string line, params string[] labels)
        {
            foreach (string label in labels)
            {
                string prefix = label + ":";
                if (line.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    return line.Substring(prefix.Length).Trim();
                }
            }
            return line;
        }
    }
}
