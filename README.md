# Otaku-of-Money
The Otaku of Money Software

## Projects

| Folder | What it is |
| --- | --- |
| `Otaku of Money` | The original Visual Basic version. |
| `Otaku of Money CS` | The C# version (Windows Forms, .NET Framework 4.8), built on the Visual Basic version. |
| `Otaku of Money Package` | The packaging project (Desktop Bridge) that puts the C# version in an MSIX package. |

## The C# version

Open `Otaku of Money.sln` in Visual Studio and set **Otaku of Money CS** as the startup project, or build it from a terminal:

```powershell
dotnet build "Otaku of Money CS\Otaku of Money CS.csproj" -c Release
```

The program is written to `Otaku of Money CS\bin\Release\net48\Otaku of Money.exe`, with a `Game Data` folder of sample files next to it.

### Windows

| Window | Who sees it | What it does |
| --- | --- | --- |
| Welcome | Host | Loads the game data, then starts a regular game (with the Enter Host screen) or an audience game. |
| Enter Host | Host | Opening theme, Game Start, load new machines and questions, End Show. |
| Cash Card Selection | Host | The contestant picks one of three cash cards; its value is the target. |
| Money Score | Host | The score board. Runs the game, judges the questions, offers Go On / Quit. |
| Cash Machines | Host | The twenty cash machines. On a question turn the correct machines are green. |
| Cash Machine | Host | The running machine: Start, STOP!!!!, What's in the Machine?, Back to the Scores. Before Start, **Wrong machine - go back** puts a machine that was clicked by mistake back in play. |
| Game Viewing Screen | Players (projector) | Logo, cash cards, the score board **with the cash machine choices and the question**, and the running machine. |

The Game Viewing Screen fills a second monitor when there is one. Press **F11** on it for full screen and **Esc** to leave full screen. Enter Host, Cash Card Selection and the score board have a **Game Viewing Screen** menu that does the same without clicking on the screen the audience sees: **Send to the projector** and **Full screen on / off**. A projector that is connected during the show is used by itself when Windows is set to Extend.

Set Windows to **Extend**, not Duplicate (Windows key + P). With only one screen the host windows, which show the correct answers and the amounts in the cash machines, are in front of the audience. The program warns about this before it loads the game data, and it then leaves the questions and the correct machines out of the summary of the loaded files. If the second screen is lost during the show, the title of the Game Viewing Screen menu turns red and reads ONLY ONE SCREEN.

The host's screen must be the Windows **main display**: the program takes the first other screen as the projector.

### Protection against slips of the host

* A click that comes right after a window opened or closed under the mouse (within 0.6 seconds) is ignored: it is the second half of a double click.
* STOP!!!! does nothing until the first ¥1,000 is on the display.
* **File - Exit** and the X of the score board ask first while a game is being played, and those of Cash Card Selection ask once a card is chosen. So does **Back to Enter Host**; No is the answer that Enter gives.
* The buttons of the score board that decide something (Yes, No, Go On, Quit and the others) never have the keyboard focus, so Enter and Space cannot press them. They are worked with the mouse. The cash machine itself is still worked with Enter, Space or the mouse.
* While a cash machine is open, the score board cannot be closed or left. A question box would keep the host from pressing STOP!!!! while the machine goes on counting.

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

## The MSIX package

`Otaku of Money Package` packs the C# version into an `.msix` file for download. It needs Visual Studio with the **MSIX Packaging Tools** component; `dotnet build` cannot build this project. Build the package from a terminal:

```powershell
& "Otaku of Money Package\Build-Msix.ps1" -TestCertificate
```

The package is written to `Otaku of Money Package\AppPackages\OtakuOfMoney_4.0.0.0_x64.msix`. It installs on Windows 10 version 1903 and later and on Windows 11.

A program installed from the package cannot change the files in its own folder. The first time it asks for the game data, it copies the sample files to `Documents\Otaku of Money\Game Data` and opens the file window there. After that the folder is the host's: the program does not put changed or deleted samples back.

### Signing

Windows only installs a signed package, and only when it trusts the certificate.

| Command | Signed with | For |
| --- | --- | --- |
| `Build-Msix.ps1` | Nothing | Looking inside the package. |
| `Build-Msix.ps1 -TestCertificate` | A self-signed certificate, made the first time | Testing on your own computers. |
| `Build-Msix.ps1 -CertificateThumbprint <thumbprint>` | A code-signing certificate from a certificate authority | The download for everybody. |

To test on a computer, trust the test certificate there once, from a terminal that runs as administrator, and then open the `.msix` file:

```powershell
Import-Certificate -FilePath "Otaku of Money Package\AppPackages\OtakuOfMoney-Test.cer" -CertStoreLocation Cert:\LocalMachine\TrustedPeople
```

Before the first public download:

1. Buy a code-signing certificate for Golden Belt Otaku LLC.
2. Put its subject, letter for letter, in `Publisher` of `Otaku of Money Package\Package.appxmanifest`. Do not change it after the first release: Windows takes a package with another publisher for another program.
3. Build with `-CertificateThumbprint`.

### The download and updates

`-DownloadBaseUri` also writes `OtakuOfMoney.appinstaller`:

```powershell
& "Otaku of Money Package\Build-Msix.ps1" -CertificateThumbprint <thumbprint> -DownloadBaseUri https://example.com/downloads
```

Put the `.msix` and the `.appinstaller` file in that folder of the web site and link to the `.appinstaller` file. A program installed from it looks there for a newer version when it starts, at most once a day. The web server must send `.msix` as `application/msix` and `.appinstaller` as `application/appinstaller+xml`.

For a new version, change `Version` in `Package.appxmanifest` and `<Version>` in `Otaku of Money CS.csproj` to the same number (the fourth number of the package version stays 0), build, and replace both files on the web site.

## License

The Otaku of Money is released under the [MIT License](LICENSE).
