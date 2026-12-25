using System;
using System.Collections.Generic;
using System.Linq;

namespace OtakuOfMoney
{
    /// <summary>One of the twenty cash machines on the stage.</summary>
    public sealed class CashMachine
    {
        internal CashMachine(int number, string name, int amount)
        {
            Number = number;
            Name = name;
            Amount = amount;
        }

        /// <summary>Machine number, 1 to 20.</summary>
        public int Number { get; }

        /// <summary>The otaku name shown on the machine.</summary>
        public string Name { get; }

        /// <summary>The secret amount loaded into the machine, in thousands of yen (1 to 20).</summary>
        public int Amount { get; }

        /// <summary>True once the contestant has selected this machine.</summary>
        public bool Used { get; internal set; }

        /// <summary>The turn (1 to 10) on which the machine was played, or null.</summary>
        public int? Turn { get; internal set; }

        /// <summary>What the contestant banked from the machine, in thousands of yen, or null if not finished.</summary>
        public int? Banked { get; internal set; }
    }

    public enum GamePhase
    {
        /// <summary>The contestant has not picked a cash card yet.</summary>
        ChoosingCard,
        /// <summary>Waiting for the contestant to pick a cash machine.</summary>
        ChoosingMachine,
        /// <summary>A cash machine is running.</summary>
        MachineRunning,
        /// <summary>A question turn has no answer key, so the host must say if the answer was correct.</summary>
        HostJudgement,
        /// <summary>After a question turn with cash banked: quit with the cash or go on for the grand prize.</summary>
        GoOnOrQuit,
        /// <summary>The game is finished; see <see cref="GameSession.Outcome"/>.</summary>
        GameOver
    }

    public enum GameOutcome
    {
        InProgress,
        /// <summary>The target was reached: the contestant wins the grand prize.</summary>
        Won,
        /// <summary>Ten machines played without reaching the target.</summary>
        OutOfTurns,
        /// <summary>The remaining machines cannot reach the target any more.</summary>
        TargetUnreachable,
        /// <summary>The contestant quit with the cash from the questions.</summary>
        WalkedAway
    }

    /// <summary>
    /// The rules of The Otaku of Money for one contestant. All yen amounts are in thousands
    /// (a value of 14 means ¥14,000), exactly like the original Visual Basic program.
    /// </summary>
    public sealed class GameSession
    {
        public const int MachineCount = 20;
        public const int TurnCount = 10;

        /// <summary>The turn of the first question.</summary>
        public const int FirstQuestionTurn = 3;

        /// <summary>
        /// At least one correct answer of the first question holds this much or more (thousands of yen).
        /// </summary>
        public const int FirstQuestionMinimumAmount = 10;

        /// <summary>Cash for reaching the target.</summary>
        public const decimal GrandPrize = 100m;

        /// <summary>Cash the contestant keeps no matter what happens.</summary>
        public const decimal ConsolationPrize = 10m;

        /// <summary>The lower cash amount after 0, 1, 2 and 3 correct questions.</summary>
        private static readonly decimal[] CashLadder = { 0m, 12.50m, 25m, 50m };

        private readonly CashMachine[] machines;
        private readonly int?[] bankedByTurn = new int?[TurnCount];
        private readonly int[] cardValues;
        private readonly GameData data;
        private bool noRiskPlayDeclined;

        public GameSession(GameData data, Random random)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            if (random == null) throw new ArgumentNullException(nameof(random));
            this.data = data;

            // Each machine gets a different amount from ¥1,000 to ¥20,000, picked by the computer.
            int[] amounts = Enumerable.Range(1, MachineCount).ToArray();
            Shuffle(amounts, random);
            GuaranteeFirstQuestionAmount(amounts, data.GetQuestion(FirstQuestionTurn), random);
            machines = new CashMachine[MachineCount];
            for (int i = 0; i < MachineCount; i++)
            {
                machines[i] = new CashMachine(i + 1, data.MachineNames[i], amounts[i]);
            }

            // Three cash cards, each ¥50,000 or higher (same ranges as the Visual Basic version).
            cardValues = new[] { random.Next(50, 64), random.Next(50, 76), random.Next(64, 76) };
            Shuffle(cardValues, random);

            Phase = GamePhase.ChoosingCard;
            Outcome = GameOutcome.InProgress;
        }

        /// <summary>
        /// Makes sure that at least one correct answer of the first question (turn 3) holds
        /// ¥10,000 or more, so the question is worth going for. The amounts are shuffled again until
        /// that is true, which keeps every allowed arrangement equally likely.
        /// Nothing is changed when the question has no answer list.
        /// </summary>
        private static void GuaranteeFirstQuestionAmount(int[] amounts, QuestionCard question, Random random)
        {
            if (question == null || !question.HasAnswerKey) return;

            int[] answers = question.CorrectMachineNumbers.Select(number => number - 1).ToArray();
            Func<bool> satisfied = () => answers.Any(index => amounts[index] >= FirstQuestionMinimumAmount);

            for (int attempt = 0; attempt < 1000 && !satisfied(); attempt++)
            {
                Shuffle(amounts, random);
            }

            if (!satisfied())
            {
                // practically never reached: give one answer the amount of a machine that has enough
                int answer = answers[random.Next(answers.Length)];
                int rich = Array.FindIndex(amounts, amount => amount >= FirstQuestionMinimumAmount);
                int swap = amounts[answer];
                amounts[answer] = amounts[rich];
                amounts[rich] = swap;
            }
        }

        private static void Shuffle(int[] values, Random random)
        {
            for (int i = values.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                int swap = values[i];
                values[i] = values[j];
                values[j] = swap;
            }
        }

        public static bool IsQuestionTurn(int turn)
        {
            return turn == 3 || turn == 6 || turn == 9;
        }

        public IReadOnlyList<CashMachine> Machines { get { return machines; } }

        public GamePhase Phase { get; private set; }

        public GameOutcome Outcome { get; private set; }

        /// <summary>The target on the chosen cash card, in thousands of yen (0 until a card is chosen).</summary>
        public int Target { get; private set; }

        /// <summary>How many machines have been completely played.</summary>
        public int TurnsPlayed { get; private set; }

        /// <summary>The turn being played or about to be played (1 to 10).</summary>
        public int CurrentTurn { get { return Math.Min(TurnsPlayed + 1, TurnCount); } }

        public int TurnsLeft { get { return TurnCount - TurnsPlayed; } }

        /// <summary>The machine that is running, or the last machine played.</summary>
        public CashMachine ActiveMachine { get; private set; }

        /// <summary>How many of the questions on turns 3, 6 and 9 were answered correctly.</summary>
        public int CorrectAnswers { get; private set; }

        /// <summary>
        /// Result of the question on the turn that was just played: true = correct, false = missed,
        /// null = the last turn was not a question turn (or it has not been judged yet).
        /// </summary>
        public bool? LastQuestionCorrect { get; private set; }

        // What BeginTurn replaced, so that CancelTurn can put it back.
        private CashMachine machineBeforeTurn;
        private bool? questionResultBeforeTurn;

        /// <summary>Amount banked on a turn (1 to 10) in thousands of yen, or null if not played yet.</summary>
        public int? BankedOnTurn(int turn)
        {
            return bankedByTurn[turn - 1];
        }

        /// <summary>Total banked so far, in thousands of yen.</summary>
        public int Banked { get { return bankedByTurn.Sum(b => b ?? 0); } }

        /// <summary>What is still needed to reach the target, in thousands of yen.</summary>
        public int Needed { get { return Math.Max(0, Target - Banked); } }

        /// <summary>The average needed from each remaining machine, in yen.</summary>
        public int AverageNeededYen
        {
            get
            {
                if (TurnsLeft <= 0) return 0;
                return (int)Math.Round(Needed * 1000.0 / TurnsLeft, MidpointRounding.AwayFromZero);
            }
        }

        /// <summary>
        /// The most that can still be banked: the largest amounts left in play,
        /// one for each remaining turn (thousands of yen).
        /// </summary>
        public int MaxStillPossible
        {
            get
            {
                return machines.Where(m => !m.Used)
                               .Select(m => m.Amount)
                               .OrderByDescending(a => a)
                               .Take(TurnsLeft)
                               .Sum();
            }
        }

        /// <summary>The lower cash amount earned from the questions so far.</summary>
        public decimal CashPrize { get { return CashLadder[CorrectAnswers]; } }

        /// <summary>The cash a correct answer on the next question would give.</summary>
        public decimal NextCashStep
        {
            get { return CashLadder[Math.Min(CorrectAnswers + 1, CashLadder.Length - 1)]; }
        }

        /// <summary>What the contestant leaves with, or the cash held so far while the game is running.</summary>
        public decimal Winnings
        {
            get
            {
                switch (Outcome)
                {
                    case GameOutcome.Won: return GrandPrize;
                    case GameOutcome.OutOfTurns:
                    case GameOutcome.TargetUnreachable: return ConsolationPrize;
                    default: return CashPrize;
                }
            }
        }

        /// <summary>
        /// True once the contestant, after quitting, plays on with no risk to see if quitting was the
        /// good choice. The cash is safe: nothing that happens in the no-risk play changes it.
        /// </summary>
        public bool NoRiskPlay { get; private set; }

        /// <summary>
        /// How the no-risk play ended: Won = the target would have been reached, OutOfTurns or
        /// TargetUnreachable = it would not. InProgress while it is being played or was never started.
        /// </summary>
        public GameOutcome NoRiskOutcome { get; private set; }

        /// <summary>True when the no-risk play has been played to its end.</summary>
        public bool NoRiskPlayFinished
        {
            get { return NoRiskPlay && NoRiskOutcome != GameOutcome.InProgress; }
        }

        /// <summary>
        /// True right after the contestant quit: the host can start the no-risk play (if time permits)
        /// or reveal the cash machines instead.
        /// </summary>
        public bool CanStartNoRiskPlay
        {
            get
            {
                return Phase == GamePhase.GameOver && Outcome == GameOutcome.WalkedAway &&
                       !NoRiskPlay && !noRiskPlayDeclined;
            }
        }

        /// <summary>
        /// True when the game has ended: the amounts in all twenty cash machines are then revealed,
        /// whether the target was reached or not. After a quit they stay hidden while the no-risk play
        /// can still be started, so that it is not spoiled.
        /// </summary>
        public bool AmountsRevealed
        {
            get { return Phase == GamePhase.GameOver && !CanStartNoRiskPlay; }
        }

        /// <summary>
        /// True when the game (or the no-risk play after a quit) ended with the target reached.
        /// </summary>
        public bool TargetReached
        {
            get { return Phase == GamePhase.GameOver && Target > 0 && Banked >= Target; }
        }

        /// <summary>
        /// After the target was reached: true for a machine that was not played but also held enough to
        /// reach the target on the last turn, in place of the machine that was chosen.
        /// </summary>
        public bool CouldAlsoHaveReachedTarget(CashMachine machine)
        {
            if (!TargetReached || machine.Used || ActiveMachine == null) return false;

            // what was still needed when the last machine was chosen
            int neededOnLastTurn = Target - (Banked - (ActiveMachine.Banked ?? 0));
            return machine.Amount >= neededOnLastTurn;
        }

        /// <summary>
        /// True after the ninth machine while the last machine is still to be chosen: the host is told
        /// what is in every remaining machine and what it would mean. It stays true after a quit while
        /// the no-risk play can still be started, and it is false while the last machine is running
        /// (see <see cref="LastMachineRunning"/>).
        /// </summary>
        public bool FinalMachineKnownToHost
        {
            get
            {
                if (TurnsPlayed != TurnCount - 1 || Phase == GamePhase.MachineRunning) return false;
                return Phase != GamePhase.GameOver || CanStartNoRiskPlay;
            }
        }

        /// <summary>True while the tenth and last machine is running.</summary>
        public bool LastMachineRunning
        {
            get { return TurnsPlayed == TurnCount - 1 && Phase == GamePhase.MachineRunning; }
        }

        /// <summary>True if banking everything in the machine would reach the target (victory).</summary>
        public bool WouldReachTarget(CashMachine machine)
        {
            return machine.Amount >= Needed;
        }

        /// <summary>The three cash card values in card order (thousands of yen).</summary>
        public IReadOnlyList<int> CardValues { get { return cardValues; } }

        /// <summary>True when the machine about to be chosen is for a question turn.</summary>
        public bool QuestionPending
        {
            get { return Phase == GamePhase.ChoosingMachine && !NoRiskPlay && IsQuestionTurn(CurrentTurn); }
        }

        /// <summary>The loaded question for the turn about to be played, or null.</summary>
        public QuestionCard PendingQuestion
        {
            get { return QuestionPending ? data.GetQuestion(CurrentTurn) : null; }
        }

        /// <summary>True if the machine is a listed correct answer for the pending question.</summary>
        public bool IsCorrectAnswerForPendingQuestion(CashMachine machine)
        {
            QuestionCard question = PendingQuestion;
            return question != null && question.IsCorrect(machine.Number);
        }

        /// <summary>The contestant swipes cash card 0, 1 or 2 and its value becomes the target.</summary>
        public void ChooseCard(int cardIndex)
        {
            Require(GamePhase.ChoosingCard);
            Target = cardValues[cardIndex];
            Phase = GamePhase.ChoosingMachine;
        }

        /// <summary>The contestant selects a machine (index 0 to 19) and the host starts it.</summary>
        public CashMachine BeginTurn(int machineIndex)
        {
            Require(GamePhase.ChoosingMachine);
            CashMachine machine = machines[machineIndex];
            if (machine.Used) throw new InvalidOperationException("That cash machine has already been played.");

            machineBeforeTurn = ActiveMachine;
            questionResultBeforeTurn = LastQuestionCorrect;

            machine.Used = true;
            machine.Turn = CurrentTurn;
            ActiveMachine = machine;
            LastQuestionCorrect = null;
            Phase = GamePhase.MachineRunning;
            return machine;
        }

        /// <summary>
        /// The host clicked the wrong machine and takes it back before the machine was started:
        /// the machine is in play again and the game is where it was before <see cref="BeginTurn"/>.
        /// </summary>
        public void CancelTurn()
        {
            Require(GamePhase.MachineRunning);
            CashMachine machine = ActiveMachine;

            machine.Used = false;
            machine.Turn = null;
            ActiveMachine = machineBeforeTurn;
            LastQuestionCorrect = questionResultBeforeTurn;
            Phase = GamePhase.ChoosingMachine;
        }

        /// <summary>
        /// The running machine has shut off. <paramref name="banked"/> is what the contestant
        /// stopped it at, in thousands of yen (0 if it was never stopped in time).
        /// </summary>
        public void CompleteTurn(int banked)
        {
            Require(GamePhase.MachineRunning);
            CashMachine machine = ActiveMachine;
            banked = Math.Max(0, Math.Min(banked, machine.Amount));

            int turn = TurnsPlayed + 1;
            machine.Banked = banked;
            bankedByTurn[turn - 1] = banked;
            TurnsPlayed = turn;

            // In the no-risk play the cash is already settled, so no more questions are asked.
            if (IsQuestionTurn(turn) && !NoRiskPlay)
            {
                QuestionCard question = data.GetQuestion(turn);
                if (banked == 0)
                {
                    // No money banked on the machine: the question is missed whatever the answer was.
                    LastQuestionCorrect = false;
                }
                else if (question != null && question.HasAnswerKey)
                {
                    ScoreQuestion(question.IsCorrect(machine.Number));
                }
                else if (!TurnEndsGame)
                {
                    // No answer key in the question file: the host decides.
                    // (Not asked when this turn ends the game anyway: the cash is then $100 or $10.)
                    Phase = GamePhase.HostJudgement;
                    return;
                }
            }

            ResolveTurn(turn);
        }

        /// <summary>The host says whether the machine chosen on a question turn was a correct answer.</summary>
        public void ApplyHostJudgement(bool correct)
        {
            Require(GamePhase.HostJudgement);
            ScoreQuestion(correct);
            ResolveTurn(TurnsPlayed);
        }

        /// <summary>The contestant keeps playing for the grand prize.</summary>
        public void GoOn()
        {
            Require(GamePhase.GoOnOrQuit);
            LastQuestionCorrect = null;
            Phase = GamePhase.ChoosingMachine;
        }

        /// <summary>The contestant quits with the cash earned from the questions.</summary>
        public void WalkAway()
        {
            Require(GamePhase.GoOnOrQuit);
            Finish(GameOutcome.WalkedAway);
        }

        /// <summary>
        /// After a quit, and if time permits: the contestant plays the remaining turns with no risk to
        /// see if the target would have been reached. The cash the contestant quit with does not change.
        /// </summary>
        public void StartNoRiskPlay()
        {
            if (!CanStartNoRiskPlay)
            {
                throw new InvalidOperationException("The no-risk play can only start right after the contestant quits.");
            }
            NoRiskPlay = true;
            NoRiskOutcome = GameOutcome.InProgress;
            LastQuestionCorrect = null;
            Phase = GamePhase.ChoosingMachine;
        }

        /// <summary>After a quit there is no time for the no-risk play: the cash machines are revealed.</summary>
        public void DeclineNoRiskPlay()
        {
            if (!CanStartNoRiskPlay)
            {
                throw new InvalidOperationException("The cash machines can only be revealed right after the contestant quits.");
            }
            noRiskPlayDeclined = true;
        }

        private void ScoreQuestion(bool correct)
        {
            LastQuestionCorrect = correct;
            if (correct && CorrectAnswers < CashLadder.Length - 1)
            {
                CorrectAnswers++;
            }
        }

        /// <summary>The outcome the turns played so far lead to, or InProgress if the game goes on.</summary>
        private GameOutcome OutcomeOfTurn
        {
            get
            {
                if (Banked >= Target) return GameOutcome.Won;
                if (TurnsPlayed >= TurnCount) return GameOutcome.OutOfTurns;
                // Mathematically impossible with the machines that are left.
                if (Needed > MaxStillPossible) return GameOutcome.TargetUnreachable;
                return GameOutcome.InProgress;
            }
        }

        private bool TurnEndsGame { get { return OutcomeOfTurn != GameOutcome.InProgress; } }

        private void ResolveTurn(int turn)
        {
            GameOutcome outcome = OutcomeOfTurn;
            if (NoRiskPlay)
            {
                // The contestant already quit: the outcome of the game and the cash stay as they are.
                NoRiskOutcome = outcome;
                Phase = outcome == GameOutcome.InProgress ? GamePhase.ChoosingMachine : GamePhase.GameOver;
            }
            else if (outcome != GameOutcome.InProgress)
            {
                Finish(outcome);
            }
            else if (IsQuestionTurn(turn) && CashPrize > 0m)
            {
                Phase = GamePhase.GoOnOrQuit;
            }
            else
            {
                Phase = GamePhase.ChoosingMachine;
            }
        }

        private void Finish(GameOutcome outcome)
        {
            Outcome = outcome;
            Phase = GamePhase.GameOver;
        }

        private void Require(GamePhase expected)
        {
            if (Phase != expected)
            {
                throw new InvalidOperationException(
                    "The game is in the " + Phase + " phase, not the " + expected + " phase.");
            }
        }
    }
}
