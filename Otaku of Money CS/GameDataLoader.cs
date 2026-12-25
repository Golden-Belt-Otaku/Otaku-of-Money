using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace OtakuOfMoney
{
    /// <summary>
    /// Asks the host for the text files of a game: the cash machine names and the
    /// questions for Cash Machine #3, #6 and #9.
    /// </summary>
    internal static class GameDataLoader
    {
        private const string TextFilter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";

        /// <summary>Returns the loaded game data, or null if the host cancelled or a file was not usable.</summary>
        public static GameData Prompt(IWin32Window owner)
        {
            try
            {
                if (!ConfirmOneScreen(owner)) return null;
                return PromptCore(owner);
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException ||
                                          error is InvalidDataException)
            {
                MessageBox.Show(owner, error.Message, "Load Game Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
        }

        /// <summary>
        /// The host's windows show answers and amounts the audience must not see. With one screen (or a
        /// projector that duplicates the host's screen) they are in front of the room: the host is told
        /// before any game data is opened. Returns false when the host does not want to go on.
        /// </summary>
        private static bool ConfirmOneScreen(IWin32Window owner)
        {
            if (Game.HasPlayerScreen) return true;

            DialogResult answer = MessageBox.Show(owner,
                "Windows has only one screen, so the Game Viewing Screen cannot go on a projector of its own.\n\n" +
                "If a projector shows this screen, the audience sees the host windows: the correct answers " +
                "and the amounts in the cash machines.\n\n" +
                "With a projector connected, set Windows to Extend, not Duplicate (Windows key + P), " +
                "and load the game data again.\n\n" +
                "Go on with one screen?",
                "Only One Screen", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            return answer == DialogResult.Yes;
        }

        private static GameData PromptCore(IWin32Window owner)
        {
            string namesFile = AskForFile(owner, "Cash Machine Names", "Cash Machines.txt", DefaultFolder());
            if (namesFile == null) return null;

            int namesIgnored;
            string[] names = GameDataFiles.LoadMachineNames(namesFile, out namesIgnored);
            string folder = Path.GetDirectoryName(namesFile);

            // First round: question files sitting next to the names file are picked up by themselves.
            // The host can answer No to choose every question file by hand instead.
            bool findQuestionFiles = true;
            while (true)
            {
                var data = new GameData(names, namesFile);
                var summary = new StringBuilder();
                summary.AppendLine("Cash machine names: " + Path.GetFileName(namesFile));
                AppendNameWarnings(summary, names, namesIgnored);

                foreach (int turn in GameDataFiles.QuestionTurns)
                {
                    summary.AppendLine();
                    QuestionCard question = LoadQuestionForTurn(owner, turn, names, folder, findQuestionFiles);
                    if (question == null)
                    {
                        summary.AppendLine("Cash Machine #" + turn + ": no question file. The host asks the question and judges the answer.");
                        continue;
                    }

                    data.SetQuestion(question);
                    summary.AppendLine("Cash Machine #" + turn + " (" + Path.GetFileName(question.SourceFile) + "):");
                    bool oneScreen = !Game.HasPlayerScreen;   // this window may be in front of the audience

                    if (!oneScreen) summary.AppendLine("    " + question.Text);
                    if (question.HasAnswerKey && !oneScreen)
                    {
                        summary.AppendLine("    Correct machines: " +
                            string.Join(", ", question.CorrectMachineNumbers.Select(n => n + ". " + names[n - 1])));
                    }
                    else if (question.HasAnswerKey)
                    {
                        int correct = question.CorrectMachineNumbers.Count();
                        summary.AppendLine("    Question and answers read: " + correct +
                                           (correct == 1 ? " correct machine" : " correct machines") +
                                           " (not shown, because the audience may see this screen).");
                    }
                    else
                    {
                        summary.AppendLine("    No answers listed. The host judges the answer.");
                    }
                    if (question.UnmatchedAnswers.Count > 0 && oneScreen)
                    {
                        // a misspelt answer is still an answer
                        summary.AppendLine("    WARNING - " + question.UnmatchedAnswers.Count +
                            " answer line(s) are not a cash machine name or number. Open the file to find them.");
                    }
                    else if (question.UnmatchedAnswers.Count > 0)
                    {
                        summary.AppendLine("    WARNING - not a cash machine name or number: " +
                            string.Join(", ", question.UnmatchedAnswers));
                    }
                }

                summary.AppendLine();
                summary.AppendLine("Yes = use this game data.");
                summary.AppendLine("No = choose the three question files myself.");
                summary.Append("Cancel = load nothing.");

                DialogResult answer = MessageBox.Show(owner, summary.ToString(), "Load Game Data",
                                                      MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information);
                if (answer == DialogResult.Yes) return data;
                if (answer != DialogResult.No) return null;

                findQuestionFiles = false;
            }
        }

        /// <summary>
        /// Gets the question of one turn. A file that cannot be used is reported and the host is asked
        /// for another one; Cancel in the file dialog means the host asks and judges the question.
        /// </summary>
        private static QuestionCard LoadQuestionForTurn(IWin32Window owner, int turn, string[] names,
                                                        string folder, bool findQuestionFile)
        {
            string questionFile = findQuestionFile ? GameDataFiles.FindQuestionFile(folder, turn) : null;

            while (true)
            {
                if (questionFile == null)
                {
                    questionFile = AskForFile(owner,
                                              "Question for Cash Machine #" + turn + "  (Cancel = the host asks and judges it)",
                                              "Cash Machine " + turn + " Question.txt",
                                              folder);
                    if (questionFile == null) return null;
                }

                try
                {
                    return GameDataFiles.LoadQuestion(questionFile, turn, names);
                }
                catch (Exception error) when (error is IOException || error is UnauthorizedAccessException ||
                                              error is InvalidDataException)
                {
                    MessageBox.Show(owner,
                        "The question file for Cash Machine #" + turn + " cannot be used.\n\n" + error.Message +
                        "\n\nChoose another file, or press Cancel in the next window to ask and judge the question yourself.",
                        "Load Game Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    questionFile = null;
                }
            }
        }

        private static void AppendNameWarnings(StringBuilder summary, string[] names, int namesIgnored)
        {
            if (namesIgnored > 0)
            {
                summary.AppendLine("    WARNING - the file has " + namesIgnored + " more name(s) than the " +
                                   GameSession.MachineCount + " cash machines; the extra names are not used.");
            }

            string[] duplicates = names.GroupBy(name => name, StringComparer.OrdinalIgnoreCase)
                                       .Where(group => group.Count() > 1)
                                       .Select(group => group.Key)
                                       .ToArray();
            if (duplicates.Length > 0)
            {
                summary.AppendLine("    WARNING - on more than one cash machine: " + string.Join(", ", duplicates));
            }
        }

        private static string AskForFile(IWin32Window owner, string title, string fileName, string folder)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = title;
                dialog.Filter = TextFilter;
                dialog.FileName = fileName;
                dialog.CheckFileExists = true;
                if (!string.IsNullOrEmpty(folder) && Directory.Exists(folder))
                {
                    dialog.InitialDirectory = folder;
                }

                return dialog.ShowDialog(owner) == DialogResult.OK ? dialog.FileName : null;
            }
        }

        /// <summary>
        /// The folder the file dialog opens in: the "Game Data" folder installed next to the program,
        /// when it exists. An MSIX package is installed where the host cannot change files, so there
        /// the sample files are copied to Documents once and that copy is used.
        /// </summary>
        private static string DefaultFolder()
        {
            string installed = Path.Combine(Application.StartupPath, "Game Data");
            if (!Directory.Exists(installed)) return null;
            if (!AppPackage.IsPackaged) return installed;

            return SamplesInDocuments(installed) ?? installed;
        }

        /// <summary>
        /// Returns Documents\Otaku of Money\Game Data, filled with the sample files the first time.
        /// Later the folder is the host's: files that were changed or deleted there stay that way.
        /// Returns null when the folder cannot be made.
        /// </summary>
        private static string SamplesInDocuments(string installed)
        {
            try
            {
                string documents = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                if (string.IsNullOrEmpty(documents)) return null;

                string folder = Path.Combine(documents, "Otaku of Money", "Game Data");
                if (Directory.Exists(folder)) return folder;

                Directory.CreateDirectory(folder);
                foreach (string sample in Directory.GetFiles(installed, "*.txt"))
                {
                    File.Copy(sample, Path.Combine(folder, Path.GetFileName(sample)));
                }
                return folder;
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                return null;
            }
        }
    }
}
