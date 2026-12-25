# Otaku-of-Money
The Otaku of Money Software

## Projects

| Folder | What it is |
| --- | --- |
| `Otaku of Money` | The original Visual Basic version. |
| `Otaku of Money CS` | The C# version (Windows Forms, .NET Framework 4.8.1), built on the Visual Basic version. |
| `Otaku of Money Setup` | The Inno Setup installer script. |

## The C# version

Open `Otaku of Money.sln` in Visual Studio and set **Otaku of Money CS** as the startup project, or build it from a terminal:

```powershell
dotnet build "Otaku of Money CS\Otaku of Money CS.csproj" -c Release
```

The program is written to `Otaku of Money CS\bin\Release\net481\Otaku of Money.exe`, with a `Game Data` folder of sample files next to it.

### Windows

| Window | Who sees it | What it does |
| --- | --- | --- |
| Welcome | Host | Loads the game data, then starts a regular game (with the Enter Host screen) or an audience game. |
| Enter Host | Host | Opening theme, Game Start, load new machines and questions, End Show. |
| Cash Card Selection | Host | The contestant picks one of three cash cards; its value is the target. |
| Money Score | Host | The score board. Runs the game, judges the questions, offers Go On / Quit. |
| Cash Machines | Host | The twenty cash machines. On a question turn the correct machines are green. |
| Cash Machine | Host | The running machine: Start, STOP!!!!, What's in the Machine?, Back to the Scores. |
| Game Viewing Screen | Players (projector) | Logo, cash cards, the score board **with the cash machine choices and the question**, and the running machine. |

The Game Viewing Screen fills a second monitor when there is one. Press **F11** on it for full screen and **Esc** to leave full screen.

### Game data files

All files are plain text. Pick the cash machine names file when the program asks for it. Question files in the same folder are found by themselves; if one is missing the program asks for it.

**Cash machine names** (for example `Cash Machines.txt`): twenty names, one per line. The first line is Cash Machine 1. The yen amounts are not in a file: the computer hides ¥1,000 to ¥20,000 in the machines at random for every contestant. When the question for Cash Machine #3 lists its answers, at least one of those machines always holds ¥10,000 or more.

**Questions** for the third, sixth and ninth cash machine:

| Turn | File name looked for in the folder of the names file |
| --- | --- |
| Cash Machine #3 | `Cash Machine 3 Question.txt` (or `Question 3.txt`) |
| Cash Machine #6 | `Cash Machine 6 Question.txt` (or `Question 6.txt`) |
| Cash Machine #9 | `Cash Machine 9 Question.txt` (or `Question 9.txt`) |

A question file looks like this:

```text
# Lines that start with # are notes and are ignored.
Which of these cash machines is named after a Japanese voice actor?
Megumi Hayashibara
Masako Nozawa
19
```

* The first line is the question. It is shown on the Game Viewing Screen and on the host's Cash Machines window.
* Every line after it is a correct answer: a cash machine name exactly as it is in the names file (upper and lower case do not matter) or a cash machine number from 1 to 20.
* With answers in the file the computer scores the question. With only a question in the file, or with no file at all (press Cancel when asked), the host scores it with Yes / No on the score board.

### Rules the program follows

* Ten turns. The contestant must bank the target to win **$100**.
* Stopping a machine banks the amount on its display. A machine that reaches its limit without being stopped shuts off and banks nothing.
* Turns 3, 6 and 9 are question turns. Choosing a correct machine **and** banking money on it moves the cash up one step: **$12.50**, then **$25**, then **$50**. After a question turn, a contestant with cash can quit with it or go on for the $100.
* After a quit the host can choose **Play On - No Risk** (if time permits): the contestant plays the remaining turns to see whether the target would have been reached. The cash from the quit is safe and no more questions are asked. **Reveal the Cash Machines** skips it.
* After the ninth machine, the host's Cash Machines window (never the Game Viewing Screen) shows what is in every machine that is left and whether it means victory (green) or defeat (red).
* When the game is over, the amounts in all twenty cash machines are revealed on both screens. After a win, the machines that were not played but could also have reached the target on the last turn are green. After a quit the amounts stay hidden until the host starts or skips the no-risk play.
* Ten turns without reaching the target, or a target that the remaining machines can no longer reach, ends the game with **$10**.

## License

The Otaku of Money is released under the [MIT License](LICENSE).
