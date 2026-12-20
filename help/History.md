# FileDir — Change History



## 20 December 2026 -- a search goes one way

- **Jump, Keywords, F3 and Shift+F3 no longer go round.** Control+J, Control+K and F3 look from the item below the cursor to the last one, and Control+Shift+J, Control+Shift+K and Shift+F3 from the item above it to the first. A new Jump or Keywords starts below the cursor too, rather than at the top. When nothing matches that way, the cursor stays where it was and you hear "No match", the same two words as every Homer program. Typing a letter to move in the list still goes round, as Windows lists always do.


## 18 December 2026, night -- the walks hear the new commands

- **Walk 7 checks the combined book with Check Accessibility, and walk 8 ends with Computer Report.** Both walks also had the Misc group starting on Describe Images; it now starts on Check Accessibility, A, as the Context Menu lists it.

## 18 December 2026, afternoon -- checking documents for accessibility

- **Check Accessibility, new, on the Misc menu and the Context Menu (Shift+F10, then M, then A).** Jamal asked for extCheck's kind of analysis on marked files. It checks the marked documents, or the current one -- Markdown, Word, Excel and PowerPoint -- by the rules extCheck uses, which already live in HomerDev, and opens a report in the browser: a summary, a heading for each file with problems, and one list item to a problem, with its fix. The report is made by HomerDev (1.469.40), so any Homer app can check files the same way.

## 18 December 2026, late morning -- a report on this computer

- **Computer Report, new, on the Misc menu and the Context Menu (Shift+F10, then M, then C).** It tells you about the computer you are using, the way Belarc Advisor does, in a web page that opens in your browser: a summary, then accessibility (screen readers and magnifiers installed and running, high contrast, scaling), drives, hardware, network, printers, security (antivirus and every installed Windows update), software, startup programs, user accounts and Windows. It does what KeyLine's listDrives, listInstalledPrograms and listStartupCommands did, and more. The report is saved in the current folder as Markdown and a web page, named for the computer and the date, and focus moves to it; FileDir says which part it is gathering while it works. Nothing is sent anywhere, and the report holds no passwords or license keys.

## 17 December 2026, late night -- walks for the new commands

- **Three walks are new, for what FileDir gained from KeyLine and HomerScribe.** Walk 6, Clean Up a Downloads Folder, marks duplicate, similar and nameless files, listens to each before Delete, then renames files after what is inside them and puts numbered names in order. Walk 7, Convert and Combine Documents, turns a Word file into a web page, joins marked chapters into one document with a table of contents, and saves a web page's main content. Walk 8, Ask About Files and Pictures, reads a file with the question mark, asks the model about it with Shift+F12, and describes a picture into the picture itself. They replace Rename Files to What Is Inside, Convert Between Formats and Ask About a File; the build removes the old scripts and audio.
- **The walks say what FileDir really says.** Rename to Identify Content renames at once, saying each new name, rather than showing a list first; a PDF offers as many choices as a Word file; Export Type's list reads each format with its extension first; and Delete asks Marked or Current, then Sure, with No as the default.
- **Walk 2 reads the finish page's boxes,** one per tool, with the two models among them, and hears "Latest version" a few seconds after FileDir opens.
- **Walk 9's glossary** gains combined document, duplicate, marked, nameless file, similar files and yield; sort now names the keys that sort (Alt+A, Alt+D), and the status line, which no key reads whole, is gone. Walk 0's contents list the three new walks.

## 17 December 2026, afternoon -- describing pictures

- **Describe Images is new,** on the Misc menu and the Context Menu (Shift+F10). It describes the marked pictures, or the current one, with a model that sees pictures running on your own computer, and writes the words into each picture: a short alternative text and a longer description, in the fields made for accessibility, the caption fields photo programs show, and the Title and Comments Windows shows. It asks before replacing a description a picture already has, and keeps the file's date. This is HomerScribe's picture description, now in the kit for every Homer app.
- **The question mark says a picture's description,** from FileDir or any program that wrote one.
- **Setup offers qwen2.5vl:7b,** the model that describes pictures, the same one HomerScribe uses. Needs HomerDev 1.469.23.

## 17 December 2026 -- the last of KeyLine's tidying commands

- **Mark Nameless Files is new,** on the Edit menu and the Context Menu (Shift+F10). It marks files whose names hold no letters, such as 2-.htm, the leftovers of a downloaded web page, as KeyLine's delNameless did. Like Mark Duplicate Files and Mark Similar Files, it only marks; Delete Marked removes them after asking.
- **Export Type can combine documents.** With two or more documents marked, Control+Shift+X also offers htm, docx or md "combined": one file of them all, in the order listed, each a section under its title, with a table of contents first. This is KeyLine's combine, with no new key. Needs HomerDev 1.469.22.

## 12 December 2026, afternoon -- picking settings

- **Control+F2 picks a value in Edit Settings.** In the Text Editor and Word Processor fields it opens the Windows Open dialog to choose the program, and in RecycleWithDelete, DirsBeforeFiles and ZipOpener it offers Yes or No. F4 and Alt+DownArrow do the same, and typing still works, as in EdSharp and DbDo. Needs HomerDev 1.456.0.

## 12 December 2026 -- the main content of web pages

- **The question mark reads a web page's article.** On a saved web page, Say What Content now says the page's title and then its main content, without the menus, banners, sidebars and footers that came first before. It uses the kit's own code, with no outside program, so every Homer app that speaks a web page does the same.
- **Save Main Content is new,** on the Misc menu and the Context Menu (Shift+F10). It saves the article of the marked web pages or internet shortcuts, or the current one, as a new page named with " main", the work KeyLine's mainly and mainer did. With no page marked or current, it asks for a web address.

## 11 December 2026, afternoon -- Shift+F1 in menus

- **Shift+F1 on a menu item says its description.** Open any menu, or the Context Menu with Shift+F10, arrow to a command, and press Shift+F1: you hear what it does in full, the summary and then the longer description where there is one, as the Alternate Menu shows them. On a submenu it says how many items it holds. It works through the menu's own keyboard events, a supported part of Windows Forms, with nothing reaching below it.

## 10 December 2026, night -- Shift+F1 on an item of a list

- **Walk 9, the Conclusion, now shows the help keys instead of only naming them.** With the Key Describer on, F1, Alt+Shift+F1, Control+Shift+F1, Alt+F1, Shift+F1, Control+Slash, Alt+F12, Alt+F10 and Shift+F10 each say what they do without doing it; the commands with no key are on the Help menu and in Alt+F10.
- **Shift+F1 says what the item you are on is,** in FileDir's pick lists. In Open Drive and Go to Drive, a drive's kind, label, free space, size and file system. In Recent Folders and Current Windows, the folder's whole path, how many folders and files it holds and when it changed; a found file or a recent shortcut, its size and when it changed. In the Windows Context Menu, what an action does, such as Run as administrator; in the Send To Menu, where it sends the file; in Convert Files, what a format makes and the tools tried in order; and the choices of Download from Web say what each saves. FileDir needs HomerDev 1.441.0 to build.

## 7 December 2026, morning -- The version answer at start

- **The version answer at start is "F11 to elevate" or "Latest version".** A few seconds after the window opens, it says "F11 to elevate" when a newer release is on the web, and "Latest version" when this one is the newest; offline, nothing.

## 6 December 2026, afternoon -- Alt+LeftArrow after a quick folder, and the version check at start

- **Alt+LeftArrow returns to the folder you left for Quick.** Go to Quick Folder closes the current window and opens Quick, and in between Windows brought another open window to the front for an instant; FileDir took that instant for a visit, so Alt+LeftArrow went to the window that had flashed past. A folder now counts as a visit once its window has stayed in front a third of a second. The history is the kit's, so Alt+LeftArrow and Alt+RightArrow work the same way in every Homer program with windows.
- **FileDir says when a newer version is out.** At start it checks the web without a sound; when a newer release is there, it says "Press F11 to elevate version."

## 6 December 2026 -- Question Mark reads at once

- **Say What Content starts with the content.** Question Mark first said what kind of file the item was and how large, then read it. That preface is gone: the reading starts at once. A file with nothing to read still says what it is, and why. In a zip archive, the word "What" that came first is gone too.

## 4 December 2026 -- /default installs the optional tools too

- **`setup /default` now takes every default, as Enter on every screen does:** the optional tools and models marked on the finish page are installed or updated, the Results box is shown, and FileDir starts when you close it. Until now a silent install skipped every optional component, so the Homer Suite installer installed FileDir alone, with none of its tools.
- **Installed by the Homer Suite installer, it shows its Results box and then starts,** as pressing Enter on every screen would. The suite runs each app's setup with `/silent /default`, and a run like that now shows the box, since a person is watching it. Only `/verysilent` still keeps the box to the setup log.
- Needs HomerDev 1.377.0.

## 3 December 2026, night -- Shift+F10 offers every command without a key

- **Shift+F10, or the Applications key, opens the Homer Context Menu:** every command that has no key, each with a letter to press. Initial Change is Shift+F10 then I, and Extension Change is Shift+F10 then E, so both are two keys away again. The other commands are grouped as on the menu bar (Edit, File, Help, Query), each group under its usual letter. Pause on an item to hear its description. DbDo and EdSharp do the same.
- **Windows Context Menu is what Shift+F10 used to open:** the actions Windows offers for the current item or the marked ones, with Open With. It is Shift+F10 then W, and on the Help menu.
- Needs HomerDev 1.376.0.

## 3 December 2026 -- Forward Jump, and menus that say what they do

- **Control+J is Forward Jump and Control+K Forward Keywords,** beside Reverse Jump and Reverse Keywords, as in DbDo: a command's name has at least two words. The keys and what they do are unchanged, and the old names still find them in the Alternate Menu.
- **Pause on a menu item and FileDir says its description,** after your screen reader reads the item: the same words the status bar, Control+F1 and the Alternate Menu give. Arrowing on without a pause keeps it quiet, and choosing the item or closing the menu stops it. DbDo and EdSharp do the same.
- **Your screen reader hears each item's real access letter.** Each menu item used to give the reader a name of its own, caption and key together, which hid the letter, so JAWS said the item's first letter instead. The key is still read after the name.
- **Properties loses its three dots,** since it only shows a window; by Microsoft's rule, dots mean the command will ask you something first.
- **Every command's name has at least two words,** so it says what it does: Cascade Windows, Hide Items, Mail File, Make Ordinary (once General), Make Read Only, Make System, Make Writable, Mark Item, Show Items, Unarchive Files, Unmark Item and Zip Files. The keys are unchanged, and the old names still find them in the Alternate Menu.
- Needs HomerDev 1.369.0.

## 1 December 2026, evening -- Say Percent says the number, then the percent

- **Shift+5 says "6 of 20", then "30%".** Pressed twice, it spells "6 of 20, 30%" exactly, with the percent to one decimal place. Say Position (Alt+Delete) now says the same, from the same kit code as DbDo, so a position sounds the same in both programs.

## 1 December 2026 -- Office 97 formats read, not offered

- **Export Type leaves out doc, ppt and xls.** The Office 97 formats are retired as targets across Homer Suite, so pressing d in Export Type's list reaches docx. FileDir still opens and converts such files.

## 30 November 2026, night -- Say Percent on Shift+5

- **Shift+5 is Say Percent.** It says how far through the list the current item is, and how many there are: "12% of 74 items". It was Say Position's second key; now each command has one job, as in DbDo, where Shift+5 says the same of records. Say Position keeps Alt+Delete and the item's number. Both apps run the kit's one piece of code for it, so the two always say it the same way.

## 29 November 2026, afternoon -- Play List retired

- **Play List is retired.** It wrote a play list of the marked files and played it in mpv's own window. Play Media (Control+P) plays the marked files in the Homer Player, and Export Type (Control+Shift+X), with m3u, writes the play list, so one command no longer does the work of two.
- **The Edit menu lists ReadWrite once.** It was added to the menu twice.

## 26 November 2026, before midnight -- Pick lists remember, everywhere

- **Every pick list starts on your last choice, else the first item**, through the kit, and the memory now lasts after a restart for lists that had only remembered within one session.
- Needs HomerDev 1.301.0.

## 26 November 2026, night -- Say Timer on Shift+Z, and precise second presses

- **Shift+Z is Say Timer; Say Status and Alt+Z are retired.** Say Status read the status line whole, which your screen reader already does with its own key, and its date, size, order and filter each have a key: Shift+D, Shift+S, Shift+O and Shift+F. Only the timer had no other key, so Shift+Z, beside Timer Toggle on Alt+Shift+Z, says it: "Timer", then whether it runs and how long it has run, or "none".
- **Say keys say their word first, and a second press is precise.** Through the kit, each Say key says its word, then the answer; a quick second press spells the exact value: Say Size spells the size in bytes, Say Date the date and time to the second.

## 26 November 2026, afternoon -- The Homer pattern

- **The search syntax is now called the Homer pattern,** the parallel of a regex pattern, and it gains near: `"guide dog"~5` finds the words with at most five between them, useful in Keywords and File Find's Text, which read file contents. It works with the kit's 1.294.0.

## 25 November 2026, late afternoon -- F3 repeats Jump and Keywords; Alt+J and Alt+K retired

- **Jump Again (Alt+J) and Keywords Again (Alt+K) are retired.** Search Next (F3) and Search Previous (Shift+F3) already repeat whichever came last, and Alt+J and Alt+K are free, as in DbDo, where they read what those searches find.

## 25 November 2026 -- Menu review: window layouts and Burn to CD retired

- **Arrange Icons, Cascade, Tile Horizontal and Tile Vertical are retired.** They arrange windows on the screen, which a screen reader user does not see, and FileDir's windows open maximized; they also held four F11 keys, the family for the version. Next Window, Previous Window and Current Windows stay on the File menu, as do the drive keys Alt+1 through Alt+9.
- **Burn to CD is retired,** and Alt+Shift+B is free. Copying files to a writable disc is rare work now, and File Explorer does it.
- A retired command keeps its code, so it can come back, but has no key and is on no menu, so the Alternate Menu does not list it either.

## 24 November 2026, late night -- JAWS+A on laptops stays Say All

- **JAWS+A answers only in JAWS's desktop layout.** In the laptop layout, JAWS+A is Say All, and FileDir's key map had taken it there too. The address key now sits in the key map's desktop section, checked against JAWS 2026's own key map.
- **JAWS's key for where the cursor is is Alt+Delete,** which FileDir's key map already hands to FileDir's Say Position; JAWS+Number Pad Delete is JAWS's Route Virtual to PC. The guide is corrected.

## 24 November 2026, night -- JAWS+A and JAWS+F in the list

- **JAWS+A says the folder's name and path,** as Shift+Apostrophe does, the way JAWS reads File Explorer's address bar.
- **JAWS+F says the item's type,** as Shift+T does, where JAWS would say the font. DbDo's JAWS+F says a field's type the same way.
- **JAWS+Number Pad Delete still says the item's position,** as Alt+Delete does, now the same in DbDo and EdSharp.
- In dialogs and boxes, the keys do what JAWS always does.

## 24 November 2026, late night -- Quiet Zip, and > and < again

- **Control+Z no longer says "Undo."** The JAWS scripts meant to pass FileDir's keys on quietly in the file list, but their test for the list compared the whole window class name with its first part, so it never matched, and JAWS ran its own script for the key. Control+Z, which is Zip here, said "Undo." The test now checks how the class name begins, and the 24 scripts that use it all pass their keys quietly in the list.
- **> marks and moves to the next item, and < unmarks and moves to the next,** from the home row, as in DbDo. Shift+DownArrow and Control+Shift+DownArrow still do the same. Neither character can begin a file name, so the list's letter navigation never needs them.
- **Semicolon marks and Slash unmarks, now in DbDo too,** so both apps mark the same way. Control+M stays Mail, as it is in every Homer app.
- **FTP Put and Get FTP are retired,** with their remembered address and their hint. They were unused.
- **The quick start no longer risks your files.** It told you to press Control+Shift+Z to zip marked files, but that key is Zip then Delete, which removes them after the archive is tested. It now teaches Control+Z, Zip, which keeps them, and warns about the other. It also teaches Semicolon and Slash for marking, Shift+Space and Alt+Shift+Y to hear the marked files, the Alternate Menu's orders, Shift+F1 and Control+Slash, and the ten spoken lessons on Alt+F12.
- **This needs HomerDev 1.289.1,** which carries the Conversion.cs that Say What Content uses. The build stopped on a kit without it.

## 24 November 2026 -- Plain words from the question mark

- **Say What Content (the question mark key) speaks plain text,** never markup. A Markdown file used to be read as written, with its pound signs, asterisks, list dashes and table bars, and a workbook came as a table drawn with bars. Now headings, lists, emphasis, links and tables are spoken as words, with a table's cells separated by tabs, which the screen reader passes over as a pause. A numbered list keeps its numbers. Source code, settings and data files are still read exactly as written, since their characters are their content. The same holds for a file inside a zip archive.
- **This needs HomerDev 1.288.0.**

## 22 November 2026 -- Zip on Control+Z

- **Zip is Control+Z, and Zip then Delete is Control+Shift+Z.** The safer command takes the plainer key, and the one that removes the files adds Shift, as a new Homer key guideline asks. Zip then Delete keeps its other key, Control+Shift+Delete, and still asks before deleting anything.
- **The tutorials say Control plus Shift plus M for Move to Folder,** its key since 21 November. Three places still said Alt plus Shift plus M.
- **This needs HomerDev 1.274.0.**

## 22 November 2026 -- The installer's PDF tools and Whisper

- **PDF tools update properly.** The installer judged them by Python's own version, so it offered an Update that the PDF tools script, which updates the PDF package and never Python, could not make; the box came back after every install. It now compares the PDF package itself, as HomerDev's installer does.
- **Whisper can be offered as an Update.** The installer now asks GitHub for Whisper's newest version, as HomerDev's does.
- **The last page's boxes are in alphabetical order.** Whisper had come between ffmpeg and ImageMagick, so the boxes, and the installs after Finish, said Whisper before PDF tools. It now comes after PDF tools and the AI model.
- **This needs HomerDev 1.273.0.**

## 22 November 2026 -- Mail, play lists, names and paths

- **This needs HomerDev 1.271.0.**
- **The folder box takes a path however you have it:** forward slashes, a file: address from a browser (file:///C:/Program%20Files/ScanMaster/help/), quotes and %variables%. A file's path goes to its folder, with the cursor on the file. This works in Open Folder, Go to Folder and every box that asks for a folder, and for a path given to FileDir when it starts.

- **Export Type, Control+Shift+X, offers a .m3u play list** whenever the current item or any marked item is sound or video, even when the first item is something else. It is the keyboard way to save a play list; Play List stays on the menu with no key. The Export Type menu item now shows its real key, Control+Shift+X.
- **Path to Clipboard is retired into Copy.** Control+C already puts the current or marked items' full paths on the clipboard as text, with the files, so the two repeated each other. Alt+Shift+P is free, and Path to Clipboard in an old key list runs Copy.
- **Name to Clipboard, Alt+Shift+N, copies names alone:** each name with its extension, one per line, as plain text that does not paste as files. It says how many names it copied.
- **Mail, Control+M, with files marked and Current chosen,** mails the one file as a lone file is mailed: attached, with its text in the body.
- **The guide says how Marked or Current works,** for every command that can act on one item or several.

## 21 November 2026 -- Play Media and Record Playback

- **Play Media, Control+P, plays in the Homer Player,** as DbDo's does. It plays the marked files; else a play list, or a document with media links, under the cursor; else the clipboard's addresses; else the folder.
- **Record Playback, Control+Shift+P,** is new, as in DbDo: Play Media, playing at once and recording what plays to Music, Homer Player.
- **Homer Player is retired into Play Media,** and Control+Shift+H is free. Pressing Homer Player in an old key list runs Play Media.
- **Play List keeps no key.** It is in the Misc menu: it writes a play list and plays it in mpv's own window. It was Control+Shift+L.
- **Path List to Clipboard is Control+Shift+L,** L for List. It was Control+Shift+P.
- **This needs HomerDev 1.269.0.**

## 21 November 2026 -- Key groups

- **The marking keys are DbDo's:** Mark to First and Mark to Last on Control+Shift+Home and End, Unmark to First and Last with Alt added, First Marked and Last Marked on Control+PageUp and PageDown. Shift+Home and End, and Alt+Shift+Home and End, still mark and unmark. They were Mark to Top and Bottom, Unmark to Top and Bottom, and Beginning and End Marked.
- **Reverse Jump, Control+Shift+J,** is new, as in DbDo.
- **Alt+F8 reads everything** (Read Lean), as Read All does in EdSharp and HomerView.
- **Names in the suite's words:** Name to Clipboard (was Copy Name), Filter Items (was Set Filter), New Copy (was New Item Copy), Unmark All but Current, Close All but Current Window. Jump Again, Keywords Again, Keywords and Start Mark or Unmark say the same sentences as in DbDo.

## 21 November 2026 -- Move to Folder on Control+Shift+M, and one Mail

- **Move to Folder is Control+Shift+M,** beside Copy to Folder on Control+Shift+C. It was Alt+Shift+M.
- **Mail, Control+M, replaces Mail Body and Mail Attachment.** It attaches the current item or the marked ones, and puts a lone file's text in the body too, as Mail Attachment did.
- **Paste Move is Control+Shift+V,** beside Paste. Paste Copy (was Alt+V) and Volume Format (was Control+Shift+V) are on their menus with no key.
- **Reorder Names is Control+F2,** in the F2 rename family. It was Alt+Shift+K.
- **The L and Y keys are DbDo's.** Read Lean (Alt+L), Read Lean Marked (Alt+Shift+L) and Read Lean from Current (Control+L) read the items' names, one at a time, any key stopping them; twice shows them in a window. They were Say List (Control+L) and Say List Marked (Shift+L). Say Yield stays Alt+Y, Say Yield Marked is Alt+Shift+Y (was Shift+Y), and Say Yield from Current is new on Control+Y. FileDir has no W keys, since its list has one column.
- **Kept, with no key:** Read Lean Marked from Current and Say Yield Marked from Current, as in DbDo; Say List Files (was Alt+L) and Say Yield Files (was Control+Y), whose answers Alt+Period then Alt+Shift+L or Alt+Shift+Y give; and Zip List (was Alt+Shift+L). Play List stays Control+Shift+L.
- **Say Yield on Drive is Shift+Y.**
- **No Window menu.** Arrange Icons, Cascade and the two Tile commands come just before Exit FileDir on the File menu, and Drive A through Drive I (Alt+1 to Alt+9) follow Go to Drive. No key changed.
- **This needs HomerDev 1.269.0.**

## 18 November 2026 -- JAWS keeps its system tray key

- **Control+Shift+F11 is JAWS's again in FileDir.** Tile Vertical moved to Shift+F11, but FileDir's JAWS key map still handed Control+Shift+F11 to FileDir, so JAWS's list of system tray items did nothing there. The kit's new "reader keys" check found it.
- **This needs HomerDev 1.259.0.**

## 17 November 2026 -- The live test passes in an empty folder

- **The live test's Say Position accepts "No items".** Its first run expected a percent, but FileDir opened on an empty folder and rightly said "No items." Either answer passes now. This needs HomerDev 1.256.0, whose macros may list either of two expected words.

## 17 November 2026 -- Marked or Current asks whenever items are marked

- **Control+Z, and every command that can act on marked items, asks Marked or Current whenever marked items are in view,** not only when the current item is unmarked. Marked folders with the cursor on one of them, or Mark All, used to go straight to the batch. Enter still takes the marked items; C takes the current one alone. The one case left unasked is a single marked item that is the current one, where both answers are the same.

## 17 November 2026 -- Marked, not ticked

- **A checkbox is marked, never ticked,** in the installer, its finish page, the guides, the tutorials and every message, as Homer has said since 11 November; some fifty lines still said tick. The kit's check now fails on the word, so it cannot come back.

## 17 November 2026 -- Say Unarchive Test on Shift+U

- **Shift+U says whether the current archive unzips successfully,** without unzipping it: "unarchive test: passed". It was Unarchive Test, with no key, on the Misc menu; it now sits on the Say menu, since a Shift+letter key only says. U is for Unarchive, as in Control+U. Alt+U stays Unarchive without Subfolders.

## 17 November 2026 -- A second press spells or shows

- **Say Item Name, Say Path, Say Date, Say Size, Say Type and Say Character Encoding follow the suite's rule for a second press:** a short value is spelled, and a longer one is shown in a window to read or copy. testSay heard each say the same thing twice. Press Apostrophe twice to hear a file's name spelled.

## 17 November 2026 -- Marked or Current, and every Shift key says

- **Marked or Current.** When some items in view are marked but the one you are on is not, a command that can act on many items -- copy, move, zip, delete and the rest -- asks first, in a dialog titled with the command's name: Marked items, with how many, which Enter chooses; Current item; Cancel; and Help. M and C choose too, Shift+F1 says what a button does, and Control+Slash says where you are. When the current item is marked, or none are, nothing is asked.
- **Every Shift key now says something,** or moves as Shift+DownArrow, Shift+Backslash and Shift+Space do. The aliases that repeated other keys are gone: Shift+Period and Shift+Comma (use Shift+DownArrow and Control+Shift+DownArrow), and Shift+B, Shift+E, Shift+N and Shift+P (use Control+Shift+Home and End, and Control+DownArrow and UpArrow).
- **On their menus, with no key:** Initial Change, Extension Change, Stamp with Date and Time, Hide, Show, System, General, Short Path to Clipboard and Say Yield in Operating System.
- **Export Type is Control+Shift+X,** as in DbDo and EdSharp; it was Alt+Shift+X. **Say Yield on Drive is Alt+Shift+Y**, and **Yield with Regex is new on Control+Shift+Y**: it counts the matches of a regular expression in the marked files, as in EdSharp.
- **Batch Mail is retired.** It signed in to a mail server with a saved password and sent many messages, which mail providers now refuse or mark as spam.
- **Say Time is gone.** Insert+F12 says the time in every program.

## 17 November 2026 -- Plainer words, and keys JAWS kept

- **Spoken messages end with a full stop, not an exclamation mark,** such as "No items." and "Not found.". Two ways of saying one thing became one: "The current item is not a file."
- **Twenty-seven command descriptions read like the rest of the suite's:** each begins with its verb and says "the current item", with no slash for "or". For example, "Say the current item's date and time", not "Say date and time of current item".
- **Alt+Shift+Comma, Mark Similar Files, reaches FileDir under JAWS.** JAWS's laptop table command took it; the key map now hands it on.
- **The mpv scripts' key map had its one line backward,** a key named HotKeyHelp bound to a script named INSERT+H. JAWS+H now gives the mpv scripts' own hot key help.
- FileDir now needs HomerDev 1.246.0.

## 17 November 2026 -- Say Filter and Order names its parts

- **Say Filter and Order, Shift+8, says "filter: ...; order: ...",** as DbDo's Shift+8 now does, where it said the order and the filter one after the other with no names, the order first. A filter of * is said as none. A second press spells the answer, as other Say commands do.
- **Say Selected is keyed JAWS+Shift+DownArrow** in the key file, the way the kit writes JAWS keys.
- .gitattributes no longer starts with a byte order mark, which git would read as part of its first line.
- **testSay, in scripts,** runs every Say command once, then twice, then Escape, and then has the Key Describer describe each key, recording what JAWS says and writing it down. Open FileDir on a folder worth hearing about, then run it from FileDir's folder. testSay --only 8,f hears just Shift+8 and Shift+F. The reports, recordings and FileDir's own logs are gathered in one folder under logs to upload.
- **A live test after every build.** scripts\tests\sayBasics.inix is a short macro script that the kit's tidy plays when FileDir is closed and a screen reader is running. It checks that Shift+8 and Say Position are heard, that the Alternate Menu opens, and that the Key Describer describes. It is played again only when FileDir, its key file or the macro has changed.
- FileDir now needs HomerDev 1.245.0.

## 16 November 2026 -- A Shift letter only says or moves

A Shift+letter key no longer changes anything. It says something, or it moves, as in DbDo, so a Shift+letter pressed by mistake costs nothing. Commands that act moved to Control or Alt keys.

- **Moved:**
  - **Append File Contents:** Alt+Shift+C, beside Copy Append on Alt+C (was Shift+A).
  - **Convert Units:** Control+3, beside Convert Encoding on Control+2 (was Shift+3).
  - **Copy Name:** Alt+Shift+N, N for Name (was Control+Shift+C).
  - **Copy to Folder:** Control+Shift+C (was Shift+C).
  - **Export Type:** Alt+Shift+X, X for Export, as in DbDo and EdSharp (was Output Type, Shift+O). The Alternate Menu still finds it as Output Type.
  - **Move to Folder:** Alt+Shift+M (was Shift+M). Control+Shift+M stays Mail Attachment, as in EdSharp.
  - **Quick Shortcut:** Control+Shift+Q, beside Open Quick Folder on Control+Q (was Shift+Q).
  - **Rename:** F2 or Shift+F2 (Shift+R is gone).
  - **Unarchive:** Control+U (was Shift+U). Unarchive without Subfolders moved to Alt+U.
  - **Zip:** Control+Shift+Z, beside Zip then Delete on Control+Z (was Shift+Z). Zip List moved to Alt+Shift+L.
- **On the Misc or Edit menu, with no key:** Folder to Clipboard (Backspace, then Control+C, does the same), FTP Put, Get FTP, Network Connections and Unarchive Test.
- **New, as in DbDo:** Say Filter (Shift+F), Say Marked (Shift+M), and Say Order (Shift+O). A second press spells a short answer.
- **Say Status** also answers Shift+Z, as in DbDo, beside Alt+Z.
- The guide, the tutorials, the Hotkeys page and the JAWS key map use the new keys; the tutorial audio is made again by the build.

## 15 November 2026 -- Say and Show, and Alt+Y as in every Homer app

- **The Query commands say what they do.** List, List Marked and List Files are **Say List**, **Say List Marked** and **Say List Files**; Yield Marked, Yield on Drive and Yield in Operating System are **Say Yield Marked**, **Say Yield on Drive** and **Say Yield in Operating System**; Character Encoding is **Say Character Encoding**; and Type Extended, which opens a window, is **Show Type Extended**.
- **Alt+Y is Say Yield,** the count and size of everything in view, as Alt+Y is in DbDo, EdSharp and HomerView; it was Yield on Control+Y. **Say Yield Files**, files only, moves from Alt+Y to Control+Y.
- **Append File Contents** (Shift+A) was Append to Clipboard, to tell it from Copy Append (Alt+C), which appends the items themselves.
- **Toggle Mark** says "Mark or unmark the current item", as in DbDo.
- **Timer is retired.** Say Status (Alt+Z) says the timer's state and time.
- The Alternate Menu still finds each command by its old name: its line ends "Formerly" and the name.
- FileDir now needs HomerDev 1.241.0.

## 15 November 2026 -- What FileDir binds, shown truly

- **Context Menu shows both its keys,** Shift+F10 and the Applications key, which it always answered; the first comparison of what FileDir binds with what it shows found the second.
- The build uses C:\HomerDev when the installed kit has the same version.

## 15 November 2026 -- FileDir says which keys it binds

- **FileDir.exe /exportkeys <file>** writes every command and key FileDir declares, without opening a window, and ends. The kit's check runs it at every push and compares the file with configs\\Hotkeys.inix, so a key the menus or the Key Describer name is a key that runs. For now a difference is a warning, listed in the check's log.
- FileDir now needs HomerDev 1.238.0.

## 15 November 2026 -- One Edit Settings

- **Edit Settings** (Alt+Shift+E) is the one entry to FileDir's settings, titled Edit Settings rather than Fields. Its **Settings file** button (Alt+F) opens FileDir.inix in your text editor. Edit Settings File (Alt+Shift+F2) is retired.
- FileDir now needs HomerDev 1.237.0.

## 15 November 2026 -- The timer keys leave Alt+Control

- **Timer Toggle** (Alt+Shift+Z) is the new name of Start Timer, which always started, paused and resumed the timer. Z keys are toggles.
- **Stop Timer** is Alt+F2.
- **Say Status** (Alt+Z) ends with the timer when one is set: whether it is running or paused, and how long it has run. Timer stays on the Query menu, without a key.
- Alt+Control+T, S and Y no longer work: Alt+Control is for Windows desktop shortcuts. The guide and the FAQ say where the timer went.
- **Invert Marked** keeps Control+I for good. Moving it to Alt+Shift+I, where DbDo has it, would need another key for Inquire Differences, and every I and D key is taken.
- FileDir now needs HomerDev 1.236.0.

## 15 November 2026 -- The keys FileDir shows are the keys it answers

- **Invert Marked** shows Control+I only. It also showed Alt+Shift+I, which has always gone to Inquire Differences. Moving Invert Marked to Alt+Shift+I waits until Inquire Differences has another key.
- **Rename** answers Shift+F2, the suite's Rename key, which the menu showed but the keyboard never routed. F2 and Shift+R still rename.
- **Beginning File** shows both its keys, Alt+B and Alt+Home, and Zip then Delete shows Control+Z and Control+Shift+Delete.
- **Main keys come first.** Unmark lists Slash before Alt+Shift+Clear, and Say Windows Open lists Shift+F4 before Alt+Clear, so the key a menu or the Key Describer names first is the one on every keyboard.
- **Every live command is registered**, including Print, the Hotkeys page and Hotkey Summary, which have no key, so the Key Describer and the command list find them.
- FileDir now needs HomerDev 1.235.0, whose suite check records the Invert Marked exception.

## 10 November 2026 -- Say Position, said as the suite says it

- **Say Position's description** reads "Say the current position: the item's number, the count and the percent", the suite's sentence for every app.

## 10 November 2026 -- Every message, always

- **Extra Speech Toggle and Extra Speech Log are gone, and their keys are free.** FileDir always speaks its messages, each chosen and short, and Configuration Options no longer offers ExtraSpeech. A message it does not speak, because FileDir is not in front or Scroll Lock is on, is written to the session log with the reason, which replaces speech.log.

## 10 November 2026 -- Homer Suite

- **Shared commands match DbDo and EdSharp word for word, with the suite's keys:** Shift+F2 renames, as in EdSharp, beside F2 and Shift+R; Alt+Shift+I inverts the marks, as in DbDo, beside Control+I, so Inquire Differences has no key. Next Part and Previous Part are Next Pane and Previous Pane, since F6 moves between the folders and the files. The Help menu lists each document FileDir ships.

## 10 November 2026 -- One wording across Homer

- **Commands the Homer apps share are described alike in each,** such as About, Where Am I and the window commands.

## 10 November 2026 -- Named menu bars

- **The menu bar is named for FileDir,** as Axe.Windows asked, and every description says folder, where four said directory.

## 10 November 2026 -- Access letters only where the key is a letter

- **Menu items on function keys have no access letter:** Close Window, Exit FileDir and About.

## 10 November 2026 -- What you see is what you hear

- **The Say menu says Say.** Its items read Say Date, Say Size, Say Status and so on, as their keys' descriptions and DbDo's Say menu do; they had read Date, Size, Status.

## 10 November 2026 -- Settings in FileDir.inix

- **FileDir.ini is retired.** Anything it held that FileDir.inix did not is added to the .inix, never over a value already there, and the old file is renamed FileDir.ini.migrated. FileDir reads and writes only FileDir.inix now, and Manual Options opens it. The installer no longer ships the FileDir.ini that seeded nothing.
- **Your settings are kept in FileDir.inix,** Homer's settings format, in FileDir's data folder. The first time this version runs, your FileDir.ini is copied there, accented letters and all, and from then on FileDir writes only the .inix. It still reads the .ini for anything the .inix lacks, so no setting goes missing.

## 10 November 2026 -- One list for picking

- **FileDir's list of strings is the kit's HomerList,** shared with the other Homer apps.
- **Prompts for text use the kit's one input,** the same as EdSharp's.
- **FileDir's own Dialog class is gone;** its questions, lists and messages are the kit's, shared with EdSharp.
- **Picking from a list uses the kit's dialog,** shared with EdSharp, with the list labelled Choices, as Homer's lists are.

## 10 November 2026 -- Script, the one word

- **Script, not snippet,** in the words FileDir's code uses for what its scripting runs, as across Homer.

## 10 November 2026 -- Classes named for what they are

- **FileDir's folder window is named FolderWindow,** not MdiChild, the name of a different kit class.

## 10 November 2026 -- FileDir's dialogs come from the kit

- **Every FileDir dialog that asks for text, a choice, a folder or a file is the kit's LbcAsk now,** shared with the other Homer apps; FileDir's own copy is gone. Nothing changes in how they look or what they say.

## 10 November 2026 -- Shift+F1 in the main window

- **Shift+F1 in a folder window** says what the list is: the files and folders in this folder, one per line.

## 9 November 2026 -- One short sentence per command

- **Descriptions rewritten** as single short sentences, in the same words across Homer: no asides in parentheses, no other keys named. The describer had taken a second key, such as Backspace for Come up Level, as the start of the description. Every key on a line now stays with the keys.

## 9 November 2026 -- The kit's check script

- **scripts\\check.py is the kit's current copy,** which uses the kit's accessibility scanner first and logs which one ran.

## 9 November 2026 -- The Alternate Menu, the same in every Homer app

- **Alt+F10 shows every command in one list,** in menu order, with Menu order, Name order and Key order buttons to sort it. In the list, Control+F filters and Control+Shift+F clears the filter; Control+J and Control+Shift+J jump to a line holding what you type; F3 and Shift+F3 go to the next and previous match.

## 9 November 2026 -- Three help keys, and Control+P plays

- **Alt+Backslash alone opens Explorer;** Alt+Slash, a second key for it, is retired, as in DbDo and EdSharp.
- **Control+Slash is Where Am I,** in the main window and every dialog, in place of Alt+Shift+Slash. Pressed once, it reads everything; Control stops the speech. Pressed twice, it shows the same in a window you can review, followed by every command and key.
- **Shift+F1 reads everything at once too:** the control's sentence, its whole description and its keys; pressed twice, the same in a window. Neither key has a third press now.
- **JAWS+H lists this app's keys,** through its JAWS scripts: JAWS's Hot Key Help opens the Where Am I window.
- **Hotkey Summary stays on the Help menu,** without a key.
- **Control+P plays media,** as in Windows Media Player; Play Media was Alt+Shift+L. Print is on the Misc menu, without a key.

## 8 November 2026 -- Control+Backslash opens a command prompt again

- **Control+Backslash opens a command prompt again with JAWS.** FileDir's JAWS scripts answered Control+Backslash by typing Control+Slash, which now shows Hotkey Summary. The scripts now pass Control+Backslash and Alt+Backslash straight to FileDir, which binds them itself.

## 8 November 2026 -- PDF reading guarded against a version mismatch

- **PDF libraries load whatever version they ask for.** The same fault that stopped EdSharp's HTML Format could stop FileDir's PDF reading: each library now loads the copy FileDir ships, whatever version it asks for.

## 8 November 2026 -- Control+Slash lists the keys

- **Control+Slash shows Hotkey Summary,** as well as Alt+Shift+H, the key Google Docs, Slack and ChatGPT use to list their shortcuts.
- **Open Command Prompt keeps Control+Backslash;** Control+Slash had been a second key for it.

## 7 November 2026 -- The same help keys as every Homer app

- **Shift+F1 says what the control with focus does,** as it does in every dialog.
- **Alt+Shift+Slash, Where Am I,** says the folder and where you are in it.
- **Control+Shift+F1 opens the History of Changes.** The Hotkeys document stays on the Help menu, since Alt+Shift+H lists every key. Hotkey Summary shows every key in a window, as in DbDo and EdSharp; it had opened the Hotkeys document.

## 7 November 2026 -- Exploring keys is safe

- **Enter, Shift+Enter and Comma are described in the Key Describer,** instead of opening an item or changing folder.
- **One Key Describer for every Homer app.** FileDir now uses the kit's, so every key FileDir handles is described the same way as in DbDo.

## 6 November 2026 -- Shift+F1 explains FileDir's dialogs

- **configs\\Hints.inix gives Shift+F1 one plain sentence for each control,** in 24 dialog sections: the folder dialog's Browse, Current, Recent, Quick and Special, the same in all five folder prompts; and the field of each other dialog -- Copy To, Move To, Unarchive To, Rename, Filter, Jump, Keywords, Mark with Regex, Evaluate, Web Address and the rest. The installer ships it, and your own copy in %LOCALAPPDATA%\\FileDir\\configs wins, so a hint can be changed.

## 6 November 2026 -- The standard confirmation again

- **FileDir's confirmations are the standard Windows message box again,** through the kit's LbcMessage.native: Y and N answer at once, with Alt or without, in all twelve of them -- Unarchive's "Create it?" among them, where Alt+Y had run Yield Files instead of pressing Yes.

## 6 November 2026 -- Lists remember your choice, and no console after installing

- **Every pick list starts on your last choice,** remembered across sessions: Go to Special Folder (Control+Shift+G) opens on the folder chosen last time, such as AppData Local, and so does every other list that opens on its first item. The special folders' list is titled Special Folder now, so its choice is its own.
- **Installing leaves no console window.** With Launch ticked, the installer started FileDir through cmd.exe with its window shown; it starts FileDir directly now.

## 6 November 2026 -- Folders typed again, and archives always unpacked whole

- **A folder can be typed again.** In Unarchive To and every other folder prompt, typing C or C: was lost: folder-name autocomplete made the box act like a combo box. It is a plain edit box again; Browse, Current, Recent, Quick and Special still pick a folder.
- **Unarchive (Shift+U) replaces files without asking.** Every file in the archive is put on disk, replacing a file of the same name and path, as before 1 November; the comparison and question added then are gone.

## 5 November 2026 -- The Homer window family

- **Next Window, Previous Window, Close, Close All but Current and Windows Open run the kit's code,** Homer.MdiWindows, shared by every Homer app: the same keys, now the same behavior across the suite. Close All but Current counts only the windows that really closed.

## 5 November 2026 -- Messages the Homer way, and Window Toggle retired

- **Every message box is the kit's LbcMessage,** 6 of them, like the rest of FileDir's dialogs -- written Homer.LbcMessage in full, as FileDir writes every kit class, which the 18:27 build needed.
- **Window Toggle (Shift+W) is retired.** Control+Tab and Control+Shift+Tab already move between windows, and across the Homer suite Shift+W is now Say Whole Record.

## 1 November 2026 -- A stray announcement retired

- **The build moves a top-level Announce.md into notes\retired.** The announcement lives in help\Announce.md; a copy left at the top of the project from an older layout was graded by the docs check, which found two faults in it that the real one does not have.

## 1 November 2026 -- Unarchive asks before it replaces

- **Unarchive asks before replacing a file.** It ran 7-Zip in a mode that overwrites every file of the same name without a word, so two archives unarchived into one folder left the second one's copies of their shared files in place of the first one's. Now, when an archive holds files the folder already has, FileDir names them and asks: Yes replaces them, No keeps the files already there (the default), and Cancel stops.
- **Unarchive to Same Name gives each marked archive its own folder,** named after that archive; it put them all in one folder named after the current item.

## 31 October 2026 -- One search syntax

- **Filter, Jump, Keywords and File Find share the Homer search syntax:** a word anywhere, `*` and `?`, `&` all, `|` any, `!` not, quotes for exact text. The filter reads names, so `*.doc | *.rtf` and `!*.bak` work; `&`, `?` and `!` are new to it, and an apostrophe or bracket in the pattern no longer makes it fail.
- **F3 and Shift+F3 repeat a jump exactly, both ways.** Jump back now honors the mark and attribute symbols (`>` `]` and the rest) as Jump forward does, and both go round the folder and say "0 matches".
- **File Find's Filter takes `|`, and Path List and Zip read the folder filter** with the same syntax, where `*.doc|*.rtf` used to stop them.
- The help no longer promises `?` where it did not work.

## 30 October 2026 -- fixes from an audit by another AI

- **A failed move keeps what it already moved.** A move to another drive goes file by file, so when it failed part way, the files already moved were gone from the source; putting back an earlier copy at the destination deleted them. They are now kept under a recovery name, and FileDir says where.

## 25 October 2026 -- the newest kit, and extCheck's rules

- **The build uses the newest Homer kit it finds,** and logs each one: your HomerDev variable and C:\HomerDev. The variable named an older installed kit in Program Files (1.77.6), which a build took first.
- **Files it makes are judged by extCheck's rules,** from the kit's Quality.cs, now compiled in (HomerDev 1.92.5). A route table the build puts in exec is no longer removed by tidy, so conversions use the kit's current ways.

## 20 October 2026 -- Transcripts and speech through the Homer kit

- **The build finds the Visual Studio Build Tools' compiler.** Its paths said Buildscripts for BuildTools, so it fell back to the older .NET Framework compiler; it now uses Roslyn, as every Homer app does.
- **PDFs are read with the Homer kit's own PDF reader,** as in every Homer app, keeping a tagged PDF's structure and reading an untagged one by its layout. The build fetches PdfPig by itself. It needs HomerDev 1.88.0 or later.
- **The guide's Converting Between Formats says what conversion does now:** transcripts of audio and video, documents spoken aloud, described video with HomerScribe, Excel workbooks written with every value kept, and web pages laid out for a screen reader, all through the Homer kit, the same in every Homer app. It no longer says a spreadsheet cannot be written, or that 2htm converts Office files and PDF.
- **The installer offers Whisper,** which writes the transcripts, beside ffmpeg.
- **Mark is Semicolon in the guide too,** no longer Shift+NumPad5, a JAWS key.
- **Settings and regex commands named as they are now:** the guide and walk 1 named Configuration Options on Alt+Shift+C, which is Folder to Clipboard now; they name Edit Settings, Alt+Shift+E, and Edit Settings File, Alt+Shift+F2, in place of Manual Options. Rename with Regex and Extract with Regex no longer announce their old names, and their dialogs carry their own titles, where Rename's said Fields and Extract's said Mark with Regex.
- **Mark, everywhere:** the guide, Hotkeys, FAQ, ReadMe, announcement, every command description and every spoken tutorial now say mark, marked and unmark, the suite's words, where some still said tag. Walk 4 is now Mark Files and Copy Them; the build retires the old walk file. The release tags in the developer guide keep their own meaning.
- **Web pages in the Homer page form,** as every Homer app makes them: one heading for the title, the page's parts marked for a screen reader, and pictures carried inside the page. The build needs HomerDev 1.87.1 or later.
- **A recording converts to a transcript, and a document to speech,** through the Homer kit's conversion, which FileDir shares with every Homer app: Whisper transcribes on your computer, and Windows' own voice speaks.
- **The build needs HomerDev 1.84.0 or later.**

## 19 October 2026 -- Key Describer turns off again

- **Control+F1 turns Key Describer off again.** When the command was renamed Key Describer Toggle, the check that lets it through while the mode is on still looked for its old name, so Control+F1 was described instead of obeyed. The check now finds the command itself, so no rename can break it.

## 19 October 2026 -- Open in DbDo

- **Open in DbDo (Control+Shift+Backslash)** opens the current database or data file in DbDo, starting it or handing the file to the DbDo already running.
- **A file handed to FileDir opens its folder with the file selected,** so DbDo's Show in FileDir lands on the database. An archive still opens as before.
- **The build needs HomerDev 1.79.0 or later.**

## 19 October 2026 -- The F6 family

- **F6 jumps between the folders and the files** in the list, landing on the first of the other kind. Shift+F6 does the same.
- **Control+F6 opens the next folder beside this one,** by name, and Control+Shift+F6 the previous one; at the end of the list it wraps around.
- **Alt+F6 walks back through the folders you have visited,** newest first, and Alt+Shift+F6 goes the other way. Walking the list does not reorder it, so pressing again keeps moving through it.
- These follow the Homer suite's levels of next and previous: Control+Tab between windows, Control+F6 and Alt+F6 between the things in a window, and F6 between the parts of one thing.

## 19 October 2026 -- Play Tutorials

- **Play Tutorials (Alt+F12)** plays FileDir's ten spoken tutorials in the Homer Player, as in every Homer app: Enter plays the first walk, and Down Arrow moves to the next.

## 19 October 2026 -- Says what it means once

- **The Query commands say their answer once.** Shift+Y said "Yield Marked" and then "Yield tagged": the name of the command, then its old label. Query commands speak their own answers, so they are no longer announced first.
- **Mark, not tag, everywhere you hear it:** counts such as "22 marked files", the Mark with Regex dialog, Complete mark, and the play list messages.

## 19 October 2026 -- Mark, and the suite's names and keys

- **Tag is now Mark,** as in DbDo and EdSharp: Mark (SemiColon), Unmark (Slash), Toggle Mark, Mark All, Mark and Next, Next Marked, Save Marks and the rest. The keys are the same unless noted here.
- **Regular Expression is Regex** in command names, such as Mark with Regex and Rename with Regex. **Search Again** is Search Next (F3), and **Reverse Search Again** is Search Previous (Shift+F3).
- **Keys that moved:**
  - Edit Settings (was Configuration Options) is Alt+Shift+E, and Edit Settings File (was Manual Options) is Alt+Shift+F2.
  - Extra Speech Log is Alt+Shift+F12, and Tile Vertical is Shift+F11.
  - Beginning Marked and End Marked are Control+Shift+Home and Control+Shift+End, since Control+Home and Control+End go to the first and last item.
  - Folder to Clipboard is Alt+Shift+C.
  - Unmark and Previous is Control+Shift+UpArrow, and Unmark and Next also answers Control+Shift+DownArrow. The Alt+Shift arrows belong to JAWS's mouse keys.
  - Mark no longer answers Shift+NumPad5, which JAWS uses.
  - Toggle Mark also answers Control+Space; Open Command Prompt and Open in Explorer also answer Backslash with Control or Alt.
  - Say Position (was Percent Through) also answers Alt+Delete.
- **The suite's clipboard family:** Save Clipboard (Control+Apostrophe, was Export Clipboard to File) and the new Append Clipboard (Control+Shift+Apostrophe), the Homer kit's shared code.
- **Folder Name (Shift+Apostrophe) says the folder's name, then its full path,** taking in the Folder command, whose key Save Clipboard now has. Press it twice to spell, three times to see it in a window.
- **New in Help:** ReadMe (Alt+Shift+F1) and Hotkeys (Control+Shift+F1), as in every Homer app.
- **Commands no longer announce their own names.** FileDir now follows the suite's rule: a command's name is said only when nothing else would tell you it is under way.
- **The build needs HomerDev 1.77.6 or later.**

## 19 October 2026 -- Control+Z zips and deletes again

- **Control+Z is Zip then Delete again,** as it long was. FileDir's list has no Undo for it to mean, and it asks before deleting anything, so a stray press costs only Escape. Control+Shift+Delete still works too.

## 19 October 2026 -- Conversions through the kit

- **FileDir converts files through the kit's shared code,** the same code every Homer app is moving to. Its own Convert.cs and Table.cs went into the kit, and the build removes the old copies.
- **The ? key says what a file is first,** then reads it, such as "M3U play list, text in UTF-8, 12 lines". A .inix, a .m3u, or any file whose bytes are text is recognized and read as text, whatever its extension. It speaks even with Extra Speech off, because you asked.
- **The ? key is quicker on a PDF.** It now reads only the text layer, as plain text needs, instead of working out headings, lists and tables only to throw them away. A scanned PDF with no text layer says so plainly; HomerScribe reads scanned pages.
- **A Word file's text is read straight from the file,** with no program started.
- **Old Office files say what they need.** A .doc, .xls or .ppt still needs Microsoft Office. When Office is missing, an Alert box says so once, and says that saving the file as .docx, .xlsx or .pptx avoids it. FileDir no longer goes through 2htm for these.
- **Every conversion is timed in the log,** with the way it took.

## 19 October 2026 -- The suite's shared commands and NVDA speech

- **Six commands now run the same code as every Homer app,** the kit's SuiteCommands:
  - **Say Clipboard** (Alt+Apostrophe) says the text, or how many files are copied and their names. One press speaks, a quick second press spells, and a third shows the answer in a window you can review and copy.
  - **Say Time** (Alt+SemiColon) says the time, then the date, as two separate utterances.
  - **Clear Clipboard** (Alt+Shift+Apostrophe) empties the clipboard and says so.
  - **Copy Log** (Control+F12) puts the log on the clipboard as a file and as its path, as before.
  - **History of Changes** (Shift+F1) and **Hotkey Summary** (Alt+Shift+H) open their documents as before, without first saying their own names, which the screen reader already says.
- **The build supplies NVDA's controller client.** FileDir's direct speech to NVDA needs nvdaControllerClient.dll beside the program. Its notes said the build fetched it, but the build never did. The build now copies the kit's one 64-bit copy into exec, and the installer ships it, so a fresh build always has it.
- **These commands now speak even when Extra Speech is off,** because you asked for the answer.
- **FileDir needs HomerDev 1.74.0 or later to build.**

## 19 October 2026 -- FileDir on the Homer framework's key router

- **Every key goes through the Homer suite's one router.**
  - **Before:** FileDir's keys were a switch of about two hundred cases, each clicking a menu item, beside a second place that named the same keys for the menus.
  - **Now:** the cases that only click an item are one table, generated from that switch so no key was lost (202 commands and 215 keys), declared to the kit's KeyMap. Every key goes to KeyMap.route, as in every app on the Homer framework.
  - **What stays special:** the keys whose meaning depends on the item or on a setting -- Enter, Backspace, Comma and BackSlash -- keep their own code.
  - **What the router adds:** a text box keeps its typing keys, the list keeps letters for first-letter movement, and a quick second press is counted the same way in every Homer app.
- **Control+Z no longer zips and deletes.** Control+Z is Undo in every Homer app, and a destructive command must not sit on a key pressed by reflex.
  - **Zip then Delete** is on Control+Shift+Delete, beside FileDir's other delete keys.
  - **Zip List** keeps Control+Shift+Z: FileDir has no Undo or Redo for it to meet, and it only makes or updates an archive.
- **Extra Speech Toggle is on Alt+Shift+Z,** as in DbDo and EdSharp, where Z keys are toggles. Extra Speech Log keeps Alt+Shift+X.
- **Menus are quicker to open.** Each menu item's status-line handler used to scan every item of every menu each time it was drawn. An item now looks only at itself.

## 14 October 2026 -- 2htm's failures reported as they are today

- **A failed conversion names the file, and asks for no hand repair.** FileDir read 2htm's printed words rather than its exit code, because an older 2htm reported failure only in words and returned zero; and when 2htm could not load an assembly it told you to copy System.Memory.dll into the FileDir folder by hand -- a DLL FileDir's own migration now retires, since the current 2htm needs no separate assemblies. Now 2htm's exit code is trusted first -- for one file, anything but 0 means it failed -- and its words still catch an older 2htm. The message says which file was being converted and what went wrong; an assembly that cannot load is explained as an older 2htm beside FileDir, put right by installing the current one; and 2htm's full output goes to the log (from an audit by another AI).
## 14 October 2026 -- the developer guide's kit path

- **The developer guide names the kit's classes where they are,** in C:\HomerDev\exec\CSharp; it still named C:\HomerDev\CSharp, a folder the kit no longer has (from an audit by another AI).

## 14 October 2026 -- the announcement in plainer words

- **Announce.md now reads at grade 8.3, down from 9.1,** inside the ninth-grade target for documents shared publicly. Long sentences were split and dense phrases put plainly; every fact, key and link is kept, and first-person passages keep their author's own words. The section about the companion tools reads the same in each announcement that carries it, with the tools' hotkeys in alphabetical order.

## 14 October 2026 -- the newest Pandoc for the help pages

- **The help pages are made by the newest Pandoc, not the first on the PATH.** The build took the first pandoc on the PATH, which was Pandoc 2.19 in C:\bin, while Pandoc 3.12.1 was installed in Program Files. It now asks the kit's newest.ps1, as the kit's app template has done since kit 1.56.0, and the log names every copy found and its version.

## 14 October 2026 -- conversions with a deadline

- **A converter that hangs no longer holds FileDir.** FileDir waited for Pandoc, 2htm and its other converters with no limit. Each conversion now has 15 minutes; past that, the converter FileDir started, and the processes it started, are ended, and FileDir says the converter was stopped and why it might have been. Downloading media keeps no limit, since a long video can rightly take longer (from an audit by another AI).

## 14 October 2026 -- constants named like variables

- **No `c_` prefix remains.** Convert.cs's table of document targets is now `aDocumentTargets`, a name that says what it holds; the plain `aTargets` was already a local variable, which is why the automatic rename had kept `c_`. installModels.cmd's `c_sModels` and `c_sModelNote` are now `sModels` and `sModelNote`. Constants follow the variable rules, declared on lines of their own.

## 14 October 2026 -- recovery copies kept, and failures said

- **Each copy or move keeps its own recovery copy.** It was always `<target>.FileDir-previous`, and an existing one was deleted first, so a second failed operation erased the first one's recovery copy. Each now gets a dated name of its own (from an audit by another AI).
- **A failed restore is said.** When putting the earlier version back failed, nothing was reported; now the log names both paths and FileDir tells you where the earlier version is kept.
- **A conversion is swapped in whole.** The earlier file was deleted before the new one was moved in; on a failure now the earlier file is unchanged and the new conversion is kept under 2htm's name.
- **Setup starts FileDir as you,** not with the installer's administrator rights.

## 11 October 2026 -- from an audit and a report

- **The acceptance file runs.** accept.inix stated what done means in prose, which the kit's checker cannot run, so every release reported it as not checked. Sixteen statements a file can settle are now runnable checks; the rest remain, as comments, until tests for them are written. The kit now fails an acceptance file that holds nothing runnable.
- **Launch after setup works on a first install.** The installer's Launch box writes a marker file into %LOCALAPPDATA%\\<App>\\logs, but on a first install that folder did not exist yet -- it was made later, when setup kept its log -- so the marker could not be written, and the program did not start after setup. The marker line now makes the folder first. Found by an audit of bookFido by another AI, and fixed in every Homer installer.

## 9 October 2026 -- from the build and release logs

- **An old Quick folder retired (9 October 2026).** FileDir keeps its Quick folder under LOCALAPPDATA, so a top-level Quick folder in the project was left from an older layout; the build moves its files into notes\\retired\\Quick.

- **Two more blocks of unreachable code removed (9 October 2026).** testZip and fillTableFromZip had moved to 7-Zip, but their old ZIP code stayed after the return, where it never ran and the compiler warned twice (CS0162). Behavior is unchanged.

- **No unreachable code.** Unarchiving sends every archive through 7-Zip; a test that once chose a built-in ZIP loop had become if (true), so that loop could never run and the compiler said so on every build. The loop and the list it filled are gone; what runs is unchanged.
- **The subtitle appears once.** Announce.md repeated its subtitle as a heading under the title, so the page said it twice, once as a heading that skipped a level.

## Unreleased -- 9 October 2026

- **The kit's media player, not a copy of it.** FileDir compiled its own MediaPlayer.cs, which had drifted from the kit's: the kit's is the same player made general, with its output streams read side by side so a process cannot hang, and Play Tutorials added. FileDir now compiles the kit's, as it already did Media.cs and Mpv.cs, and its build retires the old copy and logs it. The player's settings, which FileDir's copy kept beside its data folder rather than in it, are moved into data the first time, so nothing chosen is lost. FileDir needs HomerDev 1.65.3.

## 8 October 2026 -- an audit by another AI, and the walks corrected

ChatGPT audited FileDir and reported 30 findings. Checked against the code:

- **Copy and move no longer destroy the destination first.** Each deleted an existing destination and copied or moved second, so a copy that failed -- a full disk, a locked file, a dropped share, or Cancel -- lost the destination for nothing; and a destination that was the source itself was deleted before anything was copied. Now the same path is refused, and an existing destination is set aside, put back if the operation fails, and removed only after it succeeds, to the Recycle Bin when that is the setting.
- **No program's output can hang FileDir.** Pandoc's and ExifTool's two output streams were read one after the other, so a program that filled the second first could hang both; they are now read at once.
- **No CSV cell becomes a formula.** A value beginning = or @, or + or - when it is not a number, starts with an apostrophe in a CSV written by FileDir; numbers such as -5 are untouched.
- **One copy of each shared module.** FileDir compiled its own Media.cs and Mpv.cs, which had drifted from the kit's and lacked its fix for the hang above, its machine-wide mpv search and its recording; the kit's are compiled now, and the build removes the old copies.
- **Dead code removed.** The ZIP reading the audit described could never run -- every archive goes through 7-Zip -- and drew unreachable-code warnings; it is gone.

Not changed, with reasons: Shift+Delete already asks first, listing every name, with No the default; Delete File Now, Control+Shift+D, is immediate by design, and whether its permanent form should ask is for the author to decide. FileDir ships its own sources on purpose, so anyone can rebuild what they installed. A failed 7-Zip extraction still returns the file's path; its seven callers need a check first, which is a larger change.

**The walks corrected.** Walk 1 was a single speech of nearly eight hundred words, and taught keys FileDir does not have: Alt plus X in the main list (the Player's key; the list's is Type Extended, Control+Shift+T), Alt plus Shift plus L as Say List (it is Play Media), Control plus S as sorting (it is Save Tags), Shift plus Z as Say Status (it is Zip; Say Status is Alt plus Z), and Backspace for the parent folder (it is Comma, or Shift plus Backspace). It is rewritten to show, then tell, and every key in every walk was checked against Hotkeys. Walk 3's Alt plus X is now Type Extended. Walks 6, 7 and 8, about a minute each, now teach the neighbouring commands too: renaming with wildcards, regular expressions and Reorder Names; converting a batch, encodings, sound and pictures, and Append to Clipboard; and Type Extended, Say What Content and plain questions with F12.

## 8 October 2026 -- tutorials in the pattern of ten

The tutorials follow the Homer pattern of ten. The interface and key-pattern walks are now one, 1 User Interface; the three task walks are 3 to 5; three are new, 6 Rename Files to What Is Inside, 7 Convert Between Formats, 8 Ask About a File; and 9 Conclusion joins the conclusion, the glossary and more information. The tutorials' audio is no longer kept local: LocalFiles.txt no longer names help/tutorials or *.mp3, so the repository carries the audio as the installer does.

**Version 5.0.60**  
August 2026  
Copyright 2006-2026 by Jamal Mazrui  
MIT License

## Contents

- [Beta 0.7](#beta-0-7)
- [Beta 0.8](#beta-0-8)
- [Beta 0.9](#beta-0-9)
- [Beta 0.93](#beta-0-93)
- [Beta 0.94](#beta-0-94)
- [Beta 0.95](#beta-0-95)
- [Beta 0.96](#beta-0-96)
- [Version 1.0](#version-1-0)
- [Version 1.1](#version-1-1)
- [Version 1.2](#version-1-2)
- [Version 1.3](#version-1-3)
- [Version 1.4](#version-1-4)
- [Version 1.5](#version-1-5)
- [Version 1.6](#version-1-6)
- [Version 1.7](#version-1-7)
- [Version 1.8](#version-1-8)
- [Version 1.9](#version-1-9)
- [Version 2.0](#version-2-0)
- [Version 2.1](#version-2-1)
- [Version 2.2](#version-2-2)
- [Version 2.3](#version-2-3)
- [Version 2.4](#version-2-4)
- [Version 2.5](#version-2-5)
- [Version 2.6](#version-2-6)
- [Version 2.7](#version-2-7)
- [Version 2.8](#version-2-8)
- [Version 2.9](#version-2-9)
- [Version 3.0](#version-3-0)
- [Version 3.1](#version-3-1)
- [Version 3.2](#version-3-2)
- [Version 3.3](#version-3-3)
- [Version 3.4](#version-3-4)
- [Version 3.5](#version-3-5)
- [Version 3.6](#version-3-6)
- [Version 3.7](#version-3-7)
- [Version 3.8](#version-3-8)
- [Version 3.9](#version-3-9)
- [Version 5.0.86](#version-5-0-86)
- [Version 5.0.62](#version-5-0-62)
- [Version 5.0.61](#version-5-0-61)
- [Version 5.0.60](#version-5-0-60)
- [Version 5.0.59](#version-5-0-59)
- [Version 5.0.58](#version-5-0-58)
- [Version 5.0.57](#version-5-0-57)
- [Version 5.0.56](#version-5-0-56)
- [Version 5.0.55](#version-5-0-55)
- [Version 5.0.54](#version-5-0-54)
- [Version 5.0.53](#version-5-0-53)
- [Version 5.0.52](#version-5-0-52)
- [Version 5.0.51](#version-5-0-51)
- [Version 5.0.50](#version-5-0-50)
- [Version 5.0.49](#version-5-0-49)
- [Version 5.0.48](#version-5-0-48)
- [Version 5.0.47](#version-5-0-47)
- [Version 5.0.46](#version-5-0-46)
- [Version 5.0.45](#version-5-0-45)
- [Version 5.0.44](#version-5-0-44)
- [Version 5.0.43](#version-5-0-43)
- [Version 5.0.42](#version-5-0-42)
- [Version 5.0.41](#version-5-0-41)
- [Version 5.0.40](#version-5-0-40)
- [Version 5.0.39](#version-5-0-39)
- [Version 5.0.38](#version-5-0-38)
- [Version 5.0.37, the public release](#version-5-0-37-the-public-release)
- [Version 5.0.36](#version-5-0-36)
- [Version 5.0.35](#version-5-0-35)
- [Version 5.0.34](#version-5-0-34)
- [Version 5.0.33](#version-5-0-33)
- [Version 5.0.31](#version-5-0-31)
- [Version 5.0.30](#version-5-0-30)
- [Version 5.0.29](#version-5-0-29)
- [Version 5.0.28](#version-5-0-28)
- [Version 5.0.25](#version-5-0-25)
- [Version 5.0.24](#version-5-0-24)
- [Version 5.0.23](#version-5-0-23)
- [Version 5.0.20](#version-5-0-20)
- [Version 5.0.19](#version-5-0-19)
- [Version 5.0.18](#version-5-0-18)
- [Version 5.0.17](#version-5-0-17)
- [Version 5.0.15](#version-5-0-15)
- [Version 5.0 beta](#version-5-0-beta)

## Beta 0.7

*Released December 11, 2006*

Documentation now references the web page for downloading the .NET Framework version 2.0: [microsoft.com](http://www.microsoft.com/downloads/details.aspx?familyid=0856eacb-4362-4b0d-8edd-aab15c5e04f5&displaylang=en)

Fixed Hot Key Summary not showing Yield on Drive command, Alt+Y, or Beginning File command, Alt+B.  Alt+Y says the number of bytes occupied and free on the current drive.  Alt+B goes to the first file item, skipping over any folder items at the top of the list.

Clarified that the Open Drive command is invoked with Alt+O rather than Shift+G.  Made the Open Special Folder command, Control+Shift+O, say "My Documents" instead of "Personal."

Changed the status line so that it says the date and size of the current item rather than the current position and item count.  Implemented support for folder as well as file items in the Copy, Delete, and Move Tagged commands (Shift+C, Shift+D, and Shift+M).

Added a query for the current file via the Apostrophe key, and one for the current folder via the Shift+Apostrophe key (Alt+Apostrophe queries the clipboard).

Added the File Find command, Alt+Shift+F, to search for a file based on text it contains and/or a wild card pattern matching its name.  Files in the current folder and subfolders will be searched. Pick from a ListBox of matching files.  A new window will be opened for the associated folder, with focus placed on the matching file within it.

## Beta 0.8

*Released December 13, 2006*

Fixed the What command, invoked with question mark (Shift+Slash), not silencing speech after a key press.  It reads a maximum of about 20K of text from a file.

The size of the current item on the status line is now expressed in an abbreviated manner using K for kilobytes, M for megabytes, or G for gigabytes.  Note that the size of a folder is -1 until a query command such as Size, Shift+S, or Yield Tagged, Shift+Y, forces it to be calculated (by recursively summing the sizes of all contained files and subfolders).

The Copy or Move Tagged commands, Shift+C or Shift+M, now prompt whether to overwrite existing folders and files.  You are informed whether the date of a target with the same name is older, newer, or current and whether its size is smaller, larger, or equal.  You can choose to keep all targets with the same names, replace them, or replace them only with updated source items.

FileDir remembers the directory, sort order, and filter specification at the end of the last session.  Use Control+Shift+C rather than Control+C to copy names but not full paths to the Windows clipboard.  The Open Drive command has been reassigned to Alt+Shift+O.

The Send to Word Processor command, Control+W, and Send to Text Editor command, Control+T, are configurable by the Options command, Alt+O.  This modifies a standard .ini file, FileDir.ini, in the FileDir program folder.  By default, Microsoft Word is the word processor and TextPal is the text editor.  If another executable is specified, its full path may be needed if it is not located on the Windows search path.

In addition to the backslash character indicating that an item is a folder and the greater than sign indicating it is tagged, special symbols are associated with folder and file attributes, and with new commands to manipulate them.  A right parenthesis after a list item means that the Hidden attribute is set.  As a memory aid, you may think of parenthesis hiding something from full view.  The RightParen key, Shift+0, sets the Hidden attribute of the current or tagged items.  The LeftParen key does the reverse, removing the Hidden attribute.  Similarly, the right bracket symbol means that an item has the ReadOnly attribute set.  You may think of a bracket protecting something from being modified.  The LeftBracket key removes the ReadOnly attribute.  Finally, the right brace symbol means the System attribute is set.  You may think of a brace as a character used in programming systems.  The LeftBrace key removes the System attribute.

## Beta 0.9

*Released December 15, 2006*

Fixed Tag or Untag All commands, Control+A or Control+Shift+A, affecting items not included in the current filter.  Changed how accelerator keys are displayed in the menu system so that screen readers will speak them more reliably.  Added extra speech messages via the default SAPI voice if neither JAWS nor Window-Eyes are detected.

Enhanced the Jump command, Control+J, to recognize symbols FileDir associates with file attributes.  Thus, you can jump to a ReadOnly file by entering a single ] character as the search string.  A [ would find the next item without the ReadOnly attribute set.  Using the Jump Again command, Alt+J, you can efficiently hop from one match to the next.

Enhanced the Filter command, Control+F, to match more than one specification.  For example, entering *.doc|*.pdf would limit the view to items having either a .doc or .pdf extension.  To view all items again, enter a single * character for the filter, or use the Clear Filter command, Control+Shift+F.

Enhanced the Type Command, Shift+T, to announce file attributes as well as the extension.  Enhanced the Say Item command, Apostrophe, to indicate whether the current item is tagged.

Introduced Burn to CD command, Alt+Shift+B, (like in TextPal) for adding tagged files or folders to a CD.  Added Paste command, Control+V, to copy files or folders listed on the clipboard to the current folder.  Thus, behavior similar to Windows Explorer is possible, where paths are copied to the clipboard with Control+C, and then the referenced items are pasted into another folder window with Control+V.

Added navigational shortcuts.  The Initial Change command, Shift+I, goes to the next item that begins with a different letter.  The Extension Change command, Shift+X, goes to the next item with a different extension.  These are most useful when the sort order is by Alpha/Name or Type/Extension, respectively.

Added a quick links feature for efficiently opening favorite files.  Press Control+Q to add a quick link for the current item.  A standard Windows shortcut (.lnk file) is created in the Quick subfolder of the FileDir program folder.  Press Shift+Q to open this folder at any time.  You can navigate it just like any other folder.  Press Enter to execute a shortcut item.

FileDir now checks if you are trying to open a folder that already has an open window.  If so, it says "Returning and activates that window rather than starting a new one.   Press F4 to pick one of the currently open windows from a standard ListBox.  Use the Alternate Menu command, Alt+F10, to pick a FileDir command from a complete, alphabetical list.

## Beta 0.93

*Released December 20, 2006*

Strengthened error checking and reporting.  Fixed FileDir not producing enhanced speech messages through the Window-Eyes API.  Made the Filter command, Control+F, indicate if no items match a filter just entered.

Made the Copy or Move commands, Shift+C or Shift+M, speak the comparison with a target having the same name rather than relying on a screen reader to say that part of the confirmation dialog.  Changed the technique of finding drives so that the Open Drive command, Alt+Shift+O, should identify all available ones (feedback sought).

Pressing Enter on a Quick link shortcut that is a folder will now open it in FileDir rather than Windows Explorer.  Pressing Enter on a zip archive will open it as if it is a folder.  This lets you conveniently examine the contents of a zip archive.

The new Zip command, Shift+Z, adds the current or tagged items to a zip archive.  The Unzip command, Shift+U, unarchives the current or tagged items.  The Unzip Test command, Control+U, checks whether the current item is a valid zip archive.

Some commands work with a copy of a zipped item that is unarchived to a temporary folder as needed.  This lets you use the What command, Question Mark, to identify the content of a file without unzipping the archive that contains it.  The Send to Word Processor or Text Editor commands, Control+W or Control+T, also work in this way.

Added the List Files command, Alt+L, to list file items but not folder items in the current directory view.  Similarly, Alt+Y sums the sizes of file but not folder items.  The Yield on Drive command has been reassigned to Alt+Shift+Y, providing the total size and space free on the current drive.

The Mail command, Control+M, starts a new email message with the current or tagged files as attachments.

## Beta 0.94

*Released December 28, 2006*

The Filter command, Control+F, asks for confirmation if no file or folder items match the filter.  Commands that change files or folders say "Done!" when complete.  The dialog that prompts for a folder, invoked by various commands, now guesses the folder name as you type.

The Keywords command, Control+K, now supports multiple conditions.  Use the vertical bar character (|) to separate words or phrases where any one of those terms can produce a match.  Use the ampersand character (&) as a separater where all terms must match.  For example, entering "C#|Visual Basic" would match files containing either language, whereas "C#&Visual Basic" would require both to match.  Press Alt+K to hop to the next matching file.

The Recycle Toggle, Alt+Shift+R, determines whether deleted files or folders are moved to the recycle bin.  The default setting is On.  Regardless of the current setting, Control+X recycles deleted items, whereas Shift+Delete does not.  The Delete, Copy, and Move commands are significantly faster when deleted or replaced items are not moved to the recycle bin.

Shift+R renames the current file or folder item.  Control+R renames all items in the current folder with wildcards you specify, similar to DOS commands.  Control+Shift+R renames items in the current directory view using regular expressions.  Control+Slash goes to a command prompt in the current directory.

Pressing Enter when the current item is a zip archive will open it like a folder.  Commands such as Copy and Move are not available in this archive view, but most navigation and query commands are supported.  The Delete and Unzip commands operate on items within the archive.

As before, the Unzip command, Shift+Z, preserves folder paths in the archive, whereas the new Control+U command does not.  It unzips all files to the chosen folder, but not subfolders below (ignoring folder paths, if any).  Alt+U tests whether an archive may be unzipped successfully.

Control+M now starts a mail message with its body being the textual content of the current item.  For example, pressing Control+M when a Microsoft Word document is the current item will extract its text for the message body.  Control+Shift+M starts a message with the current or tagged items as attached files.

Control+P sends current or tagged items to the default printer.  Alt+R lists recent shortcuts, which may be files or folders for which Windows has created a shortcut in the Recent special folder.  They are listed in reverse chronological order -- most recent first.  Choose an item from this standard listbox to open it.

The Yield on Drive command has been reassigned to Control+Shift+Y.  The new Yield in Operating System command, Alt+Shift+Y, gives information about the version of Windows, physical memory, and virtual memory.

## Beta 0.95

*Released December 30, 2006*

Fixed prompt to confirm filter in empty folder.  Fixed Go to Parent Folder command, Backspace, not working in empty folder.  Fixed Copy, Cut, Paste, and Undo commands in optional JAWS scripts.

Modified Recent Shortcuts command, Alt+R, to show a maximum of 100 shortcuts.  This improves load speed of the list box, since the Windows "Recent" special folder can contain many more shortcuts.  Enhanced dialog for choosing a folder so that it prompts whether to create one if the path entered is not found.  This makes it convenient to copy, move, or unzip files to a new folder with a single command.

Added the Delete Recycle Now command, Control+D, and Delete Now Command, Control+Shift+D, for deleting a single file (but not folder) without a confirmation dialog.  Added the Path List to Clipboard command, Control+Shift+P, for copying to clipboard all file paths under the current folder item.  Added Say Folder command, Control+Apostrophe, to say full path of the current directory view, and Control+Shift+Apostrophe to copy it to the clipboard.  Added Percent Through command, Shift+5 (percent sign), to say the current position, item count, and percent through  the directory list.

Use the New Folder command, Control+N, to create a new folder on disk.  Press Control+Shift+N to create a new copy of the current file or folder item within the same directory.  It will be assigned a similar name except for a numeric suffix that makes it unique, e.g., plan_01.doc for a copy of plan.doc, or plan_02.doc for the second copy.  This can be useful when you want to preserve an original version of a file before editing a copy.

Added nine commands on the Window menu to quickly open or go to an existing view on a drive.  Drives A through I are associated with the digits 1 through 9.  For example, press Alt+1 to go to Drive A or Alt+3 to go to Drive C.

Updated the documentation, F1, so that it accurately reflects the feature set and keyboard assignments that evolved during the beta development process.  Further explanations will respond to user feedback.

## Beta 0.96

*Privately released January 1, 2007*

Made the Mail Body command, Control+M, use the file name without extension as the subject of the message (the content of the file being the message body).  Made tF2 work like Shift+R for keystroke compatibility with Windows Explorer.  Improved visual appearance of directory view, including margins, font, alignment, and length of ListBox items.

**The build closes FileDir rather than stopping because it is open.** FileDir is
a file manager somebody keeps open all day, so "close it and run this again" was
a step the build could take itself. It asks the window to close, the way
clicking its X would, and waits five seconds.

Asked, not killed: a close request lets FileDir write its settings and shut its
windows down, where a forced kill would take the process out mid-write. If it is
busy or holding a dialog it stays open, and then the build stops and says so,
which is the right outcome -- the person is in the middle of something.

**Every dialog FileDir builds is on the kit now.** ListInputDialog,
ListButtonDialog and Choose were the last three, and ListForm -- the private
list window the old Pick and multi-check dialogs were built on, with its own
filter and jump code -- had nothing left using it and went too. Dialogs.cs is
964 lines where it was 2,339, and not one of those lines builds a Form by hand.

The contracts held, as they did for the others: ListButtonDialog still returns
the item's value with "&Activate" as the caller wrote it; Choose still gives
back the caller's own "Cancel" when it listed one and "" when it did not, and
still says the answer aloud. Iterate Processes, Rename's confirmation and the
media warning are the prompts to try.

What remains of Windows' own are the message boxes and the Open, Save and
folder pickers, kept on purpose: every screen reader already reads them exactly.

**DirectoryDialog, the multi-select lists and Pick are on the kit too.**
DirectoryDialog -- behind Copy To, Move To, Open Folder, Unarchive To and Target
Folder -- is built with runPlain, since five of its buttons do work and leave
the dialog open: Browse, Current, Recent, Quick and Special. Everything it did
it still does, including offering to map a network path to a drive letter and
to create a folder that is not there; the three copies of the pick-a-folder
code became one helper.

The multi-select lists are CHECKED lists now. A screen reader says "checked"
or "not checked" for each item, where a multi-select list left the person to
remember which lines Space had turned on. Pick, which four prompts use
directly, answers by the text chosen rather than the row, so a list narrowed
with Control+F still returns the item the person picked.

The installer turns off Inno's warning about per-user folders, which the kit's
template uses on purpose for the setup log and the launch marker, and the
FileCopy hint is gone. What is left on FileDir's own dialog code is
ListInputDialog and ListButtonDialog, three prompts between them.

**Six of FileDir's own dialogs are built on the kit's LbcDialog now** --
InputDialog, FieldDialog, ListDialog, ButtonDialog, InfoDialog and
AnswerDialog, which between them are behind about seventy of the prompts FileDir
shows. Each kept its exact signature and its exact answer, so none of the call
sites changed: ButtonDialog still hands back "&Yes" with its ampersand because
every caller switches on that, a cancel is still "", and InputDialog's history
is still kept in [Recent<key>] of FileDir.ini so nobody loses what they typed.

What they gain is everything a Homer dialog has. F1 describes the dialog; a
list gets Control+J to jump, Control+K to search, Control+F to filter and F3 to
repeat; focus order is add order; no layout panel is announced under the
window's name; a multiline box opens on its first line. InfoDialog and
AnswerDialog are the kit's read-only viewer, which is exactly what they were
trying to be. About three hundred and forty lines of hand-built forms went.

Two kinds of dialog were left alone on purpose. The message boxes -- Show and
ConfirmDialog, behind more than a hundred prompts -- and the Open, Save and
folder pickers are Windows' own dialogs, which every screen reader already knows
exactly how to read; replacing them would make them less familiar, not more.
The rest -- DirectoryDialog with its Browse, Current, Recent, Quick and Special
buttons, and the multi-select lists -- come next.

Three things on the migration list turned out not to need doing.
JawsSettingsInstaller is already the kit's, in Say.cs. The kit's makeHotkeys.py
reads the addItem menus DbDo builds, and FileDir's menus come from
configs\Hotkeys.inix, so FileDir's makeKeyMap.py is the right generator until
its menus move to the kit's KeyMap. And the kit has no postPage of its own.

**The template's version comparison used a function this Inno Setup does not
have.** `PackVersionString` stopped the compile at the Code section. The
comparison is written out in plain Pascal now -- each dotted part read as a
number and compared in turn -- so the installer's own version check does not
depend on the compiler's version. Worth carrying back to the kit's template.

**The installer is the kit's template now.** The old script had a
six-hundred-line code section of its own -- the finish page, the version
probes, the results box through summarizeSetup, the JAWS install through the
program itself -- all of which the kit provides once for every app. It is built
from `_APP__setup.iss` with FileDir's own pieces in it: the file list for the
layout, eight components where the template has one, and a section that clears
the flat layout every earlier FileDir used so an upgrade leaves no second
program at the root.

The three grouped tool installers became one script per component -- ExifTool,
ffmpeg and yt-dlp each their own, ImageMagick, mpv, Pandoc, the PDF tools -- all
the same shape, all logging through the kit's homerInstall.cmd. Each appears
three times on the finish page and is shown once, worded as Install, Update or
Reinstall with the versions in play, which is what the kit's component table
does. The translation model goes through the kit's installModels.cmd.

One line is deliberately not the template's: `AppId=FileDir`. Every installed
copy since 2006 is registered under that name, and a GUID now would orphan
them all.

**Four builds stopped on four different files, and every one of them was the
same fault.** The move to the Homer layout put each shipped file in a folder of
its own, the installer names each by its new path, and a file the migration
missed stopped the installer with "Source file does not exist" -- one file per
build, in the order the installer happened to read them: the program, the icon,
the JAWS scripts, then the install scripts.

Fixing them one at a time was the wrong shape of fix. `scripts\placeSources.py`
now reads the installer script itself, works out every source it names, looks
through the whole project for each one that is missing -- the root, notes,
scripts, exec, help, configs, data -- and moves it into place. Whatever remains
missing everywhere is listed by name, all at once, before Inno Setup gets to
say it one at a time. The build runs it before the installer every time; when
everything is already in place it does nothing.

Tested on a project scattered the way the first migration left it: twenty-six
files moved, none of the root sources touched, and a second run found nothing to
do.

**The screen reader scripts were not where the installer looked.** The compile
passed, the version check read cleanly for the first time, and the installer
stopped at `scripts\jaws\FileDir.jss`: the migration had listed those files in
one for-set continued across lines with a caret, and nothing was moved, so the
tidy-up at the end filed every one of them under notes as unrecognised.

The migration now names each file on its own line and looks in three places --
the root, notes, and scripts -- so running it once more brings them back from
wherever the first run left them. The same treatment went to the binaries, the
retired tools, and summarizeSetup, which the installer's results box still needs
and which now goes to scripts rather than being deleted.

**The installer could not find the icon, and the reason is worth a line.**
FileDir.ico, FileDir.manifest and FileDir.exe.config stay at the root of the
project: the icon and the manifest are compiled INTO the program, and the config
is source rather than output. The installer had been told to look for them in
exec. It ships all three from the root into exec, where the program runs, and
the build copies the config beside the program after each compile, since the
runtime reads it from there.

**The kit version is compared in cmd, with no PowerShell at all.** Three
attempts had PowerShell parse the two numbers, and every one reported a
perfectly good version as unreadable; the quoting between the two shells was
never right, and nothing in the logs could show which character was the
trouble. Two dotted numbers do not need another language: each is split on its
dots and the parts compared as numbers, which cmd does natively. The check
still only stops the build for a version that reads cleanly and is genuinely
older.

**FileDir compiled against the kit for the first time**, at 5.0.101, and the
build then stopped at the installer, which still described the old flat folder.
Three things from that run, and one apology.

**The build closed the wrong FileDir.** The guard against a running program
asked every FileDir.exe to close, and the one running was the installed copy
under Program Files -- somebody's file manager, mid-task, sharing nothing with
the file about to be compiled. The guard now looks only for a process running
from this folder's exec, which is the one copy that could hold the output open,
and it reports that rather than closing it.

**The installer describes the layout.** Every source moved: the program and its
libraries from `exec`, the documents from `help`, settings from `configs`,
`chimes.wav` from `data`, the install scripts from `scripts`, the screen reader
scripts from `scripts\jaws`. The installed tree mirrors the development one,
which is what the kit's Paths class expects: it finds the installed folder from
the program's own location, one level up from exec. Seven kit classes and eight
retired tools are no longer shipped; the build script, the two lists, the
acceptance file and the walks are.

**The program looks in the right folders.** Hotkeys.inix and Convert.txt in
configs, the sounds in data, the documents in help, and the JAWS settings copied
from scripts\jaws, all through the kit's Paths so the same code runs from
C:\FileDir\exec while developing and from Program Files once installed. The
per-user folder under AppData is unchanged and keeps its old name in the code.

**The walks pass the kit's checker.** A screen reader says "Access On dot h t m",
not "AccessOn.htm", so the Hear lines say that too; and the first walk now
teaches Insert plus Up Arrow before anything else, since a listener who can
make the reader repeat a line can keep up with any walk.

**One error left, and it was mine.** `dlg.commandKey = ...` failed because the
kit merge put the hook on LbcForm and left out the property on LbcDialog that
hands it through. Kit 1.41.2 adds the property; the Player sets the hook on the
dialog, as it always did, and the dialog passes it to the form it wraps.

**The kit's Lbc.cs and Util.cs at 1.41.0 turned out to be byte-for-byte the
1.39.1 files** -- the update that bumped the kit's version changed other files
and left these two alone, which is also how it came to overwrite the merge: it
put the old files back. So the merge made against 1.39.1 is exactly right for
1.41.0, and it ships again as kit 1.41.1, with a History entry this time so the
kit's own record says what those files carry.

The two `ToString` errors were FileDir's doing, not the kit's. `Convert.ToString`
inside the Homer namespace binds to FileDir's own `Homer.Convert` class before
it reaches the framework's, and FileDir's Convert has no ToString. The kit now
says `System.Convert` in full, which is the right fix for a shared class: it
cannot assume what an app does not define.

**The compiler was reached at last, and said two useful things.**

`Log.command` in the kit takes the command and its exit code. FileDir's own Log
took four parts -- program, arguments, exit code and whatever the program said
on its error stream -- so two call sites, in Convert.cs and Media.cs, were
written for a signature the kit does not have. The program and its arguments now
go in as one command string, and anything the program said goes in as a line of
its own, which reads better in the log anyway.

**And the kit lost FileDir's work on Lbc.** Updating HomerDev to 1.41.0 replaced
`CSharp\Lbc.cs` and `CSharp\Util.cs` with the kit's own copies, so everything
merged in at 1.40.0 went with them: `addSlider`, `commandKey`, `primaryList`,
`setListItems`, `listSourceIndex`, `listIsFiltered`, `setStatusExtra`,
`appendStatus`, `runPlain`, `close`, `focusedControl`, `historyRead`,
`historyWrite`, `keywordsMatch`, and `Util.looksLikeText`. Twenty-two compile
errors, all of them the same thing said twenty-two times.

That is the cost of a kit and an app moving in parallel, and it argues for the
merge going upstream promptly rather than living in a delivery: once the
additions are in a released kit, an update carries them forward instead of over
them.

**Three builds lost to a version check, and the check was never the point.**

It began as one line guarding against an old kit. version.txt is read with
`set /p`, which hands back whatever is on the first line -- the first time a
byte order mark, the second time a trailing space -- and neither is a version
any comparison can parse. The check reported both as "kit 1.40.1 is older than
1.40.1", a sentence that sent the reader after a problem that did not exist.

So it was made to tell the truth: clean the number, and say plainly when it
cannot be read. Then it said "could not parse the kit version from [1.41.0]" --
about a version that parses perfectly. The fault that time was
`[version]::TryParse` with a `[ref]` to a null variable, which PowerShell 5.1
refuses to bind, so every version failed. A cast inside a try block does the
same job and cannot be got wrong, and it is one line rather than six
caret-continued ones.

**The lesson is the third change, not the first two.** A check that cannot read
the version now WARNS AND CARRIES ON. It exists to turn "your kit is old" into a
sentence somebody can act on -- not to be a gate of its own. If the kit really
is too old, the compiler says which class or member is missing, which is a
better message than anything this check could invent. Only a version that reads
cleanly and is genuinely older stops the build now.

**The first build against the kit found four missing libraries, and that is
what a build is for.** The compile stopped on BrendanGrant, ICSharpCode,
Tektosyne and ZipEntry: the build script came from the kit's template, whose
compiler line references what every app uses, and FileDir links four more --
Ude for detecting a text file's encoding, SharpZipLib for zip archives,
Tektosyne for the geometry and collections it sorts with, and BrendanGrant's
FileAssociation helper.

They are referenced from `exec` now, beside the program that loads them, and
the build fetches any that are missing from NuGet rather than leaving a manual
step. A library already there is left alone, since these change rarely.

Everything else in the migration worked first time: the kit was found, the
version stepped, and `KeyText.cs` and `help\Hotkeys.md` were generated from
`configs\Hotkeys.inix` in the new layout.

**FileDir is built on the Homer Development Kit.**

It carried its own copies of seven shared classes -- Inix, Log, Say, Util, Web,
Ollama and a lowercase lbc whose header said the namespace line was edited per
project. All seven are gone. FileDir compiles against `C:\HomerDev\CSharp`, so
there is one copy of each on the machine and a fix in the kit reaches every app
that uses it.

The copies had drifted in both directions, which is what made this a merge
rather than a deletion: FileDir's Lbc had thirty-eight methods the kit's lacked
and the kit's had forty-nine FileDir's lacked. Everything FileDir paid for went
INTO the kit at 1.40.0 -- the slider that says its value in words, the list
searching with jump, keywords and filter on the same keys as a directory window,
the status line that carries a standing note, the command-key hooks, the deep
focused-control walk, and the accessible-name clean-out that stopped controls
being announced twice. Nothing the kit already did was given up.

**The folder layout**: sources, build files, ReadMe and License at the top, and
configs, data, exec, help, logs, notes, scripts and templates beneath -- each
starting with a different letter, so the list can be walked by initial.
`migrateFileDir.cmd` does the move once, logs every file it touches, and moves
anything it does not recognise into notes rather than deleting it.

**Out of the repository**: 7-Zip, Tektosyne, SharpZipLib, Ude, the NVDA
controller client and every built program. The build fetches what it needs and
builds the rest, so a fresh clone builds with nothing to install by hand.

**Retired**, because the kit does these jobs and two tools for one job is how
the wrong one gets run: cleanFileDir, homerPolicy, auditFileDir, buildTutorial,
makeTutorial, summarizeSetup, the root tagRelease, and BuildFileDir.ps1. In
their place the build refreshes homerTidy, checkHomerApp, checkTutorial,
buildTutorials, makeTutorials, fixEncoding, gitPush, gitUnpushed, homerInstall
and tagRelease into `scripts` on every run.

**F11 offers the newer version.** `Elevate.configure` at startup means Lbc's
Help box carries a Version section and offers to fetch and run the installer
when GitHub has a newer release.

**The walks take the kit's names** -- `Tutorial_00_Overview.inix` and
`Tutorial_01_Tagging.inix` in `help` -- and no longer name a screen reader,
which is the kit's rule for a walk: what a person hears depends on the reader
they use.

## Version 1.0

*Released January 1, 2007*

Now available as an executable installer, dirsetup.exe

FileDir, a file and directory manager, is intended to be a generally superior alternative to Windows Explorer or My Computer for managing a computer file system in an efficient, accessible manner.  It is particularly designed to optimize productivity by users of the JAWS or Window-Eyes screen readers.  Familiar features of Windows Explorer are replicated for starting functionality and ease of learning.  FileDir then adds much in power and convenience.

Developed in the C# language, the FileDir application requires the .NET Framework 2.0 to run.  This is a free Microsoft download from [microsoft.com](http://www.microsoft.com/downloads/details.aspx?familyid=0856eacb-4362-4b0d-8edd-aab15c5e04f5&displaylang=en)

FileDir features include the following:

*  Open any number of directory views in a standard Multiple Document Interface (MDI), where Control+Tab cycles among open windows and Control+F4 closes one.  F4 also lets you pick from a list of those currently open.

*  A standard ListBox rather than ListView control is used to display files and subfolders, so the interface is more streamlined and responsive then Windows Explorer.

*  With single, mnemonic keystrokes, start verbalizing a file or inspect its size, date, or other attributes.

*  Tag files or folders in various ways.  Unlike selection in Windows Explorer, an accidental change of focus in the list does not affect the set of tagged items, and the Control key does not have to be held down to preserve tags while navigating.

*  Via speech, list all files in the current folder, or just the tagged ones -- regardless of how many are visible on the screen.

*  Zip and unzip files, or navigate within a ZIP archive with the same interface as regular folders.

*  Convert various file formats to plain text, including Microsoft Word, Excel, PowerPoint, Adobe PDF, Windows Help, Rich Text Format, and HTML.

*  Capture the full path of a file or set of files to the clipboard for convenient pasting into dialogs of other applications.

*  Combine multiple files into a single compound document.

*  Filter files in the current folder based on a wild card specification.

*  Jump to a file in the current folder based on part of its name or words in its body.  Multiple keyword terms are possible, where a match may require either all terms or any one of them.

*  Navigate among the subset of tagged files, e.g, going to the next tagged file, skipping over untagged ones.

*  Go quickly to another drive, arriving in the folder and on the file that last had focus there.

*  Create a shortcut to any file or folder, and invoke a list of them with a single key.

*  Start an email message with the textual content of a file as its body, or start a message with one or more tagged files as attachments.

*  Burn files onto a CD.

The number of FileDir commands exceeds 100.  Each is available by either menu selection or hot key.  If you have trouble remembering the menu or key associated with a command, try the Alternate Menu command, Alt+F10, which lets you pick from a single, alphabetized list of all commands in a standard list box.

All commands are discussed in sections of the documentation organized by conceptual category.  The documentation is automatically displayed at the end of installation, and may be reopened by pressing F1 in the program.  Alt+Shift+H displays a summary of hot keys.

This is the official, 1.0 release of FileDir, after several rounds of public beta testing and feedback.  I invite people to try it, ask questions, make suggestions, offer programming contributions, and spread the word on this free, open source project.

## Version 1.1

*Released January 4, 2007*

Fixed Come Up Level command, Comma or Backspace, not working in a zip archive view.  Made the New Folder command, Control+N, recognize when the new folder should be added as an item in the current directory view.  Silenced verbalization of the command name when toggling tagged state of the current item with Spacebar.  Made FileDir remember more values from the previous session, including those last used for the Copy, Find in Files, FTP, Go To, Jump, Keywords, Move, Open, Unzip, and Zip commands.

Added the Context Menu command, Shift+F10, for choosing an action to perform on the current file based on those available for its type/extension in the Windows registry.  Added the Send To Menu, Control+F10, for choosing among SendTo shortcuts -- installed by various applications -- to perform on the current or tagged files.

Added the capability to "put" or upload files to a directory on an FTP server, and to "get" or download from there.  For private directories, a user name and password may be stored in FileDir configuration settings with the Options command, Alt+O.  Note that these are stored in a plain text .ini file, so should not be considered secure against untrusted uses of the computer.  If you prefer to be prompted for this information instead, you can leave those settings blank.

Use the FTP Put command, Shift+F, to upload files.  FileDir prompts for an FTP directory.  If the value entered does not contain the :// sequence of characters, FileDir adds an FTP:// prefix and a / suffix for more convenient typing.  For example, a value of smart.net would become ftp://smart.net/ If you include the :// sequence of a protocol, however, FileDir accepts the value verbatim -- without making changes.  The URL is remembered as the default value for the next FTP command.

The opposite command is Get FTP, Shift+G, which downloads files from a remote directory.  FileDir presents a multiple selection list box with all file names it found in that directory.  The files selected will be downloaded to the current directory view.  Any existing files with the same names are replaced and sent to the recycle bin according to the Recycle setting, Alt+Shift+R (on by default).

## Version 1.2

*Released January 9, 2007*

Fixed Unzip commands improperly applying ANSI encoding.  Added the Filter Query command, Star (Shift+8), for checking the current sort order and filter specification.  Improved scope and organization of documentation.

Extended pairs of Open and Go To commands.  Open commands preserve the current directory view, including its tagged states, and then activate a different directory view in another window.  Go To commands reuse the current window, instead, for another directory view.  In the following pairs of commands, the shifted version is a Go To command, requiring more conscious effort due to a more destructive nature, since it discards the current directory view.  This difference is similar to how Shift+Delete is more destructive then Delete, since the shifted version does not permit recovery from the recycle bin.  Enter opens a subfolder whereas Shift+Enter goes to it.  Backspace opens the parent folder whereas Shift+Backspace goes to it.  Backslash opens the root folder of the current drive whereas Shift+Backslash goes to it.  As before, FileDir checks if a view of the target directory already exists, and if so, activates that window rather than creating another for the same directory.

Switched key assignments for the Quick commands to be more consistent with the Open/Go To pattern.  Control+Q opens the Quick folder, whereas Shift+Q creates a quick link to the current file or folder item.  Made the Escape key duplicate Control+Q for opening the Quick folder even more easily.  Modified the Quick Link command to permit a new name for the shortcut when initially created.

Added the Evaluate command, Control+E, which prompts for a mathematical expression and then copies the result to the clipboard.  Standard arithmetic operators may be used, as well as methods of the C# programming language.  Added the Export Clipboard command, Alt+Shift+E, which prompts for a new file name and then saves clipboard text to it.

## Version 1.3

*Released January 11, 2007*

Fixed problems discovered with the following commands:  Unzip (Shift+U), Come Up Level (Comma), Path List (Control+Shift+P), Filter (Control+F), FileFind (Alt+Shift+F), and Burn to CD (Alt+Shift+B).  Improved the visual appearance of a directory view.  Switched the grave accent key (`) for the Escape key (above it) as an alternative to Control+Q for the Quick folder, since it could be pressed extra times when dismissing dialogs, inadvertently changing the current directory view.

Made the FileFind command remember the last search results if the same search is repeated-- by pressing Enter to accept previous search terms when in the same directory.  FileDir defaults to the next choice in the list of search results (like TextPal's FileFind command).

Made commands that can cause a noticeable delay provide progress indications.  These commands involve copying, moving, or deleting a folder, and zipping, unzipping, uploading, or downloading a file.  FileDir no longer speaks, however, if it is not the active window, so you can work in another application window during an extended FileDir process without being interrupted by unrelated speech messages.

## Version 1.4

*Released January 12, 2007*

Fixed display of Yield on Drive keyboard assignment on the Query Menu (Control+Shift+Y).  Fixed key names being spoken by the optional JAWS scripts when no MDI child window is active (e.g., saying "Control+O Open" instead of just "Open").  Made FileDir more reliably become the active window when launched.

FileDir has always been a "Multiple Document Interface" (MDI) application, so any number of directory views may be opened, cycled among with Control+Tab, or closed with Control+F4.  Now FileDir is also a "single instance" application, so the desktop shortcut key, Alt+Control+F, activates the same program when FileDir is found in memory, rather than opening a new copy.  This and other new features (which were always a goal) make FileDir an option as the default program for opening zip archives.  The .zip extension may be associated with FileDir through the standard dialogs of Windos Explorer or My Computer.

For added convenience, new choices in the FileDir program group are also available to either set or clear such an association.  This setting also causes FileDir to opan a view of a zip archive after downloading it with Internet Explorer and choosing the Open button from the "Download Complete" dialog.  Use the new Shift+W command to hear the titles of all FileDir windows currently open.

The new Stamp command is executed with Exclamation Point (! or Shift+5).  It stamps tagged items with a different modification date and time.  FileDir prompts for numeric values for the year, month, day, hour, minute, and second, defaulting to those of the current file or folder item.

## Version 1.5

*Released January 15, 2007*

Fixed comparison of file or folder names sometimes being case sensitive.  Fixed Windows prompting whether it is safe to open a file with FileDir when that prompt does not occur with Windows Explorer.  Reviewed all menu text and made changes to ensure appropriate display of hot keys and ellippses ( ...), indicating a command presents a dialog.  Fixed the last Zip target not being remembered at the start of the nextFileDir session.

The new Control+Z command zips files like Shift+Z, but then deletes originals after confirming the integrity of the zip target.  Introduced a speech-friendly dialog that is triggered when a .NET runtime error occurs unexpectedly.   You are given the choice of exiting or continuing FileDir.

Added the Web Download command, Alt+Shift+W, which lets you download files from a public web site.  FileDir prompts for a URL and inserts the [prefix](http://prefix) if no protocol is specified.  After running an external utility to extract links from the web page, FileDir presents them in a multiple selection ListBox for downloading to the current directory.  If the URL of a link does not end in a valid file name, FileDir creates a file name for the target on disk based on other characters in the URL.

Made the Refresh command, Period or F5, remember the focused item and currently tagged items.  Added the Control+S command to save tags in the current directory view, and Control+Shift+S to restore them.  This could be useful if you need to temporarily change which items are tagged.

Updating FileDir is now more convenient.  Use the Elevate Version command, F11, to download and install the latest version.  You are prompted for confirmation.  The installer is downloaded to the folder for temporary Internet files so it will be deleted automatically when Windows reclaims space in that folder.  The current FileDir version is then unloaded so that the installer can replace any files that were in use.  You can reload the updated version in the usual manner after installation, e.g., by pressing Alt+Control+F.

## Version 1.6

*Released January 20, 2007*

Pressing Enter on a file item now invokes the default action of its type, which is generally, but not always, the Open action.  For example, an application may have set the default action to Edit or Play instead.  The Context Menu, Shift+F10, lets you choose among available actions for the current file type/extension.

FileDir now automatically refreshes a directory view if you return to it from another window.  Thus, if you copy or move a file to a directory being viewed in another window, and then return to that window, the file will appear in its directory view.

Increased speed of FileFind command, Alt+Shift+F, when only the names, but not contents, of files are searched.  Made FileDir announce the number of items in a directory view when it is activated.  Modified the filter confirmation prompt so that it asks whether to clear a filter if no items match it.  Added the Current Time command, Alt+Semicolon, to query the current time and date.

A new capability permits FileDir to be invoked instead of Windows Explorer when an application asks Windows to open a folder view.  The result of the shortcut in the FileDir program group off the Start Menu has been extended to associate FileDir with folders as well as zip archives.  Another shortcut clears these associations, restoring the default behavior of Windows Explorer.

## Version 1.7

*Released January 26, 2007*

Fixed the Zip command, Shift+Z, failing when the target archive is located in another directory.  As before, you can test whether a file can be unzipped successfully by pressing Alt+U.  Use the new Unzip Password command, Alt+Shift+U, to set a temporary password for creating, extracting, or viewing zip archives.  In such cases, FileDir says the phrase "with password" to remind you that it is applying a password to the zip archive.  To clear the password, press Alt+Shift+U again and enter a blank space.

As before, you can use Control+C and Control+V to copy items from one folder to another.  Control+C copies the full paths of tagged files or folders to the clipboard, one per line (as plain text that may be reviewed with the Quote Clipboard command, Alt+Apostrophe).  Control+V copies paths listed on the clipboard into the current folder.  The new Paste Move command, Control+Shift+V, moves the originals rather than copying them.  This is equivalent to Control+X followed by Control+V in Windows Explorer.  FileDir no longer uses Control+X as the Cut Recycle command, because the differing behavior of that key from Windows Explorer could result in inadvertent deletion of files.

Since FileDir is a program designed to be generally available while running others, it offers a few, simple utilities not directly related to file management.  As before, the Evaluate command, Control+E, prompts for a mathematical expression, and then copies the result to the clipboard.  The new F12 related keys provide timer and alarm features (you may associate the number 12 with a clock).

Press F12 to start a timer.  FileDir prompts for the announcement interval and stop time.  The announcement interval , measured in seconds, is how often FileDir will announce the amount of time elapsed since the start of the timer, e.g., a value of 60 means to announce at minute intervals.  These verbal announcements occur regardless of what program is currently in the active window.  Use a blank or 0 value to run the timer without automatic announcements.  Press Alt+F12 at any time to check how much time has elapsed so far.  If a timer is already running, the F12 key pauses it.  If paused, F12 resumes.  Press Shift+F12 to stop the timer and hear the total time it was running.

In the dialog that prompts for the announcement interval, another field is the stop time.  A blank or 0 value means that the timer will run until manually stopped by pressing Shift+F12 or exiting FileDir.  Instead, a stopping point may be specified as a date and time.  The date and time components are each optional.  If a date is used, it must include at least the month and day, separated by the forward slash character (/) -- or equivalent for non-U.S. formatting conventions.  If a time is used, it must include at least the hour and minute, separated by a colon character (:) -- or non-U.S. equivalent.  If both date and time components are used, type the date, a space, and then the time.  Without a time, today's date is assumed.  A time may use either the military, 24-hour convention, or the AM/PM suffix (otherwise AM is assumed if the hour is less than 13).  Examples of valid date/time values are as follows: 2:00 PM 14:00 7/27 6:30 2007/7/27 6:30:15

When the stop time is reached, FileDir plays some chimes and ends the timer.  Such an alarm may be used either with or without intervening announcements of time intervals.  A timer runs independently of other FileDir operations, so you can continue working in FileDir while using this capability.

## Version 1.8

*Released February 1, 2007*

Fixed The Go to Parent Folder command, Backspace, not always working from an archive view when the .zip extension is associated with FileDir.  Note that if you set FileDir to be the default program for browsing folders on the computer, then choosing My Computer on the desktop will launch FileDir instead of Windows Explorer.  You can still launch Windows Explorer either by entering Explorer.exe at the Windows Start/Run prompt or by pressing WindowsKey+E.

Adjusted the optional JAWS configuration file to reduce extraneous speech (particularly with JAWS 8.0) when navigating among items in a directory view.  Specifically, the Text Out Delay in the Advanced Options dialog of JAWS Configuration Manager was raised from a value of 0 to 50 milliseconds (thousandths of a second).

The RecycleWithDelete setting is now remembered between FileDir sessions, and may be set via the general Options dialog, Alt+O.  As before, the Delete key recycles items according to the current setting, which may be toggled with Alt+Shift+R.  Regardless of this setting, the Shift+Delete combination deletes without recycling (like Windows Explorer).  Conversely, the new Control+Delete key always deletes and recycles.  This command was previously assigned to Control+X, but that assignment was subsequently removed because it works differently than the conventional Cut command, which for technical reasons, is not implemented in FileDir.

Fixed the Get FTP command, Shift+G, presenting lines of HTML rather than file names to download with some Internet settings.  Also stopped this command from inserting an extra slash character between a source directory and file, which could cause a download to fail.  Revised the technique for providing progress messages with both this and the FTP Put command, Shift+F.

For increased security, FileDir now prompts for the FTP Password and Unzip Password in edit boxes that hide their values.  FileDir also saves them between sessions in an encrypted form rather than as text with other settings in the FileDir.ini file.  These passwords may be saved either with the specific FTP or Unzip-related dialogs, or with the general Options dialog, Alt+O.

Added the OpenWith action to the Context Menu, Shift+F10.  This invokes the standard Windows dialog for associating a program with the current file type/extension.

## Version 1.9

*Released February 4, 2007*

Fixed the Options dialog, Alt+O, mismatching fields and values.  Modified the RenameWithWildcards command, Control+R, to confirm the intended action beforehand, and to automatically refresh the directory view afterward.

The FileDir setup program now checks whether the required .NET Framework version 2.0 is installed, and if not, permits the user to conveniently do so.

## Version 2.0

*Released February 7, 2007*

Fixed some shortcut files (.lnk extension) not being executed properly.  Fixed Refresh Folder command, Period or F5, producing an error when the current directory is empty.

Added features and key assignments to support conventional functionality of Windows Explorer and of JAWS, thereby easing a transition to FileDir as one's main file manager.  JAWS conventions now implemented by the scripts include saying selected (tagged) items with Shift+JAWSKey+DownArrow, as well as saying the position of the cursor in the current view with Alt+Delete.  Shift+Space also says the current selection, like TextPal.  This command is convenient for confirming selection before a batch operation, e.g., before copying or deleting multiple items.

New Windows Explorer conventions support the Shift key plus UpArrow, DownArrow, Home, or End when tagging items for a subsequent batch command.  Adding the Alt modifier is an enhancement for untagging instead, e.g., Alt+Shift+End untags from the current item to the end of the list.  To tag or untag the current item without changing focus, press Shift+NumPad5 or Alt+Shift+NumPad5.

Furthering use of the arrow keypad, the Control modifier facilitates navigation among the subset of tagged items, e.g., Control+DownArrow is equivalent to Shift+N for going to the next tagged item.  Alt+Home is a keypad synonym for Alt+B, going to the beginning file item, skipping over any preceding folder items.

FileDir's Context Menu, Shift+F10, has been strengthened to offer almost every choice available from that menu of Windows Explorer.  An action may now also be performed on multiple items, not just the current one.

The Quick Links feature as been extended to support .url as well as .lnk files, thereby letting you manage Internet favorites with FileDir.  As before, press Shift+Q to create a shortcut for the current file or folder item.  Press Alt+Shift+Q instead to create a link to an Internet resource.  FileDir prompts for a name and address after attempting to get default values from the current web page of Internet Explorer, if open.  To make this convenient retrieval more likely, ensure that the Address Bar setting is checked in the View menu of Internet Explorer.  The Web Download command, Alt+Shift+W, now also uses this mechanism for a default web address if the current value is blank.

As before, press either Control+Q or the Accent key to open the Quick folder, which may be navigated and maintained like any other.  To review or modify the settings of a .lnk file, you can use the new Properties command, Alt+Enter, which invokes the same dialog as Windows Explorer.  A .url file contains readable text in the .ini format, so you can easily access such settings, e.g., via the Sent to Text Editor command, Control+T.

## Version 2.1

*Released February 14, 2007*

Fixed names of folder items not being displayed in a view of a zip archive.  Also fixed Beginning File command, Alt+B or Alt+Home, not working in an archive view.

Use the Calculate Units command, number sign (#) or Shift+3, to convert between different units of measure, e.g., between metric and other units of distance, volume, weight, or temperature.  Pick the type of conversion from the list box and enter the input value in the edit box.  The output value is spoken and copied to the clipboard (and may be reviewed with the Quote Clipboard command, Alt+Apostrophe).  About 80 conversions are available as follows:

Acre to hectare Atmosphere to psi BTU/hour to watt Celsius to Fahrenheit Celsius to Kelvin Centimeter to inch Cubic ft to cubic m Cubic m to cubic ft Day to hour Day to minute Degrees to radians Fahrenheit to Celsius Fathom to meter Foot to inch Foot to meter Ft/sec to meter/sec Gallon (US dry) to liter Gallon (US dry) to quart (US dry) Gallon (US liquid) to liter Gram to ounce (avoirdupois) Gram to ounce (troy) Hectare to acre Horsepower (elec.) to watt Horsepower (metric) to watt Hour to day Hour to minute Inch to centimeter Inch to foot Kelvin to Celsius Kg/sqcm to psi Kilogram to pound Kilogram to ton (UK) Kilogram to ton (US) Kilogram to ton (metric) Kilometer to mile Kilowatt to watt Knot to mph Kph to mph Light-year to mile Light-year to parsec Liter to gallon (US dry) Liter to gallon (US liquid) Liter to pint (US dry) Liter to pint (US liquid) Meter to fathom Meter to foot Meter to yard Meter/sec to ft/sec Mile to kilometer Mile to light-year Minute to day Minute to hour Minute to second Mph to knot Mph to kph Ounce (avoirdupois) to gram Ounce (troy) to gram Parsec to light-year Pascal to psi Pint to liter (US dry) Pint to liter (US liquid) Pound to kilogram Psi to atmosphere Psi to kg/sqcm Psi to pascal Quart (US dry) to gallon (US dry) Radians to degrees Second to minute Square cm to square in Square ft to square m Square in to square cm Square m to square ft Ton (UK) to Kilogram Ton (US) to Kilogram Ton (metric) to Kilogram Watt to BTU/hour Watt to horsepower (elec.) Watt to horsepower (metric) Watt to kilowatt Yard to meter

Conversions may be added, modified, or deleted by editing the Convert.txt file in the FileDir program folder.  A new installation of FileDir will replace this file, however, so custom changes would need to be manually backed up and restored.

## Version 2.2

*Released February 21, 2007*

Modified the installer so that assignment of the system-wide hot key for launching FileDir, Alt+Control+F, is optional.  Uncheck the appropriate setting to prevent the assignment.  A FileDir shortcut on the Windows desktop is still created.

Adjusted the optional JAWS scripts so that the top item in a directory view is reliably read by the SayLine command, JAWSKey+UpArrow.  This command is also more succinct since it no longer announces the position of the current item in the list, e.g., saying "eleven of 27."  If such information is desired, press the dedicated JAWS command for position information, Alt+Delete.  The same query is performed by FileDir's Percent Through command, Shift+5 (%).

Made the dialog for choosing a folder (e.g., when copying or moving files), return to the edit box if an invalid path is entered and you choose not to create it.  To cancel the dialog instead of specifying another path, press Escape.

Since FileDir is a Multiple Document Interface (MDI) application, Control+Tab cycles to the next open window, Control+Shift+Tab does the reverse, and Control+F4 closes the current window.  As before, F4 is an enhancement to pick an open window from a standard ListBox.  Additionally, the Windows Open command, Shift+W, lets you hear the titles of all windows without changing focus.  Duplicate keys have now been added to support FileDir operations from the numeric keypad:  Alt+RightArrow to go to the next window, Alt+LeftArrow to go to the previous one, and Alt+NumPad5 to say available windows.

## Version 2.3

*Released March 1, 2007*

The What command, invoked with the question mark, now extracts and speaks text of any size from the current file item -- it is not limited to 20K.  Thus, you could press question mark to identify or read a large .doc or .pdf file.  Since a setting of no punctuation may be preferred for such reading, the optional JAWS scripts now include a toggle to change speech between all and no punctuation.  Use the JAWSKey (Insert with the desktop keyboard layout) combined with the grave accent key at the top left of the main keypad (U.S. keyboard).  The JAWS SayLine command, JAWSKey+UpArrow, now spells the name of the current list item if pressed twice quickly in succession.

Items in an archive view now appear with path information so you know what directory structure would be created by the Unzip command, Shift+U.  As before, you can press Control+U instead to unzip all items into a single folder -- without subfolders being created.  Internally, a zip archive uses the forward slash character (/) rather than backslash (\) to separate directory names.

If a shortcut in the FileDir program group is used to associate directories generally with FileDir, the Recycle Bin option on the Windows desktop will no longer work.  This is because the Recycle Bin is a "virtual folder" rather than a standard one.  A new FileDir command has therefore been introduced to launch the Recycle Bin.  Press Control+B to go there for recovering deleted items.

Use the new Play List command, Control+Shift+L, to create a .m3u file with references of tagged items to play sequentially.  Types may include .mp3, .wav, or .cda (the extension of a track on a standard audio CD).  FileDir prompts for the name of the play list to create, defaulting to PlayList.m3u in the current directory.  Focus is then placed on that file (if in the same directory), so you can simply press Enter to execute the play list.  Note that if you want to play tracks on an audio CD, however, you need to save the play list in another directory that permits the creation of new files.

## Version 2.4

*Released May 8, 2007*

Fixed the commands that change drives not remembering the last directory viewed on the drive.  Now the Open Drive command, Alt+Shift+O, and specific drive commands, Alt 1 through Alt+9, open either the root directory or last directory viewed.  The Go to Folder and Open Folder commands, Control+G and Control+O, behave similarly if a drive letter and colon are entered without additional path information.

Reset the Text Out Delay setting to zero in the JAWS configuration file, since a higher number suppresses the guessing of names when in the FileDir dialog for specifying a directory.  The trade off is that JAWS speech will sometimes be repetitive when navigating a list of files or folders.  A user can raise the JAWS setting to balance these considerations according to personal preference.

Made Control+C, Control+X, and Control+V work like Windows Explorer.  File and folder paths are placed on the clipboard, not as plain text, but in the binary format that now facilitates file transfers between FileDir and Explorer views.  For a plain text list of paths instead, press Alt+C, or Alt+Shift+C for names without the preceding parent folder.

Use the Zip List command, Control+Shift+Z, to create or update a zip archive based on a list of files or folders in a text file.  For example, the file backup.lst would contain the full path of the target zip archive as the first line of text.  Subsequent lines would contain file or folder names to be added to the archive.  Paths are not needed before these names if they are in the same directory as the archive.

As before, Control+F4 closes the current window.  A new command, Control+Shift+F4, closes all windows except the current one.  This may be useful if you have opened a lot of windows, making it challenging to choose one of particular interest.  The Windows Open command, Shift+W, now says the number of windows open before listing their titles.

As before, Control+Slash opens a command prompt in the current directory.  Now Alt+Slash opens the directory in Windows Explorer.  The optional JAWS scripts support Control+Backslash and Alt+Backslash as synonyms for these commands for consistency with the "Homer editor interface."  This is part of a JAWS scripting toolkit available as an executable installer, kitsetup.exe, or as a zip archive, kitsetup.zip

## Version 2.5

*Released May 11, 2007*

Fixed the Zip List command.  Added the Manual Options command, Alt+Shift+M, for adjusting FileDir settings directly in a text editor.  With the optional JAWS scripts, made Control+Equals a synonym of Control+E for the Evaluate command (for consistency with the Homer interface).

Doubled the number of special folders available via the Open Special Folder command, Control+Shift+O.  You can now have greater control over your computer by conveniently examining and managing the following 35 folders as needed:

Administrative Tools Application Data Common Administrative Tools Common Application Data Common Desktop Common Documents Common Favorites Common Files Common Programs Common Start Menu Common Startup Common Templates Cookies Desktop Favorites Fonts Internet Cache Internet History Local Application Data My Documents My Pictures MyMusic Network Neighborhood Printer Neighborhood Program Files Programs Recent SendTo Start Menu Startup system32 Temp Templates UserName WINNT

## Version 2.6

*Released June 12, 2007*

Fixed the Yield on Drive command, Control+Shift+Y, reporting megabytes instead of gigabytes.  Fixed the Start Timer command, F12, announcing elapsed time every 60 seconds when 0 was specified for the announcement interval.  Fixed edit boxes within dialogs not always selecting text when receiving focus (such selection is efficient for typing a new entry that automatically replaces the previous one).

Fixed pasting in FileDir causing a runtime error if no files were found on the clipboard.  Fixed files copied to the clipboard not being available for pasting by other applications after FileDir is closed.

For consistency with the Homer interface (multiple JAWS script sets that give a consistent command structure to various applications), assigned Alt+Shift+C for configuring options of FileDir.  This dialog is still available with Alt+O as well.

Made clipboard-related commands more powerful and convenient.  The revised interface is described in the following exerpt from the documentation.

Like Windows Explorer, Control+C, Control+X, and Control+V copy, cut, and paste file or folder items between the current directory and clipboard.  FileDir enhances these commands with a plain text format in addition to the binary "drop list" that Windows Explorer uses to facilitate drag and drop transfers with a mouse.  Since the clipboard can actually hold multiple formats at the same time, FileDir creates both a binary and a text format when copying with Control+C or cutting with Control+X.  The text format is simply a list of file or folder paths, one per line.  Thus, paths on the clipboard are simultaneously available both to applications like Windows Explorer that look for the binary format, and applications like Notepad that look for plain text.

When pasting, Control+V recognizes the text format as well as the binary one.  Since the text format does not indicate whether files had been copied or cut to the clipboard, this command copies, rather than moves, the originals when only text format is found.  With either format, you may ensure that the originals are copied with Alt+V, or that they are moved with Alt+Shift+V.

Use the Copy Append command, Alt+C, to add items to the clipboard in both binary and text formats.  This lets you build a list on the clipboard from files in different directories.  It also lets you build a list by pressing Alt+C when focused on each item of interest, rather than first creating a set of tagged items and then copying them as a batch.

To put a list of file names on the clipboard without preceding paths, press Control+Shift+C.  To hear what files are on the clipboard, use the Quote Clipboard command, Alt+Apostrophe.  Before saying each path, FileDir says "Path drop list" if it finds this binary format.  Otherwise, FileDir only speaks text format -- other binary formats on the clipboard are not interpreted.

## Version 2.7

*Released June 26, 2007*

Fixed a corrupt zip archive being created when its location was in a subfolder of the current folder.  Fixed Home, End, PageUp, and PageDown not working with the JAWS cursor in the optional scripts.

Enhanced the wild card capability of filters.  Previously, a * character could be at the beginning or end of a pattern, or both, but not in the middle (a limitation of the SQL parser built into the .NET Framework).  This restriction has been programmed around, thus allowing a pattern such as the following: calendar*.doc As before, multiple, alternate filters may be separated by a | character, e.g., calendar*.doc|*bill*

As before, Shift+T says the type of the current item in the Windows registry, as well as its attributes such as ReadOnly, Hidden, or System.  A new command, Control+Shift+T, shows all "extended properties" of a file or folder item that are available to Windows Explorer.  Depending on the type, 32 possible properties may be examined as follows:

Name Size Type Date Modified Date Created Date Accessed Attributes Status Owner Author Title Subject Category Pages Comments Copyright Artist Album Title Year Track Number Genre Duration Bit Rate Protected Camera Model Date Picture Taken Dimensions Episode Name Program Description Audio sample size Audio sample rate Channels

## Version 2.8

*Released July 22, 2007*

Fixed a zip archive becoming corrupt if its target name was created in a subdirectory whose contents were being zipped.  Fixed being unable to move a zip archive just after it was created.

Adjusted the optional scripts so that JAWS says the first item of a menu when it is opened.  Also changed the JAWS configuration file so that a list box does not say selection state before speaking an item.  This prevents unnecessary verbalization of state changes in a directory view, at the cost of no state information being automatically spoken in the multiple selection list box of the Web Download command, Alt+Shift+W.  In that command, stopped a couple of PowerBASIC message boxes used in debugging from appearing.

Changed the output of the Type Extended command, Control+Shift+T, and Yield in Operating System command, Alt+Shift+Y, from a message box to a read-only, multiline edit box with all text selected by default.  This permits copying and pasting to the clipboard.

Made FileDir ignore blank lines in a ZipList definition file.  Modified dialogs with multiple list or field values so that they indicate the number of values at the end of the window title enclosed in parentheses.

Added three commands:  Iterate Processes, Network Connections, and Batch Mail.  Use the Iterate Processes command, Alt+I, to list all processes currently running on your computer.  Each item displays the executable name without extension, followed by the title of its main window if available.  Buttons let you choose whether to activate a process (only possible if it has a window) or terminate it.  If Terminate is chosen, FileDir first sends a request for the process to close, and if that fails, asks whether to try to force it.  You are then returned to the list of processes in case you wish to examine the next one.  End this dialog either by activating a process or choosing Cancel (same as Escape).

Press Alt+Shift+N to manage network connections.  A dialog lets you connect, disconnect, or restore mappings between physical storage and logical drives.

Use the Batch Mail command, Control+Shift+B, to individually send a message to multiple recipients (please do not use this for spam).  FileDir prompts for a text file that defines a batch mail operation.  The first nonblank line is assumed to be the subject of the message.  The next nonblank line is the full path of a text file that contains the body.  Each subsequent line that contains an @ symbol is the address of a recipient.  Here is an example definition:

[Content of Batch.eml File] This is the subject line C:\My Documents\Body.txt

[jane@doe.com](mailto:jane@doe.com) "John Doe" <[john.doe@mail.net](mailto:john.doe@mail.net) [End of Content]

Before sending a batch email, configure FileDir options for LogInUserName, Password (stored in an encrypted form), SenderAddress, and OutGoingServer (e.g., outgoing.verizon.net).  Test the command by sending yourself mail first.  This command only works with common SMTP protocol settings.

## Version 2.9

*Released November 1, 2007*

Fixed not being able to zip a subfolder of the root directory.

As before, Alt+Period tags all files, but not subfolders, in the current directory view.  A new command, Alt+Shift+Period, tags duplicate files -- any file with the same content as a prior one in the list.  This may be useful for deleting after downloading files, where some are the same except for their name or date.

As before, Alt+P says the full path of the focused file or folder item, and Alt+Shift+P copies it to the clipboard.  To copy its short path instead, press the Tilde key (Shift plus the Grave Accent at the top left of the main keyboard).  A short path contains no spaces and uses a suffix of a tilde symbol (~) and a number to abbreviate file or folder names.  This may be useful when pasting into a command line, since more characters and surrounding quotes are usually needed otherwise to specify a file.

Enhanced ways of choosing a directory for greater convenience and efficiency.  The Current Windows command, F4, now lists names of open directories without their preceding paths, thus making arrowing through the list less verbose and permitting initial letter navigation to a directory of interest.  Press Shift+F4 to hear what directories are open without invoking the dialog to choose one from a listbox.

The dialog for choosing a directory target -- e.g., in the Open, Copy, or Unzip commands -- now includes a row of buttons that present listboxes of choices.  You can pick from one of three lists:  directories open in current windows, those opened during this FileDir session, or those with shortcuts in the Quick folder.  To create a quick shortcut for a directory, press Shift+Q when it has focus.

## Version 3.0

*Released December 10, 2007*

Fixed the What command, Question Mark, not verbalizing files over 20K in size when using JAWS.  Fixed a root directory (e.g., C:\) displaying as blank in a list of current windows or recent folders.

Made the delete confirmation dialog list the items that would be deleted.  Modified Alt+R to list recent folders rather than shortcuts.  It lets you pick any folder or zip archive opened since the start of the current FileDir session -- with the most recent shown first.  Added a button to list special folders in the dialog for choosing a directory (e.g., the one after Control+O to open or Shift+C to copy).  That dialog now has buttons for current, recent, quick, or special folders.  Added the Window Toggle command, Shift+W, for switching back and forth between the two most recently opened windows.

Added settings to the Configuration Options dialog (Alt+Shift+C).  Setting DirsBeforeFiles to N (for No) causes files to be listed before subfolders in a directory view.  Setting ZipOpener to N causes zip archives to be opened by the default program associated with that extension (e.g., WinZip), rather than by FileDir, when Enter is pressed on a zip archive with focus.

Reorganized and extended equivalence between "open" and "go to" commands.  An open command creates a new directory view whereas a go to command replaces the current one.  Control+O is Open Folder;  Control+Shift+O is Open Special Folder;  and Alt+O is Open Drive.  Substitute the G key for go to commands.  Thus, Control+G is Go to Folder;  Control+Shift+G is Go to Special Folder;  and Alt+G is Go to Drive.  Control+Q opens the Quick folder, whereas the Grave Accent key (top left of the main keyboard) goes to it.

As before, Recycle with Delete, Alt+Shift+R, is a toggle that determines whether deleted items are copied to the Recycle Bin.  Turning off this setting increases efficiency since there is no delay for items to be copied.  Now this setting also makes directory navigation more efficient by discarding windows that are no longer needed.  Three pairs of commands are affected that perform an open or go to operation depending on whether the Shift key is used:  Enter for a subfolder with focus, Backspace for the parent folder, or Backslash for the root folder.  By default, The shifted version does a go to, requiring conscious effort for this more destructive version that replaces the current view rather than creating a new one with open.  If Recycle with Delete is off, however, then the roles of these keys are reversed -- e.g., Enter goes to a subfolder, whereas Shift+Enter opens it (similar to how Shift+Enter opens a new window when pressed on a link in Internet Explorer).

Two new commands may be particularly helpful to users of the Victor Stream or similar devices.  Control+Shift+U unzips to a folder with the same name as the zip archive with focus.  For example, FileDir would propose a path ending in mag0712 if focused on mag0712.zip -- thereby making it convenient to organize Daisy books in separate subfolders, as recommended.  Use the Volume Format command, Control+Shift+V, to format a disk or storage card.

The Windows Control Panel command, Control+Shift+W, launches Control Panel for configuring Windows.  Besides being a convenient hot key, this command may be needed, for technical reasons, as an alternative to navigating to Control Panel via the Windows Start Menu if you have set FileDir instead of Windows Explorer to generally open folders (an option in the FileDir program group of the Start Menu).

The System Access screen reader, as well as JAWS or Window-Eyes, is now supported with enhanced verbalization:  extra messages by FileDir beyond the default verbosity of the screen reader in use.  Such messages may be turned off with the new Extra Speech Toggle, Control+Shift+X.  They are then redirected to a log file (re-initialized at the start of a FileDir session), which may be reviewed with the Alt+Shift+X command in the text editor that has been configured for use.  The default setting for that editor has been changed from TextPal to EdSharp

FileDir compatibility with Windows Vista has been improved by locating data files that are created or modified after installation in a subfolder of Documents and Settings rather than Program Files.  Quick shortcut or URL files already created would need to be manually copied to the new location, e.g., from C:\Program Files\FileDir\Quick to C:\Documents and Settings\Owner\Application Data\FileDir\Quick

The installer for FileDir now compiles its code from "Intermediate Language" to a "native image" in the "Global Assembly Cache" of the .NET Framework.  This significantly speeds up initial loading and execution of a FileDir session.  The Elevate Version command, F11, now compares the currently running version with the web server, indicating whether a newer version is available.

## Version 3.1

*Released January 14, 2008*

Fixed conversions to text not working due to an inconsistent location for the temp file.  Fixed the Manual Options command (Alt+Shift+M) not finding the configuration file (FileDir.ini).

As before, Control+Shift+M initiates a mail message with tagged files as attachments.  If no items are tagged, FileDir now both attaches the current file and includes its text in the message body.

As before, Control+Shift+P copies the full paths of all items below a subfolder item in the directory hierarchy.  As an enhancement, after determining what file extensions are present, FileDir prompts for which ones to include in the resulting list.

Strengthened the Web Download command (Alt+Shift+W) so that it works like the one in EdSharp.  Many hot keys are available for navigating and choosing files to download.  Target names on disk are made unique in case different links end similarly, e.g., with default.htm.  Duplicate files may subsequently be identified and deleted with the Tag Duplicate Files command (Alt+Shift+Period).  This command runs much faster than before.  Other list-based dialogs enhance navigation like Web Download, e.g., Open Drive (Alt+O) and Alternate Menu (Alt+F10).

New commands include the following.  Control+Shift+I renames files to the initial line of text inside them (if found), which is often a convenient way of making the name of a file the same as the title of the document inside (e.g., useful after downloading files with cryptic names).  Control+Shift+Period tags files that match a regular expression you specify.

FileDir now supports the concept of a "virtual folder" that does not exist as a physical directory on disk.  A virtual folder is defined by a path list in a text file.  It contains the full paths of files or folders, not necessarily in a single directory, but in any directory and on any drive.  You can create such a file in a text editor, or with the help of FileDir commands like Path List, Control+Shift+P, and Export Clipboard, Alt+Shift+E.  Press Alt+Shift+O to open a virtual folder definition in a new window, or Alt+Shift+G to go to it in the same window.  In general, you can then process its items as if they were in the same directory.

## Version 3.2

*Released February 18, 2008*

Fixed various visual aspects of menus, dialogs, and the status bar.  Fixed the Context Menu, Shift+F10, producing an error if no "verbs" were found in the Windows registry for the extension of the file with focus.  Fixed the Quick Folder command (Control+Q or GraveAccent) referring to an old location.  Used a more reliable method of detecting whether the Window-Eyes screen reader is running.

Enhanced list-based dialogs with filter and order commands.  Control+F sets a filter to restrict what items are shown via wildcards (* to match any sequence of characters or ? to match a single one).  For example, you could browse replace-related commands in the Alternate Menu, Alt+F10, by pressing Control+F after invoking that list and then entering *replace* as the filter expression.  Control+Shift+F clears the filter so all items are shown again.  The order of items may also be changed:  Alt+A for alpha order, Alt+Shift+A for reverse alpha order, Alt+D for default order, or Alt+Shift+D for reverse default order.

FileDir windows may now be visually organized according to common MDI (multiple document interface) patterns.  The Window menu includes the following commands:  Arrange Icons (Alt+F11), Cascade (Control+F11), Tile Horizontal (Alt+Shift+F11), and Tile Vertical (Control+Shift+F11).

Use the new Environment Variables command, Control+E, to review or change such settings of Windows.  Choose those of the current process, user, or system as a whole.  Jump quickly to a particular variable based on its initial letter, e.g., Alt+P for the PATH setting that determines where Windows searches for an executable file that is not found in the current directory.  Changes to process settings affect the current session of FileDir, but not the next time it is run.  User settings take effect when you log in again.  System settings take affect when you restart the computer.

## Version 3.3

*Released June 27, 2008*

FileDir increases support for Window-Eyes 7.0, which is now available as a public beta at [GWMicro.com](http://GWMicro.com)

The installer option for JAWS scripts is now unchecked by default.  To check it, down arrow and press Spacebar.  There is a new option to install a Window-Eyes script package, which is also unchecked by default.  The optional scripts and set files to fine tune Window-Eyes speech are in an early stage, so I invite feedback and suggestions to improve them.

When FileDir is already open, and you open a folder with it from another program, FileDir should now reliably become the active application window.

## Version 3.4

*Released October 20, 2008*

Improved the optional script package to fine tune speech when using Window-Eyes.  Fixed the installer for the JAWS scripts so that it works with version 10.

Strengthened the error reporting system so that an unexpected event now results in a dialog with options to email the report, copy it to the clipboard, or exit FileDir.  To continue work without further action, press Escape to cancel the dialog.

As before, the copy, move, or paste commands prompt whether to overwrite existing folders and files.  You are informed whether the date of a target with the same name is older, newer, or current and whether its size is smaller, larger, or equal.  You can choose to keep all targets with the same names, replace them, or replace them only with updated source items.  A bug has been fixed that affected file comparisons after the first duplicate name was found in a target folder.

A new option lets you increment source names to eliminate conflicts.  This is helpful when files with the same names contain essentially different content rather than different versions of the same content.  For example, if the file ReadMe.Txt exists in both the source and target folders, the source would be copied to the name ReadMe_01.txt instead.  You might then use the Tag Duplicate Files command, Alt+Shift+Period, to tag and then delete files that actually have identical content.

## Version 3.5

*December 24, 2008*

Added the Extract with Regular Expression command, Control+Shift+E.  This is similar to Append to Clipboard, Shift+A, except that you are prompted for a regular expression, and then only matches in tagged files are copied to the clipboard.

## Version 3.6

*March 3, 2009*

The unzip commands are now broader, unarchive commands that work with almost any archive format, including .rar, .tar, .gz, .bz2, .chm, .cab, and .wepm (a Window-Eyes script package that is the same format as .cab).  FileDir does this with the free 7Zip utility behind the scenes, which is also available independently at [7zip.com](http://7zip.com)

Although any archive may be viewed or extracted, it is still the case that only a zip archive may be created or modified.

The What command, invoked with a question mark, now says the number of items in an archive or subfolder before saying their names.  As before, the Output Text command, Shift+O, converts other file formats to text.  It now does this with an updated conversion tool (GetText.exe).

Inquire Differences, Alt+Shift+I, is a new command for comparing files in two folders.  The current folder is considered the source.  You are prompted for a target folder.  FileDir generates a report in structured text format and prompts you for where to save it.  The default name is Report.txt in the current folder.  The report contains three sections:  common target files, missing target files, and additional target files.  The first section lists target file names that also exist in the source folder, and indicates whether each is newer, older, or current (a time stamp comparison), as well whether it is larger, smaller, or equal (a size comparison).  The second section lists file names that are missing in the target folder.  The third section lists additional file names found in the target folder.

For maximum functionality of FileDir under Windows Vista, you may wish to configure it to "run as administrator."  One way of doing this is by modifying the FileDir shortcut on the desktop.  Press Alt+Enter to open its properties, choose the Advanced button, and mark the checkbox to require administrative priviledges.  Otherwise, for example, the ability to view or change files under the directory tree C:\Program Files will be considerably restricted.

## Version 3.7

*March 29, 2009*

I am pleased to associate my open source projects with the "Raising the Floor" initiative, located on the web at [RaisingTheFloor.net](http://RaisingTheFloor.net)

This is the broadest community initiative I know on technology access regardless of disability or economic position.  participation is a way of enabling human potential at an international level.

The spirit is hopefully expressed in the latest improvements to EdSharp and FileDir, which make significant improvements in international support, help options, and 64-bit compatibility, among other areas.

Additional help options increase ways of learning these applications through both study and discovery.  Control+F1 is a new command that toggles a key describer mode in which pressing a key describes its action.  Switching to another application window also turns off the mode automatically.

In general, the wording of command names in EdSharp and FileDir has been made more consistent, thereby aiding memorization.  As before, complete documentation is available in your default web browser with F1, and a summary of hot keys is available with Alt+Shift+H.  The Alternate Menu command, Alt+F10, now shows descriptions of commands as well as their names and hotkeys.  As before, you can filter what commands are shownin the listbox, e.g., press Control+F for filter, type the *copy* string, and press Enter to show only commands related to a copy operation.  Press Control+Shift+F to clear the filter, showing all commands again.

Recent changes were made for compatibility with 64-bit Windows.  An exception, however, is that the JAWS scripts to refine speech should be manually installed on 64-bit Windows at present, rather than by marking the checkbox at the end of installation.  To do this, choose the Explore Settings option from the JAWS program group of the Windows Start Menu to find the user script folder, and then unarchive the file called ed_scr.zip or dir_scr.zip from the appropriate program folder, e.g., C:\Program Files\FileDir\dir_scr.zip

As before, when an archive file has focus in FileDir, pressing Enter presents a view of its items that is similar to a directory view.  You can now choose to open the archive with another program instead by pressing Shift+Enter.  This runs the default program associated with the file extension in the Windows registry, e.g., WinZip or WinRar.

A new command, Alt+Shift+F4, restarts Windows after prompting for confirmation in a standard message box.

## Version 3.8

*April 8, 2009*

The free, open source screen reader for Windows called Nonvisual Desktop Access, NVDA, is now supported with direct speech messages, just like JAWS, System Access, and Window-Eyes.  NVDA is available either as an installer or portable version from [nvda-project.org](http://nvda-project.org)

The Recent command, Alt+R, now prompts whether to show recent folders opened in FileDir, or recent shortcuts that Windows automatically creates in the special folder called Recent.  These are shortcuts to files or folders that you opened in almost any application.

Web Client Utilities, Alt+Shift+Space, is a new command for tasks that conveniently retrieve information from web sources.  The collection of 35 utilities is described in a dedicated section of documentation.

When navigating the menu system, a tooltip about the current menu item is now displayed on the status line.  This is the same summary information that appears in each list item of the Alternate Menu command, Alt+F10.

The installer for optional JAWS scripts is now compatible with 64-bit versions of Windows.

## Version 3.9

*January 14, 2011*

Improved detection of and conversion among file encodings by incorporating the Encoding utility that is separately available as Encoding.zip

The Query Encoding command (Shift+2) now detects almost any file encoding, not just forms of Unicode.  It uses the same algorithm as Mozilla Firefox, which is usually correct, though not always.

Convert Encoding (Control+3) is a new command for converting a text file to a different encoding.  A list of nearly 100 encodings is offerred.  A few are unofficial terms with special meaning.  UTF-8B means UTF-8 encoding with a byte order mark (BOM) at the beginning.  UTF-8N means UTF-8 without a BOM.  ASCIIFY means 7-bit ASCII except that an attempt is made to substitute ASCII characters or words that are equivalent in meaning to characters found with code points above 127.  DEFAULT means the default encoding or "code page" of the computer in use, e.g., Latin1 or CP1252.

Additional encoding support is made possible by incorporating the Encoding.exe utility, distributed in the  WebClient subdirectory of the FileDir program directory.  This utility is also available separately as Encoding.zip

Added support for Microsoft Office 2007 file formats, which have extensions similar to prior versions except for an additional 'x' character, e.g., .docx for a Word document, .pptx for a PowerPoint presentation, or .xlsx for an Excel spreadsheet.  This affects the What command (invoked with the question mark symbol), the Output to Text command (Shift+O), and the Append Text to Clipboard command (Shift+A).  This support requires the installation of a Microsoft "filter pack," described on the web page [microsoft.com](http://www.microsoft.com/downloads/en/details.aspx?familyid=60c92a37-719c-4077-b5c6-cac34f4227cc&displaylang=en&tm)

The direct download link for 32-bit Windows is [filterpackx86.exe](http://download.microsoft.com/download/b/e/6/be61cfa4-b59e-4f26-a641-5dbf906dee24/filterpackx86.exe)

and the one for 64-bit Windows is [filterpackx64.exe](http://download.microsoft.com/download/b/e/6/be61cfa4-b59e-4f26-a641-5dbf906dee24/filterpackx64.exe)

An option at the end of the FileDir installer lets you install this by simply marking a checkbox.

Sped up time for subsequent invocations of FileDir after the  initial one.  Improved the optional JAWS scripts for FileDir so that titles of top-level windows are more reliably  read.

## 27 September 2026 -- setup fixes

- **Setup.** The Results box at the end of setup is titled "FileDir Setup Results", and the finish page uses the Homer wording: the verb first, no "recommended", and "Launch FileDir (desktop hotkey ...)". The JAWS scripts and NVDA add-on have a box each, JAWS first. Under kit 1.43.20 the script behind them also finds the right folder: it had been naming the app "scripts", and so installed nothing.

## 26 September 2026 -- built with HomerDev 1.43.19

- **The kit's tools carry the day's fixes.** `scripts\tidy` keeps a file where the project says it lives and untracks only what RepoFiles.txt leaves out; `scripts\check` reads keys and access letters without false alarms, reads only the project's own files, and never waits for a key; and `scripts\release` publishes a draft and confirms the release is GitHub's latest before calling it published.
- **The grave accent key is unchanged.** The kit now gives the key to speech -- volume, rate and punctuation -- in apps that have speech commands. FileDir has none, so Grave still goes to a quick folder and Shift+Grave still copies the short path.

## 26 September 2026 -- brought up to HomerDev 1.43.12

- **The installer is written to the top of the project**, where the kit's release script looks for it. The release that day stopped with "FileDir_setup.exe not found" because the installer was in exec.
- **The kit's scripts under their plain names.** The build refreshes check, push, release, tidy, unpushed, finish and installCommon into scripts and deletes the old checkHomerApp, gitPush, gitUnpushed, homerFinish, homerInstall, homerTidy and tagRelease copies. FileDir's own install scripts and the installer use installCommon.cmd, the shared half of every install script; under its old name it would soon have stopped being refreshed, and every install script would have stopped with "missing".
- **The timer commands have no keys.** Start Timer, Stop Timer and Timer (Say Timer) stay on the Misc and Query menus, but their Alt+Control+T, Alt+Control+S and Alt+Control+Y keys are gone: Alt+Control keys belong to Windows desktop shortcuts, and the kit's check refused the release over them. The hotkey reference lists them as having no key.
- **The installer finds the kit wherever it is.** The build passes the kit folder to Inno Setup, and the include of HomerComponents.iss follows it, rather than naming C:\HomerDev.
- **Tidier repository.** The copies of the kit's classes and the root tagRelease files are removed from the top of the project; git records buildFileDir.cmd, buildFileDir.ps1 and FileDir_setup.iss under their current capitals; and `.gitattributes` keeps the Homer CRLF line endings as they are, rather than converting them.

## Version 5.0.135

**The walks take the Homer pattern of nine.** 00 Overview and Table of Contents, 01
Install and Launch, 02 User Interface Concepts, 03 Key Patterns, three tasks --
04 Open a Folder and Find a File, 05 Tag Files and Copy Them, 06 Play a Page's
Media in the Homer Player -- then 09 Glossary, 10 Conclusion and 11 More
Information. The earlier two walks were regrouped into these, nothing dropped;
the concept walks, the glossary and the summaries are new, and every recap is
two voices. The audio is named like a chapter, 04_Open_a_Folder_and_Find_a_File.mp3,
and the build speaks any walk whose audio is missing or stale. Needs HomerDev
1.52.3.

## Version 5.0.86

*September 2026*

**The Results box now reports what the installation DID, and nothing else.**

It used to list every component whether or not the installation had touched it,
so ten lines saying "installed" hid the one line that had changed. Each
component script now writes a single plain sentence to an actions file when it
installs, updates, reinstalls or fails, and those sentences are the box. A
component that was already there and needed nothing is not mentioned. When
nothing at all needed doing, the box says so in one line.

The full picture -- every component, where it is and which version -- still goes
to the log on every run. That is what a support conversation needs, and
technical detail belongs in a file rather than in a box somebody is reading.

The JAWS script line follows the same rule. Its log is written under the user
profile and survives from one installation to the next, so its mere presence
proved nothing; the installer now notes when that file was last written before
the finish page runs, and reports the scripts as installed only when the file is
newer afterwards.

**The Reinstall checkboxes now reinstall.**

Ticking Reinstall did nothing at all. The installer ran each component script
with no arguments, and every script begins by probing for what it installs, so
each one found the copy already there and returned without doing anything. The
Reinstall entries now pass the word "reinstall" to the script, and each script
acts on it: winget is given --force, which it needs before it will run an
installer for a version it has already installed, and pip is given
--force-reinstall for the same reason. Setting FILEDIR_REINSTALL=1 does the same
thing for anyone running a script by hand.

The PDF reader had no Reinstall entry at all. Its label offered one, but the
only entry on the finish page appeared when the reader was missing, so a reader
already installed could never be repaired from there. It has an entry now.

**The console says less.** Every install script now writes short plain sentences
to the screen -- "Installing Pandoc, about 100 MB", "Reinstalling mpv", "Done" --
and sends commands, exit codes and tool output to the log. The mpv script had
been reading out every folder it probed.

Dropped "(installed)" from the Reinstall labels. A box offering to reinstall
something has already said the thing is installed.

Fixed a quiet fault in the media tools script. It captured an exit code inside a
parenthesised block, where a command's result is substituted when the block is
read rather than when it runs, so the code tested was the one from before the
command. Every branch is a label now.

**A dialog title was being spoken three times.** Pressing Shift+U to unarchive
opened a window called Input, and JAWS said "Input", then "Input", then "Input".

Two habits in the dialog code caused it. Every custom dialog was shown with no
owner, and then pulled to the front by calling SetForegroundWindow from its own
Shown handler. An unowned dialog is a separate top-level window, so opening one
reads as leaving the program and arriving somewhere else; forcing it to the
front a second time, after Windows had already put it there, raises another
window event, and a screen reader announces the title again on each.

Every dialog now belongs to the window it was opened from, and nothing forces
the foreground. That fixes a second thing quietly: a dialog set to open centred
on its parent had no parent, and centring on a parent that does not exist
silently means centring on the screen.

Removed speech that repeated a control the screen reader had just read. The
Current, Recent, Quick and Special buttons in the folder dialog each announced
their own name after being pressed, and the Chat with AI and Chat about File
commands announced their name immediately before opening a window with that
same name as its title.

The rule these follow: a screen reader announces window titles and focused
controls by itself. The program speaks only what the reader cannot know --
progress through a long job, a count, a result, or a refusal.

**Play Queue, a media player inside FileDir.** Press Control+Shift+Q. It plays
exactly what Play List plays -- tagged files, the play list or media file you
are on, or the media links inside the document you are on -- but the list stays
in FileDir rather than moving to the player.

Play List has not changed. It hands everything to mpv and steps out of the way,
which is the right shape for starting something and walking away. Play Queue is
for the other case: a list worth steering.

Two things make it worth having. The tracks carry the names they came with, so a
page of podcasts reads as "Episode 214: The Winter Reading List" rather than
ep214_final_mix_v3.mp3. And the player has no window at all, so nothing takes
the foreground and nothing has keys of its own: every key belongs to the dialog,
and there is never a question of which window is listening.

The dialog is built from Lbc primitives and follows the shape urlFido,
HomerScribe and DbDo already use, rather than inventing one for media: ordinary
controls in the order they are used, related ones banded onto a row, a different
Alt key on every one, a sentence of description on each that the status line
shows and the Help button lists, and the standard Use configuration box before
the button row.

The first design gave the player a dozen Alt+Shift keys taken from a web player.
That was the wrong instinct twice over: it asked the person to learn a key space
instead of pressing a button, and it ignored twenty years of dialogs that had
already settled the question. Now Play or pause, Stop, Next, Back, Copy address
and Save list are buttons with mnemonics, volume and speed are spin boxes, and
repeat and announce are checkboxes. Only three things keep keys, because they
have no control to press: seeking by ten seconds or a minute, returning to the
start of a track, and asking where you are.

A media player has a thousand settings that could be exposed. This one has four,
and each is something a listener changes while listening: which track, where in
it, how loud, how fast. Everything else mpv can do is still one Control+Shift+L
away in mpv's own window.

Speech follows the DbDo rule: short, present tense, and only what the screen
reader cannot say for itself. The track name when playback moves on by itself,
the position when asked, the end of the queue, and the result of a command with
nothing visible to show for it -- "Address copied", "Stopped", "Saved
PlayList.m3u8". The name is not spoken while the cursor is in the queue, because
the reader is reading that line already, and the volume and speed are never
spoken, because a spin box announces its own value.

**The rule is now checked at build time.** An accessible name that repeats a
caption or a label is easy to add again, because adding one looks like an
accessibility improvement. The audit fails the build on any control in
Dialogs.cs, Lbc.cs or MediaPlayer.cs that sets one, so the forty-eight cannot
quietly come back.

The reasoning behind it is written down in the developer notes, as four rules:
say nothing the reader already says; say what it cannot know; layer the detail
so a short answer is the default and the longer ones are a key away; and write
every message to the status line so it can be read back rather than repeated.

**The track count was in the label, so it was recited on every arrival.** The
list was called "Track list, 150 tracks from links in BlackBoxDown.md". A screen
reader reads a control's label every time focus arrives at it, so every jump,
every keyword search and every filter began by announcing the total -- the one
number the person had just stopped caring about, at the moment they were waiting
to hear where they had landed.

The label is a name now: "Track list". The count and the source are said once as
the dialog opens, where somebody arriving does want them, and are in the status
line at any time after.

**The status line held a sentence of instruction.** Pressing the screen reader's
key for it produced the tip for whichever control had focus -- an explanation of
what the queue is -- before, or instead of, where playback had reached.

This was reported before, and what I changed then was the ORDER: the note was
put ahead of the tip. That was not the fix. The tip was still there, still a
sentence long, and still not status. Where a dialog has a standing note, the
note is now the whole line; tips remain the whole line only in dialogs that
report nothing, which is what they were for.

A sweep of every speech call in the player and the shared class went with this,
rather than fixing the two that were reported. Four places name a total, and
each is now asked for: the opening announcement, the overview on Alt+Shift+O,
the notes file, and the status line.

**Enter and Space did nothing in Extra Info, and both had the same shape of
cause: a rule written for a box you type in, applied to one you cannot.**

Space was withheld from every text box, so that a person typing could type a
space. Extra Info is read only -- nothing can be typed into it -- so the rule
bought nothing and cost the play and pause key exactly where somebody reading a
track's details would reach for it. Space is now withheld only from a box that
can actually be written in.

Enter was withheld the same way. Lbc clears the default button while a memo has
focus, so Enter makes a new line rather than submitting. Right for a writable
box, wrong for a read-only one, where Enter simply did nothing. The default
button now survives arrival at a read-only memo.

**And the title said three times has a cause at last: nameless containers.**

Every one of these dialogs is a form holding a panel holding a panel holding the
controls. A container with no name of its own is reported to a screen reader
under the WINDOW's name, so focus arriving at the folder box passes the window
and two nameless panels, and the title is announced once for each. Three, every
time, in every dialog with that shape -- and the same count appeared in the
player, where the middle of the three was heard as "List box" plus the window
title, which is the same fallback showing its working.

The layout panels are now marked as groupings with an empty name, in the shared
class and in FileDir's own dialogs, thirty-seven of them. A panel has no visible
text to duplicate, so this is the one place an accessible name is right rather
than wrong, and the audit rule that forbids accessible names now says so.

Earlier attempts at this fault -- the focus set twice, the access-key underline,
the window resizing after it opened -- were guesses that did not hold. This one
explains the number.

**A saved newsletter became a queue of a hundred and fifty-four tracking
links.** Play List on an email saved to disk should have said there was no media
in it. Instead it opened the Player full of addresses that played nothing.

The cause was a rule written for one case and applied to all of them: any web
address was called playable, on the reasoning that yt-dlp knows more about what
a page holds than a file extension does. That is true of a page of podcast links
and false of a newsletter, where every link is a redirect to a web page.

A web address now has to look like media: its path names a media file --
anywhere in the path, since a podcast address is usually a chain of redirects
ending in the real name -- or its host is one of thirty known audio and video
sites. Run over the actual documents: the newsletter yields none of its 116
links, the Access On directory yields 92 of 184, and American Scandal yields all
162.

And when nothing qualifies, the message says so in a way that can be acted on:
"0 media links, of 154 links". The old wording, "0 tracks mpv can play", was
true and told nobody anything.

**Mail-rewritten links are unwrapped first.** Outlook's Safe Links turns every
forwarded address into a safelinks.protection.outlook.com address with the
original buried in a url parameter, so a saved newsletter has no recognisable
media links at all -- only tracking addresses that look alike. The real address
is taken back out before anything is judged or played, which also fixes the
duplicate detection: a hundred wrappers around ten addresses are ten addresses.

**Filter and Keywords now share one syntax, because they always should have.**
A filter of "chap*" found nothing: Filter was doing a plain substring test, and
no line contains a star. Meanwhile the directory window's own filter has taken
wildcards for years, and Keywords in the same dialog takes & and | and *. Three
commands that narrow a list by text had three sets of rules, and the one anybody
would guess was the one already written down.

Filter now reads its text the same way Keywords does: & for both words, a bar
for either, a star for anything. Both prompts say so, which they did not.

Jump is deliberately left out of it. It is the plain substring jump it is in the
file list, where the whole point is typing three letters and arriving -- which
is why Control+J with "Chap" worked while the filter did not.

**One command builds a tutorial: buildTutorial.** It writes the documents and
the feed, speaks each script into its own .mp3, and writes the feed again so the
audio it just made is in it. sayTutorial is gone, folded in. makeTutorial.py
stays as the documents step -- Python is the right tool for splicing Markdown --
and buildTutorial -docs is the way to run just that.

    buildTutorial                    every script: documents, then audio
    buildTutorial Tutorial_Tagging   just that one
    buildTutorial -docs              documents and feed only
    buildTutorial -sapi              Windows voices, fetch nothing
    buildTutorial -live              perform it now through JAWS

**Two voices that cannot be confused, and both free.** The whole point of a
walkthrough is knowing which words came from the program, so one voice should
sound like a person and the other should sound like a machine.

The narrator is PIPER with the en_US-lessac-medium voice: a small neural engine
from the Rhasspy project, MIT-licensed, entirely offline once fetched, and the
best free English narration available on Windows. NVDA add-ons and other
accessibility software use the same engine, so it is a known quantity.

The screen reader's stand-in is ESPEAK NG: free, tiny, and unmistakably
synthetic. A listener knows it is a machine within two words, which here is the
requirement rather than a shortcoming.

Neither is installed unless it is missing. Piper comes from its own release
page and the voice from the project's own voice repository; eSpeak NG is looked
for first and fetched through winget only if it is not already on the machine,
which it often is. Anything that falls short is written in the log and the
Windows voices take over, and -sapi skips the fetching altogether.

**Three things learned from the QUILL Cast, which does this well.** It is a
54-episode two-host course whose voices are generated on the machine rather than
in a service, with a transcript for every episode and a plain RSS feed. Three of
its habits were worth taking.

**Something to try, at the end of each walk.** A Homework line in the script,
written into the document and spoken after the closing sentence. Listening
becomes practice at the cost of one field.

**The narrator has a name.** Two voices are easier to follow when one of them is
somebody: "I am Homer, your narrator; the other voice stands in for the screen
reader." The screen reader's stand-in stays a role rather than a person, because
that is what it is.

**A feed of the walks.** makeTutorial now writes TutorialFeed.xml beside the
audio: one item per tutorial that has been spoken, each linking to its section
of Tutorials.htm as the transcript. The durations are measured with ffprobe
rather than guessed -- the QUILL feed carries 00:00:00 on most of its episodes,
and a duration a player will show and that is wrong is worse than none at all.
A tutorial with no audio yet is left out, because an item without an enclosure
is not an episode.

The feed's own details -- its title, description, author and the address the
files will live at once published -- sit in a feed section of the first script.
Left empty, the addresses are plain file names, which works from a folder on
disk and can be subscribed to in the Player itself.

**And the name.** The proposal was Screen Access Markup Language, which collides
head-on with Security Assertion Markup Language, the single sign-on standard. It
is also one letter from SAMI, Microsoft's caption format of the late nineties,
which did not take -- and the format here is not markup at all but key and value
in .inix, so it can be read and edited by ear. The name recorded here is SPEAK:
Spoken Procedure with Expected Announcements and Keys.

**The walk got longer where it needed to and Eloquence where it could.**

The first tutorial now opens the play list, walks the Tab order and names the
Alt key for each control, states what Enter, Space and Escape do, explains the
two modes -- Enter stops while something plays and starts while nothing does --
and demonstrates the transport. Then it shows the two searches against a real
directory: Jump finds the BrailleNote Evolve because those words are in a title,
and Keywords finds the Ray Ban Meta Glasses because those words are only in a
summary. That contrast is the reason both searches exist, and one example
teaches it better than a paragraph.

The help step said nothing about help, because its Hear lines named the window
and stopped. It now carries the first lines of the help page itself.

**Eloquence for the screen reader's lines**, where the machine has it. People
who use JAWS recognise that voice before they have understood a word, so
hearing it says "this is the screen reader talking" faster than any wording
could. The script looks through the SAPI voices Windows reports for Eloquence
and its relatives, and falls back to a second voice, and then to one voice at
two rates.

**And a live switch**, because JAWS's own Eloquence is not a SAPI voice and
cannot be written to a file -- it speaks over its own audio path, and capturing
that needs a loopback recorder this script has no business installing. So
sayTutorial with -live performs the walk instead: the narration through Windows,
the screen reader's lines through the JAWS COM server, exactly as they would
sound in use. It writes no file and says so.

**The tutorial tools are general now, and the audio is faster.**

sayTutorial takes the name of a script, so a list of tasks becomes a set of
short tutorials: sayTutorial Tutorial_Tagging speaks Tutorial_Tagging.inix into
Tutorial_Tagging.mp3. makeTutorial writes every Tutorial*.inix in the folder
into Tutorials.md in one pass, numbered 0, 0a, 0b and so on, with the contents
lines taken from the headings it just wrote. Adding a tutorial means adding a
file and nothing else.

The speech runs at four for the narrator and six for the screen reader's
stand-in, on the scale System.Speech uses, where zero is the pace of somebody
reading aloud to a stranger. The people this is for listen to synthetic speech
all day, and the reader's own voice is always the faster of the two. The gaps
between pieces were shortened as well, and the opening sentence cut to what it
has to say: this is a simulation, one voice narrates, the other stands in for
the screen reader. Silence and preamble are listening time too.

Tutorial_Tagging.inix is the first task tutorial: tag two files, copy them
somewhere, four steps.

**And sayTutorial.ps1 had no trap, which the audit caught and the build
reported.** Every delivered script must put the reason it stopped into its own
log, because a console message with an empty log is nothing to debug from. It
has one now.

**A walkthrough, written from what a screen reader actually says.** The feature
set has grown faster than anybody's patience for learning it, so there is now a
first walk: twelve steps from opening a folder to closing the Player, in
Tutorials.md as section 0.

It is generated rather than written. Tutorial.inix holds one step to a section,
and each step says three things -- what a narrator explains, which key to press,
and what JAWS says in answer -- with the spoken lines taken from real speech
histories rather than from anybody's idea of what ought to be said.

makeTutorial.py turns that into the walkthrough section of Tutorials.md, between
two markers, leaving everything outside them exactly as it was, and the build
runs it before the documents are converted. A generated section in an existing
document rather than a new one: a new document would need a line in the
installer, a line in the repository list, and a place in every list of
documents, and the walkthrough is a tutorial, so it belongs with the tutorials.

sayTutorial.cmd speaks the same file into Tutorial.mp3, with a Windows voice for
the narrator and a second one standing in for the screen reader, joined by the
ffmpeg FileDir already ships. It says in its first sentence that it is a
simulation, because it is one. Nothing is fetched and nothing is generated by a
service, so it sounds the same every time -- which is what documentation has to
do.

The format is chosen with one eye on what comes next. NVDA's own system tests
send keys and assert the speech that answers them; the same file could be
replayed against NVDA, or checked against an exported JAWS history, and the
tutorial that teaches somebody would become the test that catches the next
duplicate announcement.

**The transport moved from Shift to Control, after reading what everyone else
does with these keys.**

What the players do. VLC seeks with the plain arrows and scales the jump with a
modifier -- Alt for a few seconds, Shift for a minute -- and gives the vertical
pair to volume. mpv is the same shape: arrows seek, Up and Down are volume, the
Page keys move by chapter. Windows Media Player leaves the arrows to its list
and puts the transport on Control and a letter: Control+F forward,
Control+B back, Control+Shift with them to scan. foobar2000 ships almost no
defaults, but the arrangement its users write down again and again is Alt with
an arrow to seek, Control with an arrow to change track, and Alt+Enter for
properties. iTunes on Windows uses Control and a horizontal arrow for the next
and previous song.

What Homer Tools do. Shift with a navigation key means MARKING: FileDir tags and
moves with Shift+Up and Shift+Down, tags to the top and bottom with Shift+Home
and Shift+End, and unmarks the same span with Alt+Shift. Control means MOVING:
Control+Home and Control+End are the first and last item, Control+Up and
Control+Down step through the marked ones, Control+PageUp and Control+PageDown
move between tables and windows. DbDo and EdSharp say the same thing in their
own words -- DbDo even records why it may take these chords, since a
single-selection list does nothing with them natively.

The player had the transport on Shift, which is the marking modifier. That was
the fault: it contradicted the pattern inside the program it lives in. It is on
Control now, where moving belongs, and one sentence covers the lot -- sideways
is time inside a track, up and down is tracks in the queue, the Page keys are
chapters, and adding Shift means all the way.

The one place this differs from VLC and mpv is the vertical pair, which they
give to volume. Here the queue is a vertical list of tracks, so vertical means
tracks; volume has a slider of its own, with the keypad's plus and minus beside
it. Following Homer's own list conventions matters more than following a
full-screen video player's, and a queue is a list before it is a film.

**Control+Home and Control+End went back to the list.** Lbc was using them to
move between the fields of a dialog, which is wrong wherever the control has its
own use for them: in a list they are the first and last item, in Windows and in
all three of these programs. They now reach the field-edge behaviour only when
the focused control has no use for them.

**"Input" was the dialog's own title, said three times.** The speech history
finally caught it in context:

    Unarchive
    Current file
    Input
    Input
    Input
    Folder: Edit
    c:\filedir

Twenty prompts were titled "Input" -- the word says nothing about what is being
asked for, and a screen reader reads a window title more than once. They are
named for what they do now: Unarchive To, Copy To, Move To, Open Folder, New
Folder, Rename, Jump, Keywords, Filter, Evaluate, Web Address, FTP Address,
Download Extensions, Path List Extensions, Unarchive Password, Target Folder,
Tag with Regular Expression.

**As for the three,** these dialogs size themselves to their contents with
AutoSize left on, so the sizing happens AFTER the window is up: the window
changes shape a moment after it appears, and a window that changes is a window a
screen reader may announce again. The size is now worked out before the window
exists -- PerformLayout, take the preferred size, turn AutoSize off, set it --
so nothing about the window changes once it is on screen. Nine dialogs.

That is a reasoned fix rather than a proven one, and it is testable in one
press: if Unarchive now says its title once, the reasoning was right; if it says
it three times, the cause is elsewhere and at least the word means something.

**A field earns its line, or it does not appear.** "Read by ExifTool: yes" was
the program telling the person about its own housekeeping -- a note to itself
that it had already asked, kept where the facts about the track are kept. It is
a flag on the track now and shows nowhere.

Everything read here is heard one line at a time, so a line that says nothing
costs as much as a line that says something. Empty values are dropped, and so
are the words programs use to mean empty: unknown, none, n/a, a bare zero. So
are the fields that describe the file as a file rather than the recording as a
recording -- its name, its folder, its permissions, its access time, the version
of ExifTool -- which is most of what ExifTool has to say about an audio file.
And Duration is dropped when Length is present, because they are the same fact
in two notations.

**A multiline box starts at its beginning.** WinForms leaves the caret where the
text ended, so arriving at a memo by Tab put the cursor at the bottom of it, and
reading from there means reading the end of something whose start has not been
heard. Every Lbc memo now puts the cursor on the first line as it arrives. This
is a guideline rather than a fix to one dialog: it holds wherever Lbc makes a
multiline box.

**The title named a track that had stopped playing.** It was set when a track
started and never set back, so reading the title after pausing named whatever
had played last. It follows the state now: the track's own line while something
plays, the name of the play list when nothing does.

**The status line was reading as nonsense, and the reason was the order.** The
line carries two things -- the standing note about playback and the tip for the
control with focus -- and the tip was first. A screen reader reads a status line
from the beginning, so a person asking "where am I in this?" heard a sentence
and a half of description before the answer. The note comes first now, and it
reads as one sentence: "Playing track 3 of 60, 12 min 3 sec of 45 min", or
"Nothing playing, 60 tracks".

**Two more audit gates**, because a fault that has to be found twice has cost
too much already.

The first checks that every member FileDir.cs uses on a track is a member the
track has. Removing a block once took a field's declaration with it and left
three uses behind; the compiler caught it, at the cost of a build. This catches
it in seconds.

The second checks that the installer scripts and the Results box still name the
same actions file. They agree through one file name in one folder, nothing
checked it, and when they stop agreeing the box silently reports nothing -- which
is indistinguishable from an install that did nothing. The summary also writes
the file's path, whether it existed and how many lines it held into the log, so
a silent box can be told from an empty one.

**The Keywords command was searching compressed rubbish.** Control+K reads
every file looking for the words, and it read them with file2String, which hands
back the bytes as they are. For a text file that is the text; for a Word
document, a PDF or a spreadsheet it is the compression, and a keyword could
never match however plainly the words appeared on the page. Anything not
readable as text now goes through the same converter the rest of FileDir uses,
so the search sees what a reader would see. Each file is read once per search,
however many keywords there are.

It was also matching each keyword with a plain Contains, so the star in a
keyword was looked for as a star. The syntax is now the one the command has
always claimed: & for all of the words, | for any of them, * for anything in the
middle. Whichever of & or | appears first decides how the line is read, which
keeps the rule to one sentence and needs no brackets.

**Control+Shift+K searches backwards**, and F3 and Shift+F3 repeat whichever
search was last used -- jump or keywords -- which is the Homer pattern of one
key for "again". A backwards jump was written for the same reason: Shift+F3 has
to be able to repeat either.

**The player uses the same keys for the same things.** Control+J jumps by the
line the list shows, Control+K searches everything known about each track with
the keyword syntax, F3 repeats the last of the two, and Control+F and
Control+Shift+F set and clear the filter, exactly as in a directory window. A
person who knows one window now knows the other.

**The dialog is called Player.** Its title is the name of the play list until
something plays, and then the track's own line, word for word as the queue shows
it, so the screen reader's title key and the list agree.

**The help page puts the keys first.** The commands with no control are the
least discoverable things in the dialog, and while access keys are going
unannounced they are the ones a person most needs written down.

**The player reads the document, not just its links.** These podcast
directories say a great deal about each episode -- date, duration, summary, and
often the people in it -- in paragraphs under the heading that holds the media
link. All of it was thrown away, and only the link text survived. It is now
captured with the link and carried by the track, which is why a search for
somebody named in a summary can now find them, and why a track knows how long it
is before anything has played.

**Extra Info, on Alt+X**, replaces the properties window that was on Alt+Enter.
A read-only field in the dialog: everything known about the track the cursor is
on, one field to a line, sorted by field, from the play list, the document and
ExifTool together. It is one Alt key away, reads like any other text, and needs
nothing closed to get back. ExifTool is asked once per track and only for a file
on this computer.

**Two searches, and one key that repeats the last of them.** Jump, on Control+J,
looks at the line the list shows. Find, on Control+F, looks at everything known
about each track. F3 and Shift+F3 repeat whichever was used last, which is the
Homer convention: one key for "again", meaning the thing just done. Each keeps
its own ten answers. Filter moved to Alt+Shift+F, where an empty answer shows
everything again -- one key rather than two for a thing with two states.

**The window title says what is playing**, so a screen reader's title key
answers the commonest question of all without disturbing anything.

**The status line was rewritten.** It said the track name, which the title now
says, and left out the position, which is what a status line is for. It reads
"Playing 3 of 60, 12 min 3 sec of 45 min", changes on a five-second beat rather
than twice a second, and is still no live region.

**Clip to file is gone** for now, along with the F8 marks that fed it.

**Help is Help.** Alt+H shows a page written for this dialog -- what it does and
which keys do it, grouped and short -- rather than Lbc's list of fields, which
is right for a form and wrong for a set of commands. It also lists the keys that
have no control, which matters while access keys are going unannounced.

**Chapter moves now say whether they moved by chapter.** The question could not
be answered over the telephone -- did that move by chapter, or do nothing? --
and saying the position afterwards could never answer it, because a position is
a position however it was reached. A chapter move now says "Chapter 4 of 12"
with the time, and a track with no chapters says so outright rather than leaving
silence to be read as success. Both write a line to the log with the chapter
count, so the next report settles it without anybody guessing.

**Times are spoken in words.** "12:03" read aloud is two numbers and a colon to
disentangle. It is now "12 min 3 sec" -- one syllable for each unit, because
this is said on every jump and a syllable saved is saved often. Above an hour
the seconds are dropped: at that length nobody is counting them. The written
form stays in the track list, where it is read by eye.

**Every start of playback is logged with the name of the command that asked for
it.** Playback has been reported starting when nobody asked, and no amount of
reasoning from a speech history can say which command did it. The log will.

**Jump and Filter look through everything known about a track**, not only the
line it shows: the title, the presenter, the episode number and the address. A
search for a person that found nothing may simply have been looking at a line
that never held the name.

**The episode number is back, as a field rather than a prefix.** The number
dropped from the list was FileDir's own counting, first and second and third in
the queue, which nobody needs on every line. An episode number is what the show
calls that episode, and people remember shows by it -- so it stays in the title
where the show wrote it, and Alt+Enter and the notes file carry it as a field of
its own. "Episode 214", "#214" and a number after a bar at the end are all
recognised, which covers what these directories actually write.

**Forty-eight duplicating accessible names, in FileDir's own dialogs.** The
clean-out that emptied the shared Lbc class of them never touched Dialogs.cs,
which holds the dialogs FileDir had before Lbc: Input, the folder prompt, Pick,
Confirm, the button dialogs, all of them. Every one set AccessibleName to the
words already on the button or on the label beside it, so each control was named
twice over -- which is precisely the repetition that was reported and precisely
the mechanism guessed at.

None of them sets it now. A button carries its own caption, a text box carries
the label before it, and Windows reports both without help.

This does not explain the window TITLE being announced two or three times as a
dialog opens. That is a separate thing, it happens in Lbc dialogs and in these
older ones alike, and nothing in either file asks for it.

**The number in front of each track is gone.** A line beginning with a digit
cannot be reached by pressing its first letter, and first-letter navigation is
how a list of sixty titles is actually used. Where a track sits in the queue is
something a screen reader reports on its own, and Alt+Shift+W says it in words.

**Space plays and pauses.** Scroll Lock was meant to and never arrived; it is a
toggle key, and something between the keyboard and the dialog keeps it. Space is
what mpv's own window uses and what a hand reaches for. It is claimed everywhere
in the dialog except on a button, where Space is how Windows presses the thing
with focus, and except in a box being typed in. The Jump and Filter prompts are
windows of their own, so a search term with a space in it was never in question.
Scroll Lock keeps its binding for anyone whose keyboard delivers it.

**Jump, find and filter belong to the queue, wherever the cursor is.** They
acted on whichever list had focus, so Control+J pressed from Order of list
searched the wrong list. A dialog can now nominate the list its find keys serve,
and the player nominates the queue.

They also leave the keyboard where they found it. A find that drags focus into
the list has decided where the person should be working, and getting back is
their problem. The list's cursor moves and nothing else does -- and when the
list is not where the cursor is, the track landed on is spoken, because a screen
reader only reads a list line when that list has focus.

**The forced access-key underline was taken out again.** It was added on the
theory that a screen reader announces "Alt+E" only while Windows is drawing the
underline; it made no difference to what JAWS said, and it put an extra
window-state message into the moment a dialog opens, which is the moment being
investigated for saying too much. An unproven fix with a known cost is not worth
keeping.

**Play List opens the Homer Player now.** Control+Shift+L used to ask for a
file name, write an .m3u, and hand it to mpv's own window. Writing a play list
is still available and is now where it belongs -- one of the choices in Output
Type, on Shift+O, beside the other things a set of files can become. Playing is
a different job from filing, and asking for a file name before anything can be
heard was a form to fill in on the way to pressing play.

So the tagged files, the play list or media file you are on, and the media links
in the document you are on all open in the player, which drives mpv directly
rather than starting a window and letting go.

**Nothing mpv cannot read is put in front of it.** mpv given something it cannot
play draws an error on its own display, which is never spoken: a screen reader
user gets silence and a window that will not answer. The shared class now knows
what mpv is asked to read -- the audio and video extensions, play lists, and any
web address, since those go to yt-dlp, which knows more than an extension does
-- and anything else is left out of the queue. What was left out is said once, as
a count.

**Output Type offers a play list.** "Play list of these files" appears among the
audio and video choices on Shift+O. It is the one choice there that makes a
single file from many rather than converting each, and it leaves out anything
mpv cannot read, because a play list that stops at a spreadsheet is not a play
list.

**Alt+Shift+M in the player writes track notes.** A Markdown file of what is
showing, in the order shown: the sort chosen in Order of list, and only the
tracks a filter has left. One heading per track, and under it only the fields
that are known -- a line saying "Presenter: unknown" is a line to listen to for
nothing.

**Hotkeys.ini became Hotkeys.inix.** No Homer tool should own a file with a
.ini extension: .inix is the Homer format, and .ini is what it supersedes. The
file itself is unchanged -- the same command, key and description on each line
-- and everything that reads or ships it follows: makeKeyMap.py, which generates
KeyMap.cs and Hotkeys.md from it, the audit, the build script, the installer
script, the repository file list, the developer notes, and the program itself,
which still reads a copy in its own folder ahead of the compiled defaults.

The old Hotkeys.ini in the project folder is no longer named by anything.
cleanFileDir will report it as not belonging, which is the right answer.

**Play Queue became the Homer Player, on Control+Shift+H.** Q was the wrong
letter and there was never an argument for it beyond the key being free. In
FileDir, Q is the QUICK family: Control+Q opens a quick folder, Shift+Q makes a
quick shortcut, Alt+Shift+Q makes a quick URL. A playback command wearing Q was
borrowing a letter that already means something else, which is the one thing an
Lbc binding must not do.

Every combination of the four candidate letters was checked against the hotkey
table. L is used four times over -- List Files, List, List Tagged, Play List --
and its last free chord is Alt+Control, which is reserved for desktop shortcuts.
P is used five times, from Say Path to Path List to Clipboard. T is used six.
H is nearly empty: only Alt+Shift+H, the Hotkey Summary, is taken.

So Control+Shift+H, and the command is named Homer Player, which is what the
dialog has been called for several versions. H for Homer, and it sits beside
Control+Shift+L for Play List -- the two ways of playing the same things,
sharing a chord family and differing by one letter that says which is which.

**F3 still did nothing, and there were two reasons, both mine.**

The keys were dispatched from a KeyDown handler. DbDo and EdSharp both dispatch
from ProcessCmdKey, and the fault shows why: a key can be taken by the control,
by the form's own dialog-key handling, or by the screen reader before any
KeyDown handler is reached. The jump, find and filter keys now go through
ProcessCmdKey, in a hook of the dialog's own beside the one an application uses,
so nothing can take them first.

And the dialog asked Form.ActiveControl which control had focus. That is not
what ActiveControl means: it gives the active CHILD of the form, which for these
dialogs is the panel holding everything, so asking it for a list box returned
null every time. The chain is walked to the bottom now, and the focused control
found by asking rather than assuming.

Each of those keys also writes a line to the log when it is pressed -- which
term it has, or that the control with focus is not a list -- so a report that
says "nothing happened" can be told apart from one where nothing arrived.

**Alt+Enter shows the properties as text rather than a list.** A list gives
whole lines and nothing else. A read-only memo gives the arrow keys for
character, word and line, Shift with them for selecting, and Control+C for
copying a piece rather than a line -- which is what a person wants from an
address they need half of. It has an OK button and no label, being the one case
where a control needs none: it fills its own window and the title says what it
holds.

**The window titles were made short.** A window's title is read every time the
window is touched, and "Homer Player - links from AmericanScandal.htm" was being
read three times on opening and again on every return to it. The title is now
just "Homer Player"; where the queue came from lives in the Track list's own
label, which is read on entering the list and not before. The properties window
lost the track name from its title for the same reason -- the name is in the
list it is showing.

**F3 was reaching nothing, and the dialog was being read twice.** Two faults
from the same habit of hanging behaviour on a control and hoping the key gets
there.

The find keys were on the list box's own KeyDown, which is behind everything the
dialog and the control may do with a key first. They are claimed by the dialog
now, before any control sees them, and the list-level handler defers to the same
code so there is one set of rules rather than two.

And the dialog set focus twice on opening -- once through ActiveControl, once
again from a Shown handler -- which gives a screen reader two arrivals to
announce and reads the whole dialog out twice. Focus starts in one place now.

**The prompt says Jump, because the key is J.** A prompt headed Find leaves the
letter unexplained; one headed Jump teaches itself every time it opens, and it
is the word FileDir's directory window already uses for the same key. Filter
keeps its own word for the same reason. Naming a prompt after its key is worth
more than naming it after its function.

**Alt+Enter shows everything known about a track**, which is what Alt+Enter
means in Windows and in FileDir's own list. Name, presenter, length and address
first; then, for a file on this computer, everything ExifTool can read out of it
-- artist, album, codecs, bit rate, the date it was recorded. Sorted by field
name and shown as a list rather than a page of text, because forty fields are
searched rather than read: Control+J jumps to a field, Control+F filters, and
Control+C copies the line.

**Finding and filtering, in every Homer list.** A long list is unusable without
them, and a screen reader user needs them more than anyone: reading sixty lines
to find one is the difference between a list and a wall. The keys are the
directory window's own, so one habit serves both.

Control+J finds a substring, case ignored, from where the cursor is;
Control+Shift+J searches backwards. F3 and Shift+F3 carry on with the same
substring, and pressing either with nothing to repeat asks rather than refusing.
Control+F shows only the items that match, and Control+Shift+F shows everything
again. A filter that would match nothing is not applied: an empty list is a dead
end, and the count is a real answer on its own.

Both prompts are combo boxes with the last ten answers in them, newest first, no
repeats. Where that history lives is the application's business rather than
Lbc's: FileDir keeps it in its own .inix under a History section, tab separated,
one line per prompt. An application that wires nothing gets a history that lasts
as long as the program runs.

Filtering means a row on screen is no longer the same thing as an item in the
list, so Lbc keeps the full list and answers listSourceIndex; the player asks it
before turning a row into a place in the queue, and rebuilds through
setListItems when a sort changes what is showing.

**Stop was emptying the play list.** mpv's stop command does more than the word
suggests: it stops playback AND CLEARS THE PLAY LIST. So the first Execute
playback worked, Stop wiped the queue, and everything afterwards did nothing at
all while sixty tracks still sat on screen. That is the hang -- not a hang, an
empty player wearing a full list.

Stop is now simply a pause: it stops playing and leaves the place alone, in the
queue and in the track, and Execute playback carries on from there. It is called
Stop rather than Pause because Previous track already holds the P. mpv's own
version is still available in the shared class under a name that says what it
does, clearAndStop.

Two announcements were wrong for the same underlying reason. A track was
announced when it was LOADED rather than when it started playing, so the first
name was read out before anything had happened; and Stop left the player idle,
which the watcher reported as "End of queue". Both now wait for playback to be
real.

**Moving somewhere now plays it.** A person who cannot see the display finds out
where they have landed by listening to it, so Next track, Previous track, the
chapter buttons, the jumps, the ends of the track and the timeline all clear the
pause. The commands that only report -- Alt+Shift+A and the rest -- leave it
alone.

**And the fixed dialog frame went back to sizable.** It was tried to stop JAWS
answering "not in a dialog box", and it made no difference; it could not. JAWS
decides that from the window class, and a real dialog is class #32770, which
Windows gives only to windows built from a dialog template. Every WinForms form
is WindowsForms10.Window whatever border it wears, so no Lbc dialog can ever be
a dialog box in that sense -- and none of the ones in DbDo or EdSharp is either.
The commands that matter, reading the controls and the status line, work
regardless, and a long track list would rather be resizable.

**The queue started playing the moment the dialog opened.** mpv begins as soon
as it is given a file, so handing it sixty tracks was enough to start the first
one talking over the window that had just appeared. It is paused before anything
is loaded now, and Execute playback, Enter or Scroll Lock is what starts it --
which is what the button was for.

**The status note was rewritten twice a second**, because the position was in
it. A status bar that changes that often is one a screen reader may decide to
read out, which is the opposite of what a status bar is for here. It now carries
the track, its number, the state and the length -- facts that change when the
person does something -- and the position is left to Alt+Shift+A and the Where
in track slider, which are asked rather than announced.

**And JAWS was answering "not in a dialog box".** An Lbc dialog was built with a
sizable border, which makes it a window rather than a dialog as far as Windows
is concerned, so the screen reader commands that read a dialog had nothing to
read. Every Lbc dialog now uses the fixed dialog frame. Nothing is lost by it:
these dialogs size themselves to their contents and scroll past the cap, so
there was never much to drag.

**The Shift bindings landed outside the handler that reads the key.** When they
replaced the keypad block, they were written above the line that opens the
delegate rather than below it, so twelve statements testing keyData sat in the
method where no keyData exists. csc said so twelve times over, in the plainest
possible terms, and the fix was to move one line.

Worth recording because of what it says about editing by replacement: a block
that reads correctly can still be in the wrong scope, and brace counting will
not notice, because the braces balance either way.

**The transport keys were bound to keys that never arrive, and are now Shift
with the navigation keys.** The first attempt used NumPad0 through NumPad9 on
the reasoning that those are distinct virtual keys with nothing else to do. They
are -- when Num Lock is on. A screen reader turns Num Lock off and leaves it
off, so the keypad sends exactly what the six-pack sends: keypad 4 is Left,
keypad 8 is Up, keypad 5 is Clear. The whole scheme was unreachable on the
machine it was written for.

Shift with the navigation keys replaces it, and works the same on both pads for
the same reason. Bare navigation belongs to whatever control has focus, and
Control with those keys belongs to the dialog, where Control+Home and
Control+End move between fields. Shift with them is free: this dialog has
nothing to tag, and a single-selection list does nothing with Shift.

Each key keeps the sense it already has, applied to the media: arrows step by
the increment, the Page keys move a chapter, Home and End are the ends of the
track, and Control makes it the first or last track or chapter. Shift with
keypad 5 -- which arrives as Shift+Clear, the chord FileDir already uses for Tag
in its own list -- plays and pauses. The digit bindings are kept for a keyboard
with Num Lock on, but they are no longer the scheme.

**F8 and Shift+F8 mark a piece of a track**, which is what they do everywhere
else in Homer Tools: start the selection, complete the selection. Here the ends
are moments rather than lines. Clip to file then writes that piece out with
ffmpeg, streams copied rather than re-encoded, beside the track it came from or
in the folder FileDir is looking at.

**And it goes on the clipboard as a FILE.** Windows has no clipboard format for
a piece of audio that other programs accept: the old CF_WAVE is legacy and
almost nothing pastes it, and for video there is nothing at all. What every
program on Windows 11 does accept is a file, so the clip is written and the file
is put on the clipboard, where it pastes into a folder, a message, or anything
that takes a dropped file. Same destination, a route that works.

**Go became Execute playback, because Gemini owns Alt+G.** Google registered a
global hotkey with a single modifier, which is a choice the rest of the desktop
has to live with: a hotkey registered that way belongs to whoever asked for it
first, and no dialog can take it back from inside its own window. So the button
moved rather than the key. Run collided with Rate, and Start with Stop, which
has no better name than Stop playback.

Every control now has a name of two words or more, so a mnemonic can come from
either of them: Play list, Order of list, Next track, Previous track, Forward in
track, Backward in track, Increment of jump, Rate percent, Volume percent,
Execute playback, Stop playback, Default settings, Help topics.

**Three controls were added.** Chapter more and Chapter less move within a
track that has chapters, on their own row with the Where in track slider, which
moves playback to a percentage through the track.

Their first names were Chapter ahead and Chapter behind, and the pair did not
read as a pair: one took its letter from the second word and the other from the
first, which is two things to remember where there should be one. Same first
word, contrasting second, letter always from the second. More and less describe
quantity rather than direction, which is the price; a matched shape is worth
more here than a perfect word, because the two are pressed one after the other.

That freed a letter and cost one, so Play list became Track list and the
timeline became Where in track -- plainer than the alternatives considered, and
it echoes Alt+Shift+W, which says where you are in words. The timeline is set as
the cursor arrives at it and does not follow playback afterwards: a control that
changed twice a second would be read out over everything else, and that lesson
has been learned here twice already.

**The sliders were lying about their values.** A screen reader announces a track
bar's position as a percentage of its own range, so a rate of 100 on a scale of
25 to 400 was announced as "20", and a volume of 70 out of 130 as "53" -- both
true of the slider and useless to the listener. Lbc gained LbcTrackBar, whose
accessible object reports the value in the words the label promised.

**The status line now carries a standing note** of what is playing: which track
of how many, its name, whether it is playing or paused, and how far in. It is
not a live region and nothing announces it. It sits there to be read with the
screen reader's own key for the status line, beside whatever tip the control
with focus has put there.

**The default button follows the player.** With nothing playing, Enter is Go,
because starting is the only thing left to want; while something plays, Enter is
Stop. Control+Enter is Go throughout, whatever the default happens to be at the
time and wherever the cursor is, so starting something new never depends on
working out which button Enter would press. The Tracks and Order lists handle
Enter themselves and are unaffected. Escape closes and everything chosen is
written on the way out.

**Reading a list was doing things.** Arrowing down Order sorted the queue on
the way past, and the player moved the cursor in Tracks whenever a new track
began. Both are the same fault: for a screen reader user, moving through a list
IS how the choices are read, so a list that acts as it is passed over cannot be
read without being obeyed, and a cursor that moves on its own means a Say Line
somewhere else reads a track name instead.

Neither list has a selection handler now. The cursor moves, the reader reads,
nothing happens. Go applies the order the cursor is on and plays the track the
cursor is on, and Enter in either list does the same. Stop first is not
required: Go on a playing queue simply moves to what was chosen. The player
never touches the cursor again -- a track beginning is announced, and that is
all.

The two sliders keep acting at once, because moving a slider IS changing it,
which is what its arrow keys have meant in Windows since sliders existed.

**Scroll Lock did nothing, and the reason is worth recording.** It is a toggle
key: Windows acts on it, and a KeyDown handler behind KeyPreview may never see
it. It is claimed through ProcessCmdKey now, which runs ahead of the controls
and ahead of that, and the shared Lbc class gained a commandKey hook so any
dialog can claim a key the same way. It writes a line to the log when it fires,
so the next test can tell a key that never arrived from a command that did
nothing.

**The increment is a list of named steps, not a slider.** 15 and 30 seconds, 1,
3, 5, 10, 15 and 30 minutes, and an hour, smallest first, starting at one
minute. A slider announces its position, so a person heard "4" where they needed
to hear "3 minutes".

**Every queue keeps its own settings**, in HomerPlayer.inix, in a section named
after where the queue came from. A lecture can play at 150 percent and music at
100 without either being set twice. **Defaults**, Alt+D, deletes that section
rather than writing the defaults into it, so a queue that never asked for
anything else picks up a better default later.

**And the access keys were invisible, which is why they were silent.** Windows
hides the underline under an access key until somebody presses Alt, and on most
machines that is the default. The underline is not decoration: it is how the
key is published, and a screen reader that cannot see it does not announce
"Alt+G" as the cursor lands on Go. Every Lbc form now clears UISF_HIDEACCEL on
itself as its handle is created, so its access keys are shown -- and announced
-- from the moment it opens. The ampersands were always there; nothing was
listening for them.

**No control in Lbc sets its accessible name any more, and one of them was
hiding what it carried.** Repetitive speech was the symptom: a screen reader
reads a control's accessible name AND the visible text that names it, so a
button called "OK" whose caption is "OK", or a text box called "Volume percent"
sitting under a label reading "Volume percent", gets read twice.

An Lbc dialog gives every control a visible name already -- its own caption, or
the Label above it -- so the property was never needed and is now set nowhere.
The one exception the guidelines allow is a read-only memo that fills its own
dialog, where the window title is the name; those two, in the Help window and
the record viewer, now set nothing either.

The status line was the worst of them. It was named "Status", and a Label's
accessible name REPLACES its text as far as a screen reader is concerned -- so
that one word was all a reader could get from it, hiding every message it
carried, including the transcript of what the dialog had just said.

Help and the F7 control list work a name out from the label or the caption when
they need one, which is the same answer without the duplication.

**The player was rebuilt to a layout, and is now the Homer Player.** Five rows,
each holding the controls that belong together: the Tracks queue; Order with
Next and Previous; Forward and Backward with the Increment they move by; Rate
and Volume; then Go, Stop, Help and Close.

Tracks now carry a presenter and a length as well as a name, taken from the
#EXTINF line a play list already provides, where "Presenter - Title" means what
it has always meant. The Order list sorts by play list order, title, presenter
or length -- titles ignoring a leading A, An or The, presenters by surname. The
sort moves the ROWS and a map from row to queue position; it never touches the
queue mpv is playing, so sorting during playback disturbs nothing.

Sliders replaced the spin boxes for Rate and Volume and gave the Increment a
control of its own, so Forward and Backward move by an amount that is visible
and adjustable rather than fixed in code. A third slider was considered and left
out: Position is the obvious candidate and the wrong one, because a control
showing where playback has reached is either wrong most of the time or updated
twice a second, and a control that changes twice a second is one a screen reader
talks over everything else to report.

**Scroll Lock is play and pause**, from anywhere in the dialog and nowhere else.
It has a cost worth recording: FileDir treats Scroll Lock as silence, so the
player now speaks globally, which is the only way a player whose pause key is
Scroll Lock can still be heard.

**Settings look after themselves.** Increment, rate, volume and order are
written the moment they change, and the dialog closes with mpv's
quit-watch-later, so where each track had reached is remembered -- uppercase Q's
behaviour in mpv's own window, without anybody having to ask for it.

**Four additions to the shared Lbc class.** addSlider, a track bar with a label,
which Windows already gives arrow keys, Page keys, Home and End and announces
for itself. runPlain, for a dialog whose buttons are commands rather than ways
out: the bottom row closes the dialog on any button, which is right for OK and
useless for Play. close, so such a dialog can shut itself. And a band-aware
field width, so a list or a slider sharing a row takes a share of it.

**No control sets its own accessible name any more.** A button carries its
caption and a field carries the label above it; setting the property to the same
words is how a control comes to be announced twice. Help and the F7 control list
now work the name out from the label or the caption when they need it, which is
the same answer without the duplication.

**Answers are remembered the moment they are given.** Everything a command asks
for -- the folder to copy to, the name of a play list, the address to fetch --
was held in memory and written to FileDir.ini on the way out. That is fine until
a session ends any other way: a crash, a hang, or a program killed because a
dialog would not close, which is how several sessions ended this week. Then a
whole day's answers are gone and the next session starts from the defaults.

Each of those twenty values is now a property whose setter writes it. Not one
call site changed: an assignment that used to reach only memory now reaches the
disk as well, once, the moment the person answers. Reading the file back does
not write it again.

**The audit did not know that a dialog's own keys are keys.** It failed the
build over Alt+Shift+Z -- undo the seek -- while passing Alt+Shift+F beside it,
purely because some command elsewhere happened to use the same chord. It now
reads the letters a dialog's Alt+Shift handler switches on, in files that
actually gate a handler that way, and counts them as provided.

**The player answers every command mpv's own window does -- in Windows keys,
not mpv's.** Somebody who has learned mpv should not have to learn a second set
of commands, but the keys themselves are a different question from the commands,
and copying mpv's keys into a Windows dialog was wrong.

Most of mpv's commands became controls, which is where they belong: Space is
Alt+P, m is Alt+M, 9 and 0 are the volume box, Enter and the angle brackets are
the Next and Back buttons, q is Escape, and uppercase Q -- quit while writing
down where playback had reached -- is a new button, Keep place and close, on
Alt+K. Its F8 playlist overlay, which mpv admits may not be spoken, is the queue
itself with Alt+O to read it aloud, and its question-mark binding list is F1.

Movement inside a track is the one thing no control expresses well, so it kept
keys -- and the first attempt gave it mpv's own: arrows, Home, the Page keys and
Backspace. In Windows those keys mean selecting and navigating, and in these two
programs they mean it exactly: Shift+Home marks to the top, Alt+Shift+Home
unmarks that span in both FileDir and DbDo, Control+Home goes to the first item,
Control+Up and Control+Down step through marked ones, and Backspace goes up a
level. A player command wearing one of those is a false promise, however local
the dialog is, because the muscle memory is not local.

So those commands are now Alt+Shift and a letter, which Windows leaves alone and
which can carry a mnemonic: F and R seek forward and rewind five seconds, N and
P move to the next and previous chapter, T returns to the top of the track, Z
undoes a seek, A says the position and W says the track, its number and position
together. Nothing larger than five seconds has a key, because Go to time on
Alt+G says exactly where to land.

Three commands were missing from the plumbing and are now in the shared Mpv
class: chapter movement, revert-seek, and quit-watch-later.

**No tutor messages, because Lbc was not keeping its own promise.** A screen
reader reads a field's Alt key from the keyboard shortcut Windows reports for it.
A button or a checkbox carries its own caption with the ampersand in it. A text
box or a list box has no caption, so the Label above carries one, and Windows
gives the letter to the control that follows that label in focus order.

Lbc's whole layout contract is that controls are visited in the order they are
added. It was numbering the fields and leaving every label unnumbered, so in
focus order the labels sorted ahead of everything: no label was the thing before
its own field, and both the Alt key and the tutor message went missing.

Focus order is now settled in one place. Every control Lbc creates -- labels,
fields, separators, the containers a band makes, and the buttons along the
bottom -- takes the next number in a single sequence as it is added, so the
order on screen, the order Tab visits, and the order a label sits before its
field are the same order by construction rather than by luck. The buttons in the
bottom row are built right to left so the row reads left to right, and are
numbered by the order the caller named them, so Tab visits them left to right
too.

Nothing in this needs a key handler. The ampersands and the sequence are the
whole mechanism, which is what the Windows API has provided since long before
WinForms wrapped it.

**The Media Player built, ran, played -- and its dialog could not be used.**
Tab appeared to do nothing, Escape would not close it, and JAWS could not read
it, while the music carried on. Two faults, and either alone would have been
enough.

**Now playing was a clock.** The box was rewritten twice a second, because the
position was in it. Every rewrite is a change a screen reader is entitled to
announce, so the box talked over everything else: keys seemed dead because
nothing else could be heard, and the position it was so busy reporting was never
the one anybody had asked for.

The box now changes when the track changes, when play or pause is pressed, and
when the cursor moves into it -- which refreshes it first, so it is current
exactly when somebody is reading it. The position on demand is what Alt+Shift+A
and Alt+Shift+W were always for. A track name is also spoken at most once every
second and a half: a queue of web addresses that will not play walks itself to
the end in seconds, and a name for each is noise rather than information.

**And the plumbing held one lock over both the shared values and the pipe.**
That is a deadlock waiting for a slow moment: a write blocks, the caller keeps
the lock while it blocks, the reader thread waits for that same lock instead of
draining the pipe, mpv fills the pipe and stops reading, and everything stops --
with playback continuing, because mpv had already been given the list. The mpv
developers warn about exactly this shape, the first paper on this design quoted
the warning, and the code did it anyway.

Mpv.cs now has two locks and neither is ever held across anything that can
block. Nothing writes to the pipe from a caller's thread at all: commands go on
a queue and a writer thread sends them, so the interface thread can never wait
on mpv for any reason. Property changes are parsed before the lock is taken and
only the assignment happens inside it.

The queue is also handed over once the dialog is on screen rather than before
it, so a hundred tracks are not being loaded while the window is still being
born.

**A local variable that had moved into a helper was still being read.** Play
List's document reading was factored out into documentLinks_Helper, and one line
below the call still asked the old local how many characters it held:

    FileDir.cs(8026,10): error CS0103: The name 'sText' does not exist in the
    current context

The count is the useful part of that log line -- it is what separates "the
document has no links in it" from "the document could not be read" -- so the
logging moved into the helper, where the text still exists, rather than being
dropped. Play Queue's own duplicate of that log line went with it.

**BuildFileDir gained a compile action**, because chasing a compiler error one
round at a time is the wrong loop:

    BuildFileDir compile

It skips the audit, the documents, the installer and the version bump, and does
nothing but build FileDir.exe. A full build regenerates documents and an
installer that are about to be thrown away, and audits sources the compiler has
not accepted yet. When the question is "does it compile", this asks only that.
Run a full build before releasing anything; the log says so on every
compile-only run.

**The Media Player would not compile: it was written outside FileDir's own
namespace.** csc reported it three times:

    MediaPlayer.cs(333,25): error CS0246: The type or namespace name
    'LbcDialog' could not be found

Every other source in the program opens with "namespace FileDir" and names
Homer's classes in full -- Homer.Util, Homer.Media. The new file did neither, so
it could see neither FileDir's App and Lbc nor Homer's LbcDialog. It is in the
namespace now, and Homer types in it are written out in full like everywhere
else.

Worth noting for the next new file: the compiler reported the three method
signatures and stopped, so the same fault inside the method bodies was never
mentioned. Three errors did not mean three places.

**The audit did not know that a dialog control is a key.** It failed the build
over Alt+H, Alt+N and Alt+Q, three keys the Media Player plainly answers to,
because its rule was "every key named in a document must be a command key" and
those three are control mnemonics rather than commands.

The rule now reads the ampersands in the dialog sources as well, and knows that
every Lbc dialog carries Help and Close. Only Alt with a single letter is
accepted this way; Control and Alt+Shift combinations are still checked against
the command table alone, so the rule keeps its point.

FileDir.cs is deliberately not read for mnemonics: its ampersands are menu
labels, whose keys are declared in Hotkeys.ini and checked properly.

**Three habits taken from McTwit**, the Twitter client, which solved these
problems for a screen reader years ago.

Everything the player says is now also appended to the status line, so a
command's announcements can be read back with the say-status-bar key rather than
asked for again. Speech disappears; a status line does not. McTwit did exactly
this: clear the line when a command starts, append every message it produces,
and speak the same words. The shared Lbc class gained appendStatus and announce
for it, so any Homer dialog can do the same.

The queue's label now says how many tracks it holds and where they came from --
"Queue, 12 tracks from podcasts.htm, Enter plays". McTwit's list label named the
selected user and the item type for the same reason: a reader reads a list's
label every time the cursor enters the list, while the title bar is read once
and then never again.

And Alt+O, Overview, says how many tracks there are and then reads their names
straight through. That is McTwit's Yield command, and on a queue of thirty
podcast links it is faster than arrowing.

**Two additions to the shared Lbc class**, both of which its newer copy in the
other projects already had, so this converges rather than diverges: addBand and
endBand, which put related controls on one row so Tab goes from a field to the
thing that acts on it; and addButton, a button inside the dialog that does its
work and leaves the dialog open. The button row along the bottom closes the
dialog by design, which is right for OK and Cancel and useless for Play. The
Help list, the F7 control list and Control+Home and Control+End now look inside
bands as well, so a banded control is as reachable as any other.

**New Homer shared class: Mpv.cs.** mpv can run as a service rather than as a
window -- started with --idle it waits, and everything afterwards travels as
JSON over a named pipe, one message per line. That is mpv's own documented
control channel, the one its graphical front ends use, not a trick played on it.

Mpv.cs is the whole of that plumbing and nothing else: find the player, start it
with no window and no terminal, connect the pipe, drain it on a background
thread, keep the handful of properties worth knowing, and offer play, pause,
stop, next, back, seek, volume and speed. It depends on no other class, reads
mpv's shallow messages without a JSON library, and is written to be copied into
any other Homer Tools project as it stands.

Two details in it are deliberate. The reader thread never stops draining, because
a pipe nobody reads will eventually block the end that writes -- a deadlock the
mpv developers warn about. And the class runs mpv.exe as a separate program
rather than loading libmpv, which keeps FileDir's own licence unaffected and
means a media fault cannot take the file manager down with it.

A note on the design paper that preceded this: it proposed the dialog, the key
list, and the idea of taking track names from a document's own words, and all
three are here. Its later stages -- video in a panel, chapters, transcripts,
saving a playlist -- are not, and the shape of Mpv.cs leaves room for them.

## Version 5.0.62

*September 2026*

The build stopped on one ambiguous name:

    error CS0104: 'SearchOption' is an ambiguous reference between
    'Microsoft.VisualBasic.FileIO.SearchOption' and 'System.IO.SearchOption'

FileDir uses Microsoft.VisualBasic for its recycle bin support, and that
namespace declares a SearchOption of its own. Both are in scope, so the bare
name means nothing and the compiler refuses it. Written out as
System.IO.SearchOption.

The line was new -- it lists where the mpv script files landed -- so nothing
that had ever compiled was broken by it.

## Version 5.0.61

*September 2026*

**The mpv scripts had no configuration file, and that is why JAWS ignored
them.** The speech history said both halves of it in the same breath:

    Default settings are loaded
    The application currently being used is mpv.exe

JAWS knew perfectly well which program was in front. It had mpv.jss, mpv.jkm,
mpv.jsd and a compiled mpv.jsb sitting in its settings folder. It loaded the
default settings anyway.

The JAWS settings folder itself gives the answer. Every application there whose
scripts work has a configuration file beside them -- chrome, cmd, edsharp,
excel, firefox, msedge, notepad, notetab, and FileDir. Fifteen in all. mpv was
the only one with scripts and no .jcf.

So mpv.jcf is now installed with the rest. It is almost empty on purpose:
nothing in it changes a setting, and a section header with no settings under it
is a valid configuration, since JAWS takes its default for everything unnamed.
The file exists to be FOUND rather than to do anything.

Three rounds went into this: the scripts were written, then the installer was
taught to ask JAWS to reload, then JAWS was restarted by hand -- and none of it
could work, because the thing JAWS was looking for had never been written. The
directory listing had the answer in it the whole time, in the shape of what
every other application had and mpv did not.

## Version 5.0.60

*September 2026*

**The installer now asks JAWS to reload, so nobody has to restart it.**

A directory listing settled the mpv script mystery: mpv.jss, mpv.jkm, mpv.jsd
and the compiled mpv.jsb were all sitting correctly in the JAWS 2026 settings
folder while JAWS went on reporting the default script set. The files were never
the problem.

JAWS loads its compiled scripts once, at startup. Writing a newer .jsb into the
settings folder changes nothing until JAWS looks again -- and mpv had already
run in that session, so JAWS had already decided which scripts applied to it.

ReloadAllConfigs is Freedom Scientific's own answer, and their documentation
describes this exact case: recompile a script and see the effect without
restarting. It is a script function, so it has to be called from INSIDE JAWS,
and freedomsci.jawsapi is the COM object that lets a program outside ask JAWS to
run one. HomerView's installer has done this all along, and its comment records
having once chased a fault for an hour against scripts that were still the
previous build. That hour is the same hour this cost.

Called by late binding, through reflection, on purpose: a compile-time reference
would tie FileDir to a type library that exists only where JAWS is installed,
and FileDir has to run on machines with no JAWS at all. This way its absence is
an ordinary failed lookup rather than a program that will not start.

RunFunction reports that the call was SCHEDULED rather than that it finished, so
its answer is logged and nothing is claimed from it. If a command afterwards
behaves like an older build, restarting JAWS remains the certain cure, and the
log says whether the reload was asked for at all.

## Version 5.0.59

*September 2026*

**The mpv scripts did not load, and the log could not say why.** JAWS reported
the default scripts and JAWSKey+H did nothing. The install had said "99 copied,
27 compiled" and listed nine folders -- and not one word about mpv, because both
script sets were added into the same tally.

Three quite different faults produce that same silence: the files were never
written, or they were written and failed to compile, or they are present and
compiled and JAWS is simply not matching them to the player. Nothing in the log
chose between them, so the next step would have been a guess.

The mpv install now reports its own count, and then lists every mpv.jss,
mpv.jkm, mpv.jsb and mpv.jsd it can find under the JAWS settings tree. A count
of zero answers the first two possibilities outright; a .jss present with no
.jsb beside it means a compile failure; all four present means the files are
fine and the matching is the problem.

That is the whole change. No behaviour is altered, because guessing at which of
three faults this is would waste a build either way.

## Version 5.0.58

*September 2026*

**JAWS scripts for mpv, installed with the FileDir ones.** JAWS matches a script
file to the running program by name, so mpv.jss loads itself whenever mpv.exe is
the active window, with nothing to configure.

mpv is entirely keyboard driven and has no menus, so its commands are invisible.
Somebody who does not already know that 9 lowers the volume cannot find that out
from inside the player.

**JAWS key with H opens a VIRTUAL VIEW listing every command as a link.** The
view is read by line, word or character like any other document, and pressing
Enter on a line runs that command in the player. Thirty-six commands, grouped by
what a person is trying to do -- playing, seeking, the play list, volume, speed,
tracks, information, the window -- with each name leading with its verb so
moving by first letter works. Each line shows the key as well, so a command used
a few times can be pressed directly instead.

**One key, and not a new one.** JAWSKey+H is hot key help everywhere in JAWS.
Nothing else is invented, and nothing of mpv's own is taken: every mpv command
is a plain letter or an arrow with no JAWS key in front of it. The commands are
reached from the view rather than from keys, which is the point.

The first attempt at this used a numbered list and an InputBox, because the
function that makes a line into a runnable link was not known here. It is
UserBufferAddLink, and HomerView has used it all along: the second argument is a
function name written as a string, with its arguments, called when Enter is
pressed. Reading HomerView's own scripts answered in a minute what guessing
would not have answered at all.

Two things carried across from HomerView with it. The view must be DEACTIVATED
before the keystroke is sent, or the virtual buffer swallows it and nothing
reaches the player. And UserBufferAddLink is left unqualified where every other
built-in call says Builtin::, because it resolves one of our own function names
later and restricting its scope would restrict that lookup too -- a trap
HomerView records having hit.

## Version 5.0.57

*September 2026*

**mpv was never installed, and the reason was a misread error code.**

    [installMpv] winget install mpv
    [installMpv] install exit -1978335212

That code is APPINSTALLER_CLI_ERROR_NO_APPLICATIONS_FOUND -- "no packages
found". It was read here, twice, as a scope problem, and two earlier entries in
this history repeat that wrong reading. The truth is simpler and worse:
**mpv.mpv is not a winget package id**. It does not exist. Nothing was ever
installed, and the per-user retry only appeared to succeed because it also found
nothing to do.

The id is **shinchiro.mpv**, the Windows build wrapped in an installer that
registers file associations and the context menu.

**And the folder was guessed wrong.** The search looked for "MPV Media Player";
the installer creates "MPV Player". A directory listing settled it in one line
after three rounds of reasoning about PATHs and scopes. Guessing a folder name
is no better than guessing an audio address, and it fails the same way: quietly.

**Machine scope only, with no per-user retry.** A Homer Tools installer runs as
administrator and installs machine wide; anyone wanting a copy that needs no
privileges should use the zip archive instead. The retry blocks in installMpv
and installImageTools are gone. They defeated the policy and, worse, turned a
visible failure into a silent one -- which is exactly how a package id that did
not exist survived three releases.

Winget treats --scope machine as a REQUIREMENT rather than a preference: a
package with no machine-wide installer fails outright instead of quietly going
per-user. That is the behaviour this policy wants.

## Version 5.0.56

*September 2026*

**The installer and its own summary disagreed about mpv, and both were wrong.**
Everything else reported installed; only mpv said otherwise, on a machine that
plainly has it.

The installer asked "where mpv" and accepted any answer. On this machine that
answered c:\bin\mpv.cmd -- a batch wrapper -- so it decided mpv was already
present, offered Reinstall rather than Install, and never installed the player.
The summary meanwhile looked for mpv.exe in a folder called "mpv" and did not
find one, because mpv installs as "MPV MEDIA PLAYER". Two questions, two
answers, both wrong, about the same machine at the same moment.

Both now look where installers actually put things: a folder named after the
PRODUCT, not after the command. The same table FileDir itself gained last
release -- mpv as "MPV Media Player", Pandoc as "Pandoc", ExifTool as
"ExifTool", ImageMagick as "ImageMagick".

That is three places that had to learn the same lesson separately: FileDir, the
installer, and the summary. Each had its own way of asking, and each was wrong
in its own way. They ask the same question now.

## Version 5.0.55

*September 2026*

**FileDir launched from the installer's own finish page could not find what the
installer had just installed.** Scott ticked the mpv box, ticked Launch FileDir,
and the FileDir that opened reported no player. The log shows why:

    [installMpv] install exit -1978335212     machine scope refused
    [installMpv] retrying without a scope
    [installMpv] retry exit 0                 installed
    [installMpv] FAILED: mpv not found after install

mpv installed. The verification failed, and so did FileDir, for one reason: both
asked the PATH. A process inherits its environment when it starts, and FileDir
started from the finish page before winget had finished, so its PATH could not
name a program written to disk a moment later.

Broadcasting WM_SETTINGCHANGE is the usual answer and does not solve this one.
It tells OTHER programs to re-read their environment; it cannot help a process
that has already started, which is exactly the case here. So the environment is
no longer relied upon where a real location will do.

**The search now asks the PATH last, and the official location first.** In
order: beside FileDir, then the named folder each installer actually uses, then
Program Files under the command's own name, then the user's Programs folder and
winget's shim folder, then the package folder winget unpacks into, and only then
the PATH.

The named folders matter because a command's name is not its folder's name. mpv
installs as "MPV Media Player", which no rule about the command name would ever
guess. Pandoc is "Pandoc", ExifTool is "ExifTool", ImageMagick is "ImageMagick".
Those are certain, machine wide, and true the moment an installer finishes,
where a running process's PATH is only as current as the moment it started.

An earlier note here claimed -1978335212 meant mpv publishes no machine-scope
installer. That was wrong: the code means "no packages found", and the id being
asked for did not exist. See version 5.0.57.

## Version 5.0.54

*September 2026*

**Play List found no media links in a .htm directory, and the cause was the fix
made in the same round.** Say Contents was reading markup aloud, so Pandoc was
told "-t plain", which is the writer that produces prose. Plain text has no
links in it: Pandoc DELETES every address and leaves only the words. So a page
of podcast links came back as a list of show names with nothing to play.

Markdown directories still worked, because a .md file is read straight off the
disk rather than through Pandoc. That is exactly why this failed on .htm and not
on .md, and why it looked as though some podcasts worked and others did not.

The file is now read RAW when it is text, and the links are found in the markup
-- the same way the clipboard is read when a page is copied from a browser. A
format that is not text at all, a Word document or a PDF, still goes through the
extractor: its links are gone, but an address written out in the body survives.

Say Contents is unaffected and still reads prose. The two wanted different
things from the same file, and now each asks for what it needs.

**A run that found nothing left no trace in the log.** Two runs were recorded,
both successful; the failures were invisible, so a report that some files worked
and some did not could not be told from a report that the command was never
pressed. The empty case is now logged with the file and how much of it was read.

## Version 5.0.53

*September 2026*

**A name collision stopped the build.** The new branch in Play List declared
sBody for the text it had just read, and further down that same method sBody
already holds the play list being written. C# will not let one name mean two
things in nested scopes even when the two never overlap in time, so the
compiler refused it. Renamed to sText.

Worth saying plainly what this cost and what it did not. The compiler found it
in a second, which is the right tool for the job; the checks that run before the
compiler cannot see scope and were never going to. I did try adding one, and it
reported two hundred and thirteen collisions in code that compiles perfectly --
it counted braces across sibling blocks rather than following nesting. A check
that noisy teaches its reader to skim, which is worse than no check, so it was
not kept.

## Version 5.0.52

*September 2026*

**Say Contents on a web page read the markup aloud, and it really was reading
markup.** Pandoc has no writer registered for the .txt extension, and rather
than refuse it falls back to MARKDOWN. So asking for text gave back a hash for
every heading, a pair of asterisks around every bold word, and every link
followed by its address in brackets -- read out character by character.

Pandoc is now told "-t plain" by name, which is the writer that produces prose:
no hashes, no asterisks, and a link reduced to the words a person would read.
Tables survive as aligned columns.

Everything that wants text passes through that one call, so Say Contents,
Append to Clipboard, Translate File and Chat about File were all affected and
are all fixed together. Plain text as an Output Type target is better for it
too: it was quietly producing Markdown.

**Play List acts on the current item when nothing is tagged.** The same idea as
Control+C in EdSharp taking the current line when there is no selection: with no
selection, act on what is under the cursor, and act on it sensibly. A single
file is not a set worth writing a list about, so the question becomes what that
one file means, and there are three useful answers.

A play list is played. A sound or video file is played. Anything else that can
be read is searched for media links, which are then played -- the same rules
Alt+Shift+L applies to the clipboard. That last case is the useful one: put the
cursor on a directory of podcasts, press the key, and it plays, with no copying
at all.

Tag two or more files and the command means what it always meant: write a play
list of them.

The rules for what counts as a link now live in one place that both commands
call, so Play List and Play Media can never disagree about the same file.

## Version 5.0.51

*September 2026*

**A zip archive listed itself as one of its own contents.** Pressing Question
Mark on an archive spoke one item too many, and the extra one was the path of
the archive; opening the archive with Enter showed the same misleading entry at
the top of the list.

It was not a miscount. "7z l -slt" prints a block about the ARCHIVE first --
its own path, type and physical size -- then a line of dashes, then a block per
entry inside. Everything through those dashes has to be stripped, and the
pattern doing it required a BLANK LINE after them. Some versions of 7-Zip print
one and some do not. When there is none the pattern matches nothing at all, so
nothing is stripped, and the archive's own record is read as the first item.

The blank line is no longer required, and the run of dashes is counted rather
than spelled out, since its length has varied between versions as well. As a
second guard, a record naming the archive itself is dropped by name too, so a
future change to the header cannot bring the fault back.

**And an empty row at the end of every listing.** The test that decides when a
record is complete read as "A and B, or C", where it had to be "A and, B or C".
On the last line of the output the third condition alone was enough, so a row
was added whether or not any path had been read. Brackets corrected.

Checked against all three shapes of 7-Zip output, including a header with no
dashes at all: contents only, in each case.

## Version 5.0.50

*September 2026*

**A play list of ytdl searches on the clipboard played nothing, and said
nothing.** The clipboard reader knew three schemes -- https, rtmp and rtsp --
so a file full of lines like

    ytdl://ytsearch1:Albert King Crosscut Saw

read as prose. No playable line was found, so the clipboard was passed over and
the folder was played instead, with no reason given for either.

That address is worth supporting. mpv hands the whole of it to yt-dlp, which
finds and plays the first match, so a play list can name a song without anyone
having to look up a video identifier that will be wrong the day the video is
re-uploaded. It is the honest way to write a playlist of songs, and FileDir
could not read it.

Three changes. The scheme is recognised, and unlike the others it runs to the
end of the line, because a search contains spaces. It counts as direct media,
so it does not raise the warning meant for lists of web pages -- yt-dlp resolves
it to a stream, not to a page that has to be fetched and examined. And mms and
srt were added to the ordinary scheme list while it was open.

Checked against a real 202-entry play list: nothing before, all 202 after.

## Version 5.0.49

*August 2026*

**The links were found; they were the wrong kind of link.** The log shows 185
entries taken from the clipboard and mpv started, and then nothing: no sound, no
window, and no way to reach the player to stop it.

A podcast directory links to each episode's PAGE, not to its audio. Every one of
the 91 addresses in the file was an accesson.pinecast.co episode page. mpv hands
a page to yt-dlp, which has to fetch and examine it before anything can play,
and for a site it has no extractor for nothing plays at all. A hundred and
eighty-five of those, several seconds each, is a long silence.

Three fixes, and the first matters most.

**A window appears at once.** mpv used to show nothing until it had decoded
something, so a player that never got started had no window at all -- not on the
task bar, not reachable by Alt+Tab, and no way to press q at it. It now opens
its window immediately. This is the one option added back since the play list
was reduced to a plain file name, because a player nobody can find is worse than
no player.

**Direct media addresses win.** When the clipboard holds addresses that name
media outright -- ending in .mp3, .m4a and the rest -- only those are used. They
play at once and need no fetching. The extension is read before any query
string, since a podcast address usually carries tracking parameters.

**And when there are none, it says so before launching.** A list where not one
address names a media file now asks first, explaining that each page has to be
fetched, that it may fail entirely, and that a feed usually holds the direct
addresses its web pages do not. Cancel is the default button.

## Version 5.0.48

*August 2026*

**Play Media now finds links inside a document, not only lists of bare
addresses.** This is the failure with the podcast directories: a Markdown list
reads

    - [Casefile True Crime](https://feeds.megaphone.fm/casefile)

and not one line of it IS an address, so a perfectly good list of forty shows
was refused entirely. The same was true of the saved web page, where the
addresses sit inside href attributes.

Addresses are pulled out of whatever the clipboard holds, in four shapes: a
Markdown link, an HTML anchor, a rich-text HYPERLINK field, and a bare address
on its own. The link TEXT becomes the track title, so a play list made from a
directory announces the show names instead of reading URLs aloud. An address
named twice is played once, because a document usually repeats a link in a list
and again in prose.

The clipboard is also read as HTML and rich text before plain text, since a page
copied from a browser keeps its addresses in the markup and only the visible
words in the text. Asking for text alone threw the addresses away.

**Append to Clipboard keeps formatting for the first file.** Copying one web
page or Word document onto an empty clipboard now offers HTML as well as text,
so pasting into a mail message keeps the headings and links. Appending stays
Markdown: two rich documents cannot be joined without deciding whose styling
wins, and Markdown keeps headings, lists and links as text that reads well and
joins cleanly.

Windows does not take bare HTML on the clipboard -- it wants a header naming the
byte offsets of the fragment, counted in BYTES rather than characters, and a
wrong number means an empty paste. The offsets are computed and were checked
against accented text, where a character count would have shifted every one.

**Output Type moves the cursor to the file it just made**, when the filter in
effect still shows it.

**A web page FileDir creates is a .htm.** That was done two releases ago and is
in the build you have not run yet; nothing offers .html any more. The .inix
preference for files in ini format is noted and not yet done: FileDir.ini is the
settings file, and renaming it needs a migration step so nobody loses their
settings, which is worth its own change rather than being tacked on here.

## Version 5.0.47

*August 2026*

**Table.cs would not compile: it called FileDir.InixCodec, and the class is
Homer.InixCodec.** Five errors, all the same one. The namespace was assumed
rather than read, and Table.cs is itself in the Homer namespace, so the name
needs no qualifier at all.

Nothing else was wrong with it -- the method names, the argument counts and the
Section and Pair members all matched what Inix.cs declares. That is the
frustrating shape of this mistake: everything hard was right and one word that
could have been checked in a second was wrong.

So the symbol check that resolves method names now checks NAMESPACES too. Every
qualified reference in the shared sources is compared against the namespace the
class is actually declared in, across all twelve files. Run against the fixed
tree it is clean; run against what shipped it names the fault.

## Version 5.0.46

*August 2026*

**The PDF reader checkbox is ticked, and could not install its own requirement.**
PyMuPDF4LLM runs under Python, and installPdfTools.cmd stopped when there was no
Python and told the person to fetch it from python.org. That is a manual
download in an installer whose stated promise is that nothing is one -- and
since the box is ticked, anyone without Python got a failure and an errand on
their very first run.

It installs Python itself now, by winget, machine wide, like every other
component: about 30 MB. A Python installed a moment ago is not on the console's
path, so the fixed locations are searched again rather than trusting "where" --
the same trap that made FileDir report mpv missing on a machine that had it. The
checkbox label says "plus Python if this computer has none", so the size is
honest before the box is ticked rather than after.

## Version 5.0.45

*August 2026*

**ImageMagick is an optional component, for the pictures ffmpeg cannot read.**

HEIC is the reason. FFmpeg's HEIF support has been an open ticket for years, is
described upstream as partially fixed, and depends entirely on how the binary
was built -- the build FileDir uses does not have it. Meanwhile every photograph
an iPhone takes is HEIC, so the format most photographs now arrive in could not
be converted at all.

With it come camera raw from every maker (CR2, CR3, NEF, ARW, DNG and the rest),
SVG drawings, Windows icons, and the long tail of Photoshop, GIMP and
game-texture formats. Two new targets as well: a Windows icon, written with the
sizes Windows expects rather than whatever size the source happened to be, and
AVIF.

**ffmpeg keeps the ordinary work.** PNG, JPEG, BMP, GIF, TIFF and WebP go
through it as before, because it is already installed and already ticked.
ImageMagick is asked for only when one end of the conversion is a format ffmpeg
cannot reach. A PNG becoming a JPEG never touches it; a PNG becoming an icon
does.

Four details that decide whether the results are any good. An SVG has no size
until it is drawn, and ImageMagick's default of 72 dots per inch turns a full
page into a postage stamp, so it is drawn at 300. A raw file, a Photoshop file
and an animated GIF all hold several images, and without asking for the first
one every layer and thumbnail is written as its own numbered file. An icon is
written at eight sizes, which is what an icon is for. And a transparent picture
becoming a JPEG is flattened onto white, or the clear parts come out black.

Only "magick" is looked for, never "convert": since ImageMagick 7 that is the
single command, and Windows has its own convert.exe which formats disks.

The checkbox is not ticked. ffmpeg already covers the common formats, so this
serves people with phone photographs or a camera and nobody else. Its licence is
derived from Apache 2.0, so unlike ffmpeg there is no GPL question.

**Not added: images to PDF and PDF to images.** ffmpeg cannot, and ImageMagick
looks like the answer, but PyMuPDF is already installed for the PDF reader and
does both directions better. ImageMagick also ships a policy file that disables
PDF by default, a hangover from the 2018 Ghostscript vulnerabilities, so it
would fail out of the box with an unhelpful message.

## Version 5.0.44

*August 2026*

**A web page FileDir creates is a .htm, never a .html.** That is the Homer Tools
convention across every app, and Output Type was offering .html for four of its
target lists: documents, legacy Office files, PDFs and tables.

Both spellings are still READ -- the world writes both, and Pandoc is handed
either without complaint -- and a .html file already on disk keeps the name it
has. This decides only what gets written. The pair of rules that stop a file
being offered its own format still covers both spellings, so a .html file is not
offered a "Web page" target and a .htm file is not either.

The audit refuses any conversion target named .html, and refuses a build that
would generate .html documents. Tested by putting one back, which it caught.

## Version 5.0.43

*August 2026*

**Tables convert between every format that can hold one, .inix included.** They
could not before, and the gaps were worse than they looked.

.inix was read as raw text and written not at all, so the format FileDir's own
tools use for a list of records could not become anything else. .xlsx gave up a
heap of loose strings with the rows and columns thrown away -- fine for reading
a spreadsheet aloud, useless for converting one. And Pandoc reads .csv and .tsv
but writes neither, so those were input only.

Added Table.cs, which reads .inix records, .csv, .tsv, .xlsx and a Markdown pipe
table, and writes .inix, .csv, .tsv and Markdown itself.

**A Markdown pipe table is the intermediate**, for the targets FileDir does not
write. The rows go out as a pipe table and Pandoc turns them into a real table
in a Word document, a web page or an OpenDocument file. One intermediate serves
every one of them, which is the arrangement the PDF reader already uses. So the
round trip runs both ways across the whole list:

    inix <-> csv <-> tsv <-> xlsx in <-> md <-> docx, html, odt out

Three details that decide whether this works on real files. The separated-values
reader understands QUOTING, because a comma inside a quoted field is the entire
reason quoting exists and a naive split on commas breaks every address and every
"Surname, Forename" ever exported. The .xlsx reader places each cell by the
LETTERS of its reference, so an empty cell in the middle of a row stays a gap
rather than shifting every later value one place left, and it reads a numeric
cell from its own value rather than the string table. And a .csv is written with
a byte order mark, or a spreadsheet opening it guesses the code page and turns
every accented letter into rubbish.

Reading a spreadsheet as TEXT now produces a Markdown table too, so Say Contents
and Append to Clipboard give the rows and columns rather than a heap of strings.

**Writing .xlsx is deliberately not here.** It needs the whole Open XML package
written correctly -- styles, shared strings, relationships -- and a spreadsheet
that opens with a repair warning is worse than one that was never written. A
table becomes .csv instead, which every spreadsheet opens directly.

## Version 5.0.42

*August 2026*

Loading a folder into a window is substantially faster, and the reason was in
one line.

**The list text came from a DataTable EXPRESSION column.** DisplayFields carried
an Expression joining six columns, and the DataTable expression engine parsed
and evaluated it for every row. That engine is a general-purpose interpreter: it
boxes each value and walks a parsed tree. For a folder of ten thousand files
that is ten thousand interpreted evaluations to produce ten thousand string
joins -- and it ran again every time a tag was set, on every row that changed.

It is an ordinary string column now, and the text is identical, checked
character for character against what the expression produced.

**Four places add rows and twenty-five set a tag.** Rather than edit
twenty-nine call sites, the table is hooked once: a RowChanged handler fills the
column for a new row and a ColumnChanged handler updates it when a column that
shows actually changes. That is not merely less typing -- a hook cannot be
forgotten by the next command that sets a tag, and twenty-nine edited sites
could be.

**The folder is streamed rather than gathered first.** GetFileSystemInfos builds
an array of every entry before the first row can be added, so a very large
folder allocated the lot and showed nothing meanwhile. EnumerateFileSystemInfos
hands entries over as the directory is read.

**Row loading is bracketed by BeginLoadData and EndLoadData**, which turns off
constraint checking and index maintenance for the fill, with EndLoadData in a
finally so one unreadable entry cannot leave the table in loading state for the
rest of the session.

Worth recording what was already right, since it is the usual culprit
elsewhere: the loader takes attributes, times and lengths from the enumeration
itself, where Windows returns them with each entry, rather than asking
File.GetAttributes and File.GetLastWriteTime per item -- which would be three
more trips to the disk for something already in hand. The older fillTable does
ask that way, and is dead code; it is left alone rather than fixed, since
nothing calls it.

## Version 5.0.41

*August 2026*

Traced and audited the four Quick commands. The Internet Explorer scraping was
already gone -- Quick URL used to run WebGet.exe to read IE's address bar, and
since Internet Explorer no longer exists on Windows it took the address from the
clipboard instead, which works with every browser. That stands, and the comment
saying so stays with it.

What the tracing found was that neither Quick command checked the name it was
about to use.

**A name with ordinary punctuation in it failed with a raw .NET exception.** A
page called "Q: what now?" or a file called "report: final.docx" makes a path
Windows refuses, and what a person got was a message about an illegal character
in a path. Both commands now clean the name by the same rule Rename to Identify
Content uses: dashes, commas, periods, parentheses, apostrophes and underscores
are kept because they occur in real titles, and every run of anything else
becomes one space.

**An empty name made a file called ".lnk"** -- invisible in the list and
impossible to pick again. Refused now, with the reason.

**A reserved device name** such as CON or LPT1 cannot be a file however it is
spelled, and was not checked. Refused, saying why.

**Quick URL would write a link with no address in it**, which opens nothing and
then sits in the Quick folder looking like a link for ever. And an address
pasted without a scheme -- just a host, which is half of what people paste --
was written as it stood, where Windows will not follow it. It gets https now.

**Quick Shortcut would make a shortcut to something that does not exist.** The
path field is editable, so a typo produced a link to nothing, and the mistake
only showed the next time the link was followed. Checked when it is made.

Both commands now say what they added rather than "Done!", and both create the
Quick folder if it has been removed. Tested against twelve names, including
punctuation, empty, reserved and over-long: every one either produces a valid
file name or is refused with a reason.

## Version 5.0.40

*August 2026*

**The history of folders visited was recorded in one place only: the MdiChild
constructor.** So a folder was remembered when a NEW WINDOW was made for it, and
at no other time. Going to a folder that already had a window recorded nothing
at all, because activate_Helper activates that window and returns before any
constructor runs. The Quick folder on the Accent key is the everyday case: go
there twice and only the first visit existed.

Every arrival now passes through App.recordVisit, including the one that was
being lost. Arriving where you already are is not counted, so refreshing does
not fill the history with the same entry, and the list is capped so a long
session cannot grow without limit.

**Alt+LeftArrow and Alt+RightArrow are Go Back and Go Forward.** They were
second keys for Previous and Next Window, which is not what those keys mean in
any other program and not what anyone reaches for them expecting -- the
behaviour reported as broken was the behaviour as written. Window cycling keeps
Control+Tab and Control+Shift+Tab, which is where it belongs and always was.

Going back does not itself record a visit, or back and forward would chase each
other: each step back would append an entry and there would never be anywhere
forward to go. A folder deleted since the visit is stepped over rather than
reported as a dead end, so one stale entry cannot block the way back. Going
somewhere new after going back discards the forward path, as a browser does.

**Alt+R reads the same history**, showing each folder once with the most recent
first. The history keeps every visit in order because back and forward need
that; a list to pick from wants each place named once. One record, two questions
asked of it, so the list and the arrows can no longer disagree.

## Version 5.0.39

*August 2026*

Traced and audited the two character-encoding commands, Shift+2 and Control+2.
The move off the retired Encoding.exe was already done -- detection is the Ude
library, a port of the Mozilla universal detector, and conversion is .NET's own
encoders -- and the tracing found four faults in what replaced it.

**Convert Encoding overwrote the clipboard.** A debug line, Clipboard.SetText of
a list index, ran every single time the command was used. Beside it, the
remembered choice was looked up in upper case while the list holds lower case
names, so it never matched and the list always opened at the top rather than at
what was chosen last.

**Converting a file that is not text destroyed it.** The converter read the
bytes as text and wrote them back, which rewrites every byte that would not
decode. Running it on a picture left a .bak copy and a ruined original, which is
not a rescue anybody wants. It is refused now, by name, with the reason.

**The detector read whole files into memory.** Asking the encoding of a two
gigabyte video read two gigabytes. It reads a megabyte at most, which is far
more than the detector needs: the Mozilla detector settles within a few thousand
bytes.

**Neither command asked whether the file was text at all.** Reporting an
encoding for a JPEG is a made-up answer. Shift+2 now says so plainly, and says
something sensible for a folder as well.

The test is a zero byte in the first eight kilobytes. Text in any encoding this
handles does not contain one and virtually every binary format does, with UTF-16
the exception -- it is full of zeros -- so a byte-order mark settles that case
first. Checked against ASCII, UTF-8, UTF-16 in both orders, windows-1252, an
empty file, PNG, JPEG, a Windows executable, a zip and an MP3.

No NuGet package was added. Ude was already here and doing the detection, and
everything else is in the base class library.

## Version 5.0.38

*August 2026*

**Sizes are spoken in a form a person can take in at once.** Shift+S said
"1610612736 bytes". That is exact and useless: nobody holds a ten-digit number
in their head, and hearing it read out digit by digit is worse. It now says
"1.5 gigabytes".

The rules, and the reason for each. **"k" for kilobytes**, because a screen
reader reads KB as two letters and everyone knows what k means on a file size.
**"megabytes" and "gigabytes" in full**, because MB and GB read as letters too
and the words are short enough to say. **One decimal place at most, and only
below ten**: "9.4 megabytes" carries information where "94.3 megabytes" is a
number nobody keeps. That is the ordinary significant-figures habit, and it
never prints a pointless ".0". **The noun matches the count**, so "1 byte" and
"1 megabyte" are singular, and zero is said plainly as "0 bytes". Sizes are
divided by 1024, matching what File Explorer shows for the same file, so the two
never disagree in front of somebody.

The Yield commands were saying raw byte counts too, in six places altogether.
They all use the one rule now, because Shift+S and Control+Y answering the same
question differently about the same folder would be worse than either.

Humanizer was considered and not used. Its ByteSize humanizer is good work, but
it says "1.15 GB" -- an abbreviation, two decimal places -- which is not what is
wanted here, and it would add a NuGet package to a .NET Framework 4.8 build,
which is the Span trap that already cost this project a silent failure in 2htm.
Nothing to gain and a dependency to lose.

The exact byte count has not gone anywhere: it is still the Size column in the
list and still in the status line, for when precision is the point.

## Version 5.0.37, the public release

*August 2026*

FileDir 5.0 is released. The beta label is gone from the installer, from the
About box and from the documentation, because the work it stood for is done:
the program has been rebuilt, every command it advertises answers to its key,
and the machinery that checks all of that runs on every build.

What arrived since the rebuild began, in the order a person meets it. Files
convert between formats in batches, documents through Pandoc and media through
ffmpeg, with PDFs read for their structure rather than flattened. Files rename
themselves from the title inside them. Duplicates are found anywhere below a
folder, compared byte for byte, and gathered into a window that behaves like any
other. Media plays from the folder, the tagged files, or a play list copied from
anywhere, web addresses included. Everything a file knows about itself appears in
one alphabetical list. Documents translate into any language, and questions can
be asked about them, on this computer and nowhere else. Every session is logged
and one key hands the log over.

None of the AI features send anything anywhere, which is the point of doing them
locally rather than through a web service.

Rewrote the announcement for the release, within the length a LinkedIn post
allows.

### The special folder list

*August 2026*

**The special folder list, Control+Shift+G and Control+Shift+O, is rebuilt from
the official one.** It offered whatever it found by walking Shell.Application
namespaces 0 to 99 and then the Environment.SpecialFolder enumeration, taking
whatever names those gave. Three things were wrong with that.

The two sources disagree about naming, so the list mixed "Documents" with
"MyDocuments" and "CommonApplicationData" -- the enumeration's member names,
which are not what Windows calls those folders.

It offered whatever numbered slots happened to exist, which varies by machine.

And it could not offer **Downloads** at all, because .NET's enumeration has no
member for it. The folder people use most was missing from a list of special
folders.

The list now comes from SHGetKnownFolderPath, which is how Windows itself
answers this question and knows every one of them. Fifty folders are named, plus
the temporary folder, which is not a known folder and is worth having. A folder
this Windows does not have is left out rather than shown broken, and two
identifiers pointing at one place are listed once.

Every name is the official one, with a qualifier added where two would read
alike, and each is unique when compared without regard to case: "Documents" and
"Documents, Public", "Program Files" and "Program Files, 32-bit", "Start Menu"
and "Start Menu, Common". The qualifier goes after the noun so that both entries
begin with the word being looked for, which is what matters when the list is
read aloud or navigated by first letter.

## Version 5.0.36

*August 2026*

**The playing commands no longer ask anything.** Alt+Shift+L put up a list --
sound and picture, or sound alone -- before starting. That is a menu in front of
a command whose whole purpose is to begin playing. The default is the whole
experience, picture included, and mpv has its own keys for everything else.
Play List no longer asks either: it writes the list and plays it.

**The play list is now named as a plain argument, not passed with --playlist.**
Typing

    "C:\Program Files\MPV Player\mpv.exe" c:\users\jamal\downloads\temp.m3u

at the Run box played the very list FileDir could not, which settled where the
fault was. mpv opens a play list perfectly well when it is simply named -- its
own manual says "You can play playlists directly, without this option" -- and
--playlist applies security rules of its own that a list of web addresses can
fall foul of. Every other option was dropped with it: each one is a further
chance for the list to be refused, and the default experience is the whole one.
Only the yt-dlp location is still passed, because mpv cannot find FileDir's copy
without being told.

**A player that closes at once is now noticed.** mpv exits immediately when it
refuses a list, and FileDir was announcing "Playing" regardless, leaving a person
waiting for sound that was never coming. The process is watched for two seconds,
and if it has gone by then, the exact command line is shown along with the path
of the play list, so the same line can be tried by hand.

**And it did not play at all, for a reason worth recording.** The log shows
FileDir launching c:\bin\mpv.cmd -- a batch wrapper sitting in a folder early on
the PATH, while the real player was in Program Files. A wrapper that does not
forward its arguments swallows the play list silently, and there is no way to
tell from outside which kind it is.

Accepting .cmd and .bat was right; taking one in preference to a real program
was not. And the two-pass search written to fix that DID NOTHING for a release,
because one line inside it still called the old findTool, which accepts every
runnable extension -- so the pass meant to find only real programs returned the
wrapper on the PATH before it ever looked in Program Files. The code was
written, shipped, and asked the wrong question. It now asks for the extensions
of the pass it is in.

The search runs twice: the first pass accepts only .exe and .com,
and only if that finds nothing does the second accept a wrapper, because a
wrapper is better than no player at all. The arguments handed to the player are
written to the session log as well, so the next failure of this kind can be read
rather than guessed.

## Version 5.0.35

*August 2026*

The build closes FileDir itself rather than asking you to.

A build stopped with "Access to the path is denied", which explains nothing, so
the previous release taught it to name the process holding the file. That is
better, and still not good enough: being told to close something and build again
costs a whole build to learn what the build could have done itself. It happened
twice in an hour.

FileDir holds nothing a person typed, so closing it loses nothing. The build
asks the window to close the way Alt+F4 does, which lets FileDir save its
settings on the way out, waits five seconds, and only then ends a program that
ignored the request. A holder that will not close at all still stops the build,
named. Anything that is not the file being replaced is left alone: processes are
matched by full path, so a program of the same name elsewhere is never touched.

## Version 5.0.34

*August 2026*

**Rename to Identify Content, Control+Shift+I.** This is renTitle, the command-line utility,
brought inside FileDir and made to work on more than the files it happened to
suit.

renTitle asked ExifTool for one named tag -- `-filename<${title;}` -- and let
ExifTool do the renaming. That works when the tag is called Title and does
nothing at all otherwise, which is why a second copy of the batch file existed
asking for `bookname` instead. ExifTool reports thousands of tags across
hundreds of formats and they disagree: a PDF has Title, an MP3 has Title and
Album, a photograph has ObjectName, Headline, Caption-Abstract and Description,
an EPUB has BookName.

So every field is read, the ones whose NAME is about a title are kept, the ones
that are title-like but never a title are thrown out, and the LONGEST of what
remains is taken.

The exclusions matter as much as the matches. Half the tags containing the word
"name" are about the camera, the lens, the software or the file itself, and
without a second list a photograph gets named after its lens and a PDF after
pdfTeX. Fields naming the COLLECTION a file belongs to are excluded too --
album, show, product -- and that one came out of testing: on a real MP3 tag set,
"Al Green Greatest Hits" beat "Let''s Stay Together" on length alone and named
the song after the record it came from. Longest wins only among fields that
describe THIS file. A value with no letters in it is skipped as well, since a
date or a duration is not a name.

Tested against the tag sets of a photograph, a PDF, an MP3, an EPUB, a video and
a bare scan: caption, title, song title, book name, video title, and nothing at
all for the scan, which is right. Length is a crude measure of how much somebody bothered to
write, and it works: a photograph carrying both IMG_4021 and "Sunset over the
Cascades from Rattlesnake Ridge" gets named the second. Values under four
characters are codes rather than titles, values over 120 are abstracts, and a
value that merely repeats the current file name is ignored.

The sanitising follows renTitle's rules. Dashes, commas, periods, parentheses
and apostrophes are KEPT, because they occur naturally in a sentence and a name
reads wrongly without them. Capitalization is preserved exactly -- somebody
chose it, and lowercasing a title loses its proper nouns. Everything else is
dropped, and each run of dropped characters, including underscores, becomes a
single space, so "Sunset_over__the:Cascades" becomes "Sunset over the Cascades"
rather than running together. A name is never left ending in a period or a
space, which Windows will not keep, nor starting with a dash, which command-line
tools mistake for an option. An over-long title is cut at a word.

When a name is already taken, -01, -02 and so on are added to the ROOT, so the
extension still says what the file is: Sunset-01.jpg, never Sunset.jpg-01.

Every rename is shown first, with the field each title came from, and every file
that could not be renamed is listed with the reason. Nothing is overwritten.

**The build now says WHY it cannot replace a file.** A build stopped with
"Access to the path 'C:\FileDir\FileDir.exe' is denied", which is what .NET
says and explains nothing. The reason was that FileDir was running, started with
Alt+Control+F and never closed.

Before removing a build output, the build looks for a process holding that exact
path -- compared by full path, so a program of the same name elsewhere is not
blamed -- and CLOSES IT. Naming the process was already better than "access is
denied", but being told to close something and build again still costs a whole
build to learn what the build could have done itself. FileDir holds nothing a
person typed, so closing it loses nothing.

Politely first: CloseMainWindow asks the window to close the way Alt+F4 does, so
FileDir saves its settings on the way out. Only a program that ignores that is
ended, and only after five seconds, because a build must not wait on something
that is not going to answer. A holder that will not close at all still stops the
build, named.
A read-only attribute, the other ordinary cause, is simply cleared. Anything
else is reported with the system's own words and a note to look for a virus
scanner or an Explorer preview pane.

**Rename to Identify Content no longer asks first.** Renaming is not deleting:
the file is still there, still tagged, and a name that turns out wrong can be
changed again. The dialog made the quick thing slow and put a wall of text
between the command and what it had already been asked to do. Each rename is now
spoken as it happens, the cursor lands on the renamed file when the filter in
effect still shows it, and every detail -- including which field each title came
from and why a file was skipped -- goes to the session log.

Reorder Names keeps its confirmation, because it changes many names by a rule
rather than one name from its own contents, and reading the plan is the point.

**A play list on the clipboard was rejected because of what surrounded it.**
Alt+Shift+L found nothing to play in a perfectly good .m3u of forty YouTube
addresses. The file was not the problem: Append to Clipboard heads each file's
text with the file NAME and ends with a rule and "End of Document", so the list
arrived with three lines of packaging around it -- and the classifier threw
everything away the moment it met one line that was neither an address nor a
file.

That looked careful and was useless. Unplayable lines are passed over now, and
the test moved to the proportion: at least two playable lines, and at least half
of the real content. A list wrapped in headings passes; a page of prose with one
address in it still does not, which is the case the strictness was for.

**The first line of the text is a LAST resort, and only for files that have
lines.** A first line is often not a title: a date, a byline, "Chapter One", or
the opening words of a sentence that runs on. Metadata is asked first and is the
better answer, especially for a binary file, where a "first line" is not text at
all. So the fallback runs only when the metadata yields nothing AND the format
is one the extraction chain understands.

**Rename to Initial Line is gone, folded into this.** Two commands asking "what
should this file be called" is one too many, and the second was on Control+Shift+J,
which is mnemonic for nothing. Rename to Title takes the old command's key and
its behaviour as a FALLBACK: metadata first, and when there is none, the first
line of the text.

The fallback is better than the command it replaces. The old one read only what
2htm could reach; this reads through the whole extraction chain, so a Word
document or a PDF works as readily as a text file. Markdown heading marks and
underlines are stripped from the line, since they are decoration rather than
part of the title, and the same length bounds apply as to a metadata field: too
short is not a name, too long is a paragraph.

ExifTool missing is no longer fatal either. It says so once and carries on with
the text, so a folder of notes can be renamed on a machine that has no media
tools installed.

Control+Shift+J is free again.

## Version 5.0.33

*August 2026*

**FileDir said mpv was not installed on a machine that had it, three times, and
both guesses about why were wrong.** The directory listing settled it, and there
were two faults, either of which alone was enough.

The search looked only for `.exe`. That machine's PATH held `c:\bin\mpv.cmd`, a
wrapper, which runs mpv perfectly well and was walked straight past. Every
runnable extension is now tried -- .exe, .com, .cmd and .bat, in that order --
and a batch file is started through the command interpreter, since the process
object cannot start one directly.

And the search looked for a folder named after the command. mpv installs into
**"MPV Player"**, not "mpv". Any folder under Program Files, Program Files
(x86) or the user's Programs folder whose NAME CONTAINS the tool name is now
examined, which is how a program is actually named on disk.

**And the message now says where it looked.** Three rounds went by with nothing
to go on but "not installed", each answered by another guess. When a tool is not
found, FileDir lists every place it tried, so the next report can be answered
once. The same list goes to the session log whether the search succeeds or
fails.

That is the lesson worth keeping from this one: a failure that cannot be
diagnosed from its own message costs more rounds than the bug did.

## Version 5.0.31

*August 2026*

Three faults from testing, and one of them explains a contradiction.

**An .m3u could not be appended to the clipboard.** FileDir said it did not know
how to read it as text, which is absurd for a play list. The list of extensions
that are already text simply lacked it, along with .m3u8, .pls, .url and the
subtitle formats. It now has them. Saving a copy as .txt was a fair workaround
and should never have been needed.

**The installer offered to REINSTALL mpv while the Results box said it was not
installed, and both were telling the truth.** The installer's shell was started
after winget put mpv on the machine path; FileDir was started from a desktop
shortcut by an Explorer that had been running since before the install. A
process inherits the environment it was born with, so FileDir's path did not
have mpv in it and would not until the next sign-in.

Asking the path is therefore never enough for a tool that may have been
installed minutes ago. Homer.Media.findInstalled now looks beside the program,
on the path, in Program Files, in the user's Programs folder, in winget's shim
folder, and finally inside the package folder winget unpacks into, which no path
ever mentions. ffmpeg, ffprobe, yt-dlp and mpv all use it, and the Results box
searches the same places, so the installer and the program can no longer
disagree about what is on the machine.

**The Results box named the wrong key for translation.** It said Alt+Shift+L,
which moved to Alt+Shift+F7 when Translate File was aligned with EdSharp. That
text lives in summarizeSetup.ps1 and the rename never reached it, and because
Alt+Shift+L is still a real key -- Play Media now -- it read as plausible
nonsense rather than an obvious error.

A new check refuses any key named in a document or script that the program does
not have. It caught five more stale references at once: a whole paragraph in the
guide still describing the Timer on F12, Shift+F12 and Alt+F12, and Configuration
Options and Manual Options given as Control+F2 and Alt+F2 in the tutorials, which
were wrong before this release. It would NOT have caught the Results box, since
Alt+Shift+L still exists; renaming a key still means reading every shipped file,
and the audit cannot know which sentence was about which command.

The check itself then failed a build, on a working note that mentions EdSharp's
Alt+Control+E: a real key, of another program, in a document no user ever sees.
It read every .md in the folder, where it should read only what the installer
ships, which is what a user can read. Scope corrected.

And the audit told the reader that System.Memory.dll "will be built before the
installer is compiled", which is nonsense: it is a third-party assembly that
ships when present, not build output. Both land in the same list of files whose
absence is not a fault, and the message now tells them apart.

The hotkey table also gained the spelled forms of two keys it recorded only as
symbols, so Shift+Period and Shift+Comma are now written down as the tag and
untag keys they have always been.

## Version 5.0.30

*August 2026*

Three commands taken from KeyLine, the first of which fixes a bug that could
lose files.

**Tag Duplicate Files deleted them.** The command was called Tag, and it called
File.Delete on every duplicate it found: no confirmation, no way back, and a
comment beside it saying it had been done for one particular job and never taken
out again. It also compared files by reading them as TEXT, so two different
pictures whose bytes happened to decode to the same string counted as identical,
and one was deleted.

It now groups by size, hashes only the groups with more than one member, and
compares the bytes of a hash match before tagging anything -- because "near
certain" is not good enough before somebody deletes something. It tags and says
so. Delete Tagged removes them, after the confirmation that command already
asks.

**Tag Similar Files, Alt+Shift+comma.** From KeyLine's delSimilar. It groups
content.pdf with content-1.pdf, content_2.pdf, content (3).pdf and
content[4].pdf, tagging all but the largest, on the reasoning that a partial
download is smaller than the whole. A different extension is a different file,
not another copy.

The separator is required, and that is the whole difficulty of the rule. Testing
it against real names caught the fault: without a required separator, chapter1
and chapter2 group together, and one of a book's chapters gets tagged for
deletion. KeyLine's own comment says not to match chapter1 or part2, and now
neither does this.

**Translate File moved to Alt+Shift+F7, matching EdSharp.** EdSharp puts
Translate Language on that key, and the whole F7 row was free here, so the two
programs can agree. Alt+Shift+L was a poor choice anyway: it named the feature
rather than the family, and it took a letter better spent elsewhere.

**Play Media, Alt+Shift+L**, is what that letter now does. It plays the
clipboard when the clipboard holds something playable, and otherwise the tagged
files, and otherwise everything playable in the folder.

The clipboard first, because a play list of web addresses is as playable as a
folder of MP3 files once yt-dlp is beside mpv, and the clipboard is where such a
list arrives: copied from a mail message, a web page, or a file open in EdSharp.
mpv reads the clipboard perfectly well at run time -- clipboard/text is a read
and write property, native support is on by default, and Windows has its own
backend -- and Control+V inside the player appends the file or address in the
clipboard to the play list. But that is ONE entry: there is no
--playlist=clipboard and no clipboard:// protocol, and --playlist takes a file
name. A forty-track list cannot be handed over that way.

So FileDir writes the clipboard to a temporary play list and hands mpv that. It
could pipe the same text to --playlist=- instead; a file is chosen deliberately,
because it can be replayed, saved or opened as a virtual folder afterwards,
where standard input can be handed over only once. Control+V still works inside
the player for queueing one more thing while listening, and the guide says so.

The clipboard is used only when it looks playable: every line must be a web
address or name a file that exists. One line of ordinary prose and the whole
thing is ignored and the folder is played instead, so the command never does
something surprising with whatever happened to be copied last. #EXTM3U and
#EXTINF lines are kept exactly as they are, since that is where a play list
keeps its track titles.

Two things are passed to mpv that it would otherwise get wrong. yt-dlp is named
outright when FileDir has it, because mpv looks for it on the path and FileDir
may hold the only copy, beside its own program where mpv would never look --
without which a list of web addresses fails saying nothing useful. And the
player is told to keep going when an entry fails, because a list of forty
addresses will have one that has been taken down and stopping there would lose
the other thirty-nine.

Failing a playable clipboard, it plays the tagged sound and video files, and
failing those, everything playable in the folder, in the order the window is
sorted. Play List writes an .m3u worth keeping; this is the other half of
playing, which is most of it -- hear these now, keep nothing. That last part is the useful bit: sort by date and it plays in
date order, which is how a recording session or a downloaded series wants to be
heard. The list goes to a temporary file nobody has to name or tidy up.

What counts as playable is asked of Homer.Convert, which already keeps the
audio and video lists Output Type uses, so a format added there is playable here
too without a second list to keep in step.

**mpv is an optional component, and Play List is how it is reached.** No new
key: a play list already says "these files, in this order", which is exactly
what a player needs, and hanging playback off it means no second way of choosing
files and no key to learn. FileDir has few keys left, and this one was already
the right place.

Control+Shift+L still writes the .m3u as it always did. When mpv is installed it
then asks what to do with it: save it only, play it with sound and picture, or
play it with sound alone -- the last because half of why anyone plays from a
file manager is a talk or a lecture, where a video window only gets in the way.
The answer is remembered. Run the command a second time while sitting on a play
list and it plays that one instead of wrapping it in another, which is what
makes the .m3u worth keeping.

mpv is left to run on its own rather than waited for: it is a player, and
FileDir should not sit frozen while somebody listens. Its own keys work in its
window, which is the point of using it rather than growing a player inside
FileDir.

Without mpv the command behaves exactly as it always has. A person who does not
play media from the file list sees no change at all.

The checkbox is NOT ticked, and it sits last among the installs. mpv statically
links its own copy of ffmpeg, which FileDir already carries, so a good part of
the 60 MB is a second copy of something already on the machine. It buys playback
and nothing else: conversion is ffmpeg's job and stays ffmpeg's job.

**Find Duplicates in Tree, Alt+Shift+J.** KeyLine's delDupes examines a whole
directory tree, which Tag Duplicate Files cannot: that one works on the list in
front of it. This walks the current folder and everything under it, and opens
every duplicate it finds as a VIRTUAL FOLDER rather than in a dialog of its own.

That is the better answer, and FileDir already had the mechanism. A virtual
folder is a window like any other, so every command works in it: hear a name,
its size and its date, read what is inside a file with Question Mark, open one
to check before deciding, tag a range with F8, invert the tagging, and then
Delete Tagged, which asks before it deletes. Nothing new to learn and no special
case. The list is also written where Open Virtual Folder will offer it again, so
the same set reopens without walking the tree twice.

Only duplicates are listed, never the first copy of anything, so Tag All
followed by Delete Tagged leaves exactly one of each file on disk.

The tree is walked a folder at a time rather than with the framework's recursive
search, which throws the moment it meets one folder it cannot open and loses the
whole result; here an unreadable folder is skipped and noted in the log.
Junctions and symbolic links are skipped, because one pointing at a parent walks
in a circle until the stack gives out. Files are grouped by size first, so most
are never read at all, and empty files are ignored: they are all identical to
each other, which is true and never useful.

**Reorder Names, Alt+Shift+K.** From KeyLine's reorder. A single leading digit
is padded with a zero, so 2name sorts before 11name instead of after it; ReadMe
sorts to the top, along with index, introduction and overview; and licence,
contributing, change log, credits and the rest sort to the bottom. Every rename
is shown before anything happens, and a name already taken gets another.

Not taken from KeyLine, and why: listFileProperties, because Type Extended
already shows the same shell columns plus what ExifTool reads, in one sorted
list; ListInstalledPrograms, because querying Win32_Product triggers an MSI
consistency check on every installed package and can reconfigure software as a
side effect; listStartupCommands and phoneNumber, because neither is file work.
mainly.py, which pulls the article out of a saved web page, is worth having and
needs Python with a package, so it belongs with the PDF reader rather than here.

## Version 5.0.29

*August 2026*

**Say Contents and Append to Clipboard failed, and failed silently.** The cause
was not a missing Microsoft Office, which was the first guess and the wrong one:
the tester had Office installed. It was 2htm being unable to load System.Memory.

On .NET Framework 4.8 a package whose members are declared with Span needs
System.Memory.dll beside the executable. Without it 2htm prints "Could not load
file or assembly 'System.Memory, Version=4.0.2.0'" and "Failed to convert 1
file", and then **exits with code 0**. Every caller that trusted the exit code
concluded all was well, so a person pressed Question Mark and heard nothing at
all. The same fault had already skipped nine documents in a build on the
developer's machine, hidden the same way.

Three fixes for that. 2htm's words are read rather than its exit code, and a
failed assembly load produces a message naming the missing file and where to put
it. The installer ships System.Memory.dll when it is in the FileDir folder. And
the audit warns when 2htm.exe is present without it.

**The extraction chain is rebuilt so nothing fundamental depends on a commercial
product.** 2htm is now last rather than first:

1. A file that is already text is read.
2. **Pandoc** handles docx, odt, epub, html, rtf, Markdown, reStructuredText,
   LaTeX and CSV. Free, already installed for the conversion commands, and the
   list was checked against pandoc --list-input-formats rather than assumed.
3. **pptx and xlsx are read by FileDir itself**, straight out of the archive.
   Pandoc reads neither, and both are zip files full of XML; FileDir already
   carries a zip library, so this needs no Office, no COM and no new package.
   Slides are gathered in numeric order, since slide 2 sorts after slide 10 by
   name.
4. **PDF is read by PyMuPDF4LLM through Python**, which is EdSharp's
   arrangement adopted whole: pdfRich.py and installPdfTools.cmd come across
   unchanged in method. It reads a PDF's own structure -- font sizes become
   heading levels, bullet runs become lists, ruled areas become Markdown tables
   -- so a PDF arrives with everything a screen reader user navigates by, rather
   than as a wall of plain text. No Microsoft Word anywhere in it.

   This matters more than it first looks. 2htm reads a PDF through Word's PDF
   Reflow, so its PDF support was Office support all along, which is exactly
   what the reborn Homer Tools are meant not to depend on.
5. **2htm** is the last resort, for the 1997 .doc, .ppt and .xls, where there is
   no reasonable alternative, and as a second try for a PDF the reader could not
   manage.

The PDF reader is a ticked checkbox on the installer, probed like the others by
asking the recorded interpreter to import the package. A machine may carry
several Pythons and only one of them will have it, so installPdfTools records
which one it used, and FileDir and the Results box both ask that one.

Worth doing regardless of the assembly fault: a machine with a broken 2htm now
loses only PDF and the 1997 formats rather than everything.

**Tracing the chain by hand found three more faults, all the same shape: two
tables that had to agree, and did not.**

Three separate lists claimed to say what Pandoc reads. One routed .bib, .jats,
.opml and .tsv to Pandoc; the next refused them because its own list lacked
them. A third called .pptx and .xlsx Pandoc-readable, which they are not --
Pandoc writes those formats, it does not read them. There is one list now, and
every place that asks whether Pandoc can read something asks it.

.pptx and .xlsx were categorised as documents, so Output Type offered them the
ten document targets and the converter then refused all ten. They have their own
category now, as does PDF, and both are extracted first and handed to Pandoc as
Markdown -- so one rich conversion serves every target, which is what EdSharp
does with a PDF.

A PDF was offered only flat text and a web page. Now that the reader produces
Markdown with headings, lists and tables, it is offered Markdown, text, a web
page, Word, OpenDocument and rich text.

**The trace now runs on every build.** The audit walks the extension tables and
refuses a format routed to an engine that cannot read it, a document source
nothing can read, a category returned with no branch to handle it, and any list
claiming Pandoc reads PDF or the Office formats. None of that would show up in a
compiler, and each would have reached a tester as "the command did nothing". It
was tested by reintroducing one of the faults, which it caught.

**And it says why when it fails.** The silence was the real fault. Every failure
names the tool tried and the reason, spoken and written to the session log. Say
Contents, Append to Clipboard, Translate File and Chat about File share the one
chain, so a fix in it reaches all four.

## Version 5.0.28

*August 2026*

The audit warned eight times that the documents did not name the current
version, on a build that stamped all nine of them nine lines later. The audit
runs before that step, so what it sees is whatever the last build left. It is
the state of the tree, not a fault, and it is now a note with a count.

That was the third time this pattern appeared, so it is written down as a rule:
**anything the build regenerates is a note before the build and a failure only
after it.** A check that fires before the step that fixes it teaches the reader
to skim, and a reader who skims misses the one warning that mattered.

## Version 5.0.25

*August 2026*

**Four commands advertised keys they did not have.** F12 went on starting the
timer while the menu, the hotkey document and Key Describer all said Chat with
AI. Chat about File, Copy Log and Translate File were not reachable from the
keyboard at all.

menu_Helper's second argument is only the key DISPLAYED beside a command. The
keystroke is dispatched by a separate switch in ProcessCmdKey, and nothing
connects the two. Changing the first without the second produces a program that
is confidently wrong: the documentation, the description table and the compiled
key map all told the same untrue story, because they all read the same argument.

The dispatcher now matches. The audit checks that every command advertising a
key has an entry in ProcessCmdKey, with Enter and Shift+Enter named as
exceptions since they branch on what the item is. This is the check that would
have caught the fault in the release that introduced it, and it was missing
because every earlier check read the same argument the fault hid behind.

## Version 5.0.24

*August 2026*

The first build in which everything worked: nine documents converted, the
installer compiled, and every optional component found or installed.

Two cosmetic corrections to the Results box. Three blank lines had collected
before the component list; trailing blanks are now dropped, leaving the single
line that separates two sections. And the audit no longer names nine files in a
warning whose point is that the state is normal.

## Version 5.0.23

*August 2026*

**The installer no longer interrupts itself to report the JAWS scripts.** It
showed a box listing every folder in every installed JAWS version -- nine lines
of "JAWS 2024 / enu: jkm jss jsb" -- in the middle of an installation. That is a
report to nobody: it says the thing the person ticked has happened, which the
Results box says at the end anyway. The detail goes to the session log now.
FileDir.exe takes a --quiet switch for this and the installer passes it; running
the same command from the Help menu still shows the box, because there a person
asked.

**Launching FileDir and opening the guide moved to the end** of the finish page,
after every component, because they are not installations. Both unticked, both
worded as EdSharp words them, and both running as the original user.

**Corrected two version reports in the Results box.** ExifTool appeared as
"installed, NAME", the first line of its own manual page: it answers -ver, not
--version. And ffmpeg reported its version, build host and copyright in one
breath; only the version is shown now.

## Version 5.0.20

*August 2026*

**The build no longer depends on one converter being in working order.** A
build produced no HTML for any of the nine documents, and only a warning in the
log said so: 2htm could not load System.Memory, which is the Span trap the
EdSharp handover names -- a modern package on .NET Framework 4.8 needing
System.Memory.dll beside the executable. Every page silently kept whatever HTML
was there before, and the installer, which ships each .htm only if it exists,
would have carried stale documents into a release without a word.

2htm is still tried first, because it is the house tool and produces the house
style. Pandoc is now the fallback, and it is already installed machine wide for
the conversion commands, so nothing new has to be fetched. A page that comes out
zero bytes is deleted rather than kept, since an empty page looks like a
document on the Start menu and reads as nothing.

The check for this went in the wrong place first, and the next build showed it:
the audit runs BEFORE the documents are converted, so a missing ReadMe.htm
stopped the build that would have written ReadMe.htm. In the audit it is now
advice about the state of the tree, phrased as such, since a document with no
HTML is the ordinary condition of a folder just unarchived. The check that
stops a release runs immediately AFTER the conversion, inside the build, which
is the only place the question can be answered: there, no HTML means both
converters failed, and the message says which two things to check.

The direct fix for 2htm itself is to put System.Memory.dll beside 2htm.exe in
the FileDir folder.

**The build hung with nothing on the console, and the log said why.** It stopped
at the first Pandoc call. PowerShell joins an argument list with spaces and
quotes nothing, so

    --metadata title=FileDir - ReadMe

arrived at Pandoc as four separate arguments, and the bare hyphen among them is
what tells Pandoc to read from standard input. It waited for input that was
never coming. That is precisely the trap named in the EdSharp handover, met here
for real.

Two fixes, because one is not enough. Every argument holding a space is now
quoted before the list is handed over. And every command is given an empty
standard input, so a tool that decides to read it gets end-of-file at once
rather than waiting: quoting fixes the case that happened, and this fixes the
class. A build must never wait for a person who is not there.

The log is what made this findable at all. It recorded the exact argument list,
and the fault was visible in that one line.

**A log now appears whatever happens.** Three builds failed on a PowerShell
parse error and each left no log at all, because a script that will not parse
never runs a line of itself, including the line that opens its own log. Both
wrappers, BuildFileDir.cmd and cleanFileDir.cmd, now create the log and write
the first lines BEFORE starting PowerShell or Python, capture everything the
script prints, and append that at the end. Parser errors land in the log with
everything else, and the scripts append to it rather than truncating what the
wrapper wrote. BuildFileDir.log is the file to send, whatever went wrong.

The parse error itself was a multi-line expression whose continuation lines
began with a plus sign. PowerShell wants the operator at the END of the line, or
a backtick; written the other way round the statement ends early and the parser
blames a bracket several lines away. Long messages are built a line at a time
into a variable now, and the audit refuses any PowerShell line that starts with
a continuation operator.

Rewrote the announcement by the kind of work a person does, without naming
individual keys or comparing against earlier versions.

## Version 5.0.19

*August 2026*

**Output As is now Output Type, Shift+O.** The name says what the command asks:
what type should this file be? The behaviour is unchanged.

**Append to Clipboard, Shift+A, now converts every file it appends.** It used to
run each file through the text converter and, for a format that converter did
not know, fall back to reading the raw bytes -- so a tagged .zip put a screenful
of rubbish on the clipboard and nothing said why. Every file now goes through
one extractor that knows which engine reads it: Pandoc for documents, 2htm for
legacy Office and PDF, a plain read for anything already text. A format none of
them can read is skipped by name with the reason. Each file's text is headed by
its own name, because three sources run together with no seam is one document
nobody can take apart again, and the closing count says how many were appended
and how many skipped.

**FileDir keeps a session log.** One file per run at
%LOCALAPPDATA%\FileDir\logs\FileDir_<timestamp>.log, beside the setup log the
installer writes: the same folder, the same naming and the same Control+F12 as
EdSharp. It opens with the version, the program path, the command line and the
machine, and every outside program FileDir runs adds a line with its exit code
and, on failure, the first line of what it said. Pandoc, ffmpeg, ExifTool,
yt-dlp, 2htm and Ollama all report through it, so a conversion that did not work
can be explained instead of guessed at. The newest thirty logs are kept.

Copy Log, Control+F12, puts this session's log path on the clipboard in two
formats at once, as EdSharp's does: a file drop list, so pasting into a new mail
message attaches the log itself, and plain text for anything that only reads
clipboard text. "Send me the log" is now one keystroke rather than a hunt
through a profile folder nobody should have to know the shape of.

Added Log.cs, which holds all of that. It lives in the Homer namespace because
the shared classes are the ones running outside programs, and what those
programs said when they failed is exactly what a log is for; they cannot reach
the application's own class. Nothing in it ever throws: a read-only profile
means no log, not a program that will not start.

The installer's Results box now names the logs folder and reports the JAWS
scripts, saying "not offered" rather than "not installed" when JAWS is not on
the computer, since the latter reads as a failure to somebody who does not use
it.

**The F12 column now matches EdSharp.** F12 is Chat with AI, a plain question
with nothing attached; Shift+F12 is Chat about File, which sends the text of the
file you are on. EdSharp uses those two keys for the same two things, so one
habit serves both programs.

The Timer commands held that column here for twenty years and have moved to
Alt+Control+T, Alt+Control+S and Alt+Control+Y, which nothing used. That is a
deliberate trade: FileDir has few users and fewer who time anything with it, now
that a phone or a smart speaker does it better, and agreement between the
sibling programs is worth more than a habit almost nobody had.

**An answer dialog built for reading.** Lbc.AnswerDialog shows a model's reply
in a labelled multiline box that takes focus, so it can be arrowed through line
by line, selected from, and copied with Control+C. It is read only rather than
disabled, because a disabled box takes no focus and a screen reader skips it. It
closes on the Spacebar, Enter, or Escape: the first because in a read-only box
it does nothing else and a reader whose hand is on the text should not have to
find another key, and Enter is handled on the box itself since a multiline box
consumes it before the form ever sees it. One OK button, no ampersand on it, per
the Homer form guidelines.

**Chat about File.** Ask a question about the current file and a
model running on this computer answers it, with the file's text travelling
alongside -- converted from whatever format it is in by the same extractor.
EdSharp puts Chat with AI on F12 and Chat about Document on Shift+F12; in
FileDir F12, Shift+F12 and Alt+F12 have been the Timer commands for twenty
years, so this takes Control+F12, the nearest free key of that group. A file too
long to send whole is trimmed and the answer says so, because a partial answer
presented as a whole one is wrong in a way nobody can see.

Added toPlainText to Convert.cs, which is the one extractor all of this uses.
Neither Append to Clipboard nor Chat about File should have to know that a .docx
goes through Pandoc, a .pdf through 2htm, and a .cs is simply read.

Rewrote Announce.md as a release announcement in the shape of EdSharp's,
organized by the kind of work a person does rather than by a tour of the
program.

Corrected the last place FileDir still claimed the GNU licence: the first four
lines of FileDir.cs, which read "FileDir 5.0 beta", "June 17, 2026" and
"Modified GPL License". All three had been typed there and all three went stale
-- the same fault the About box had, in the one file every developer opens
first. The header now names the licence only, and says why no version or date is
written in it.

The audit walked past that line for months because it was looking for the words
"GNU General Public" and the header said "GPL". It now flags any mention of GPL
in the source that does not also say MIT, so a record of the change is allowed
and a claim is not.

License.md gained the same header as the rest of the documentation set, a
sentence saying plainly that FileDir was under a modified GNU licence until 2026
and is MIT from version 5.0 onward, and a list of the other programs FileDir
ships or calls with the licence each keeps: 2htm, 7-Zip, SharpZipLib, Tektosyne,
Ude, Pandoc, ExifTool, ffmpeg, yt-dlp and Ollama. Calling a program is not
linking to it, so none of those terms reach FileDir's own source, and the four
installed separately are not redistributed by FileDir at all.

Added a check for the licence document itself: it must say MIT License, name
FileDir and the author, carry the three sentences that make it the MIT licence
rather than something that merely says MIT at the top, and agree with every
other document that states a licence in its header.

The three source files added in this release -- Ollama.cs, Convert.cs and
Media.cs -- now carry a copyright and licence line, which they had lacked.

## Version 5.0.18

*August 2026*

**Output to Text became Output Type, and Shift+O now converts anything to
anything.** It looks at what the file is, offers a short list of what that kind
of file can become, and converts the tagged files keeping each root name.
Documents to documents through Pandoc; legacy Office and PDF to text or HTML
through 2htm; audio, video and pictures through ffmpeg. So a folder of MP4 files
becomes MP3, MKV becomes MP4 and PNG becomes JPEG in the same three keystrokes
that turn Word into Markdown. The chosen format is remembered per kind of file,
so a choice made for audio does not become the default for documents.

The Convert Format command added earlier in this release is gone, folded into
Output Type, and Alt+Shift+K is free again. Two commands that overlap is one too
many when a program has few keys left to spend, and the question "what should
this file become" is the same question either way.

**Web Download now fetches media.** When yt-dlp is installed, Alt+Shift+W asks
whether to download the media on a page or list the files linked from it, and
remembers the answer. Media can be fetched as video or as sound alone in an MP3.
The two are offered rather than guessed at: a page holding a video has no links
to list and a page of documents has no media to fetch, so a wrong guess costs
either a large download or an empty list. yt-dlp is told where ffmpeg is, so a
copy sitting in the FileDir folder is used without anything being installed.

**The media tools moved to a machine-wide install**, consistent with Pandoc.
ExifTool, ffmpeg with ffprobe, and yt-dlp are no longer carried inside the
installer: together they are well over 100 MB and EdSharp, HomerScribe and
FileDir all want them, which is exactly the argument that moved Pandoc to
Program Files. They are one ticked finish-page checkbox now, installed by
winget. Media.cs still prefers a copy in the program folder, so a developer copy
in C:\FileDir is used ahead of anything installed and nothing is disturbed.

**Type Extended, Control+Shift+T, now shows what is inside the file.** It merges
three sources into one plain list sorted by field name without regard to
capitalization: the Windows properties it already showed, the file association
details, and the metadata ExifTool reads from the file itself -- the camera and
exposure of a photograph, the artist and album of a song, the duration and
codecs of a video, the author and page count of a PDF. One sorted list rather
than three sections, because somebody looking for a field should not have to
know which source knows it, and first-letter navigation through one alphabetical
list beats arrowing through three groupings. The count is spoken before the list
opens.

Added Media.cs, which finds and runs ExifTool, ffmpeg and ffprobe. The finding
is adapted from HomerScribe rather than written again: every likely place is
tried, each candidate is RUN to learn its version, and the newest wins, with the
whole search available to show when nothing is found. HomerScribe learned that a
copy installed by winget can sit alongside an older one and no amount of looking
answers which will be used. Version numbers are compared part by part, because
ExifTool released 13.11 after 13.8 and as decimals the older one looks newer.
FileDir differs from HomerScribe in one way: it only reads, so a packaged
ExifTool with its exiftool_files folder is accepted rather than passed over.

exiftool.exe, ffmpeg.exe, ffprobe.exe and yt-dlp.exe now ship in the program
folder, as they do in HomerScribe, and all four are optional: FileDir works
without them and the installer skips any that are absent at build time. They are
kept out of the repository, where over 100 MB of third-party binaries does not
belong.

**Convert Format, Alt+Shift+K.** Pick a format and FileDir converts the tagged
files, or the current one, writing each result beside the original. Ten targets
are offered -- Word, web page, Markdown, plain text, OpenDocument, rich text,
EPUB, LaTeX, reStructuredText and MediaWiki -- with the extension named next to
each so nobody has to guess what lands on disk. A file in a format Pandoc cannot
read is skipped with a word saying so, and the closing count says how many were
converted, skipped and failed.

**Pandoc is now installed machine wide**, in C:\Program Files\Pandoc, rather
than copied into the program folder. It is about 100 MB, and EdSharp and
HomerScribe ship it too; three copies of the same executable under Program Files
is not something to ask anyone to download. It is a finish-page checkbox like
the others, probed first so an existing copy is updated rather than duplicated,
with the label saying whether the box will install, update or reinstall and at
what version. It is the one optional component that IS ticked, because without
it a third of what the Transfer and Query commands can do quietly disappears.

Added Convert.cs, which finds Pandoc and runs it. Shared in shape with the other
Homer Tools, which drive the same machine-wide copy. It knows which extensions
Pandoc can read, so a legacy .doc or a PDF is refused with a sentence naming
Output to Text as the way to handle it, rather than passing the file to Pandoc
and relaying a complaint about a format it never claimed to read.

**Fixed the installer, which would not compile.** The Parameters lines escaped
their quotes with a backslash, which is the C rule; Inno escapes a quote by
doubling it, and reported "Mismatched or misplaced quotes on parameter" without
saying why. The audit now refuses any installer line containing a
backslash-escaped quote, which is the counterpart of the check that already
guards the PowerShell scripts.

## Version 5.0.17

*August 2026*

Beta. FileDir gains its first new feature in years, and the rebuilding work of
the releases before it is complete.

**Translate File, Alt+Shift+F7.** Tag any number of documents, name a language,
and FileDir writes a translation beside each one as <name>.<language>.txt. It
reads the same formats Say Contents reads -- Word, PDF, PowerPoint, Excel,
Markdown and plain text -- so a folder of Word documents can be translated
without opening any of them. Nothing is overwritten; a name already taken gets
another. The folder refreshes at the end so the new files are simply there.

The translation is done by a model running on this computer, through Ollama.
Nothing is uploaded and no part of any file is sent anywhere, which is the point
of doing it this way rather than through a web service: a private document can
be translated privately. FileDir picks qwen2.5:7b if it is installed and
llama3.2 otherwise, by asking Ollama what it has. There is nothing to configure.

The installer offers Ollama and the larger model as finish-page checkboxes, in
the pattern EdSharp arrived at over many iterations and which is not reinvented
here. Each component is probed before it is offered, so an existing installation
is reused rather than duplicated, and each label says whether the box will
install, update or reinstall, with the version and the size. The boxes are
grouped so the ones that do something come first: install, then update, then
reinstall, which is offered last and never ticked. Neither AI box is ticked:
together they are several gigabytes, and nobody should download that by not
noticing a checkbox. One Ollama installation and one set of models serve EdSharp,
DbDo and FileDir alike, so a person who has one of the others downloads nothing.

The probes run while the progress bar is still on screen and can say what is
being checked, because each winget or Ollama query takes a second or two and the
finish page would otherwise take a silent minute to appear. Ollama is asked over
its local web interface rather than by running its command, which starts a
server in a console of its own that looks like a fault. Nothing pauses anywhere,
and one Results box at the very end reports every checkbox by name, with the
version or the exact command to add it later.

Added Ollama.cs, the client for all of that, written against the base class
library alone so no assembly reference is added to a build that has to stay on
.NET Framework 4.8.

Added two documents to the standard set: Tutorials, which walks through nine
real jobs from start to finish, and Questions and Answers. Both are on the Start
menu, and both ship as Markdown and as a web page like the rest.

Two faults were found while writing the installer, both worth recording because
they are easy to repeat. A Pascal brace comment ends at the FIRST closing brace,
so a comment mentioning an Inno constant ends in the middle of its own sentence
and hands the rest of the prose to the compiler as code. And four levels of
quoting meet on the line that asks Ollama for its model list -- Pascal, the
command interpreter, and two kinds of PowerShell quote -- which corrupted that
line once; it is now assembled with Chr(39) so each apostrophe is visibly one
apostrophe. The audit now checks both, along with the begin and end balance of
the installer code and that every routine named by a Check or code reference
actually exists.

## Version 5.0.15

*August 2026*

Housekeeping release: no change to how FileDir behaves for the user, and several
changes to how it is built, documented, and kept honest.

Key names and descriptions are now compiled into the program. They are generated
from Hotkeys.ini into KeyMap.cs at build time, and Hotkeys.ini in the program
folder is still read first as a user override. This fixes a long-standing fault:
the installer shipped Hotkeys.ini with the onlyifdoesntexist flag, so a machine
that already had FileDir never received an updated copy, and any description
added in a new version was never heard. The installer now removes the stale
copy on upgrade. Hotkeys.md, the hotkey reference, is generated from the same
table, so the program and the document cannot disagree.

Added a source audit, auditFileDir.ps1, which the build runs before compiling
and which stops the build on failure. It checks the things a compiler cannot:
the brace balance of FileDir.cs against a known baseline, that every menu
command has a description, that no key is bound twice, that Hotkeys.ini
describes nothing that has been removed, that every file the installer names
exists, that the installer holds no version literal, that the documentation set
is complete and names the current version, and that no document still refers to
the GNU licence, a retired installer name, a retired download address,
Internet Explorer, GetText, or the removed Web Client Utilities. It caught the missing
description for the Key Describer command and a description of the removed Web
Client Utilities, both of which are fixed here.

The build script now compiles the installer as well, so BuildFileDir.cmd
produces both FileDir.exe and FileDir_setup.exe. It skips that step with a note,
rather than failing, when Inno Setup is not installed.

Completed the documentation set: ReadMe, FileDir, Developer, License, History,
and Hotkeys, each with the matching HTML the build generates. The ReadMe and
Announce files in the project folder had belonged to a different program and
have been replaced. The guide's installation and development sections were
rewritten around FileDir_setup.exe and GitHub, replacing text that still
described dirsetup.exe and a download page that no longer exists, and several
paragraphs that named EdSharp by mistake now name FileDir.

Changed the licence from a modified GNU General Public License to the MIT
licence, matching the other Homer Tools. gpl.txt is no longer shipped and is
removed on upgrade.

Corrected the About box, Alt+F1. It had the version number, the release date,
and the licence typed into the source, so it announced "FileDir 5.0 beta", "June
17, 2026", and the GNU Lesser General Public License no matter which of the
fourteen later releases was running. It now takes the version from the same
version.txt the installer and the release tag use, shows the build date of the
program itself, and names the MIT licence.

Fixed two commands that opened files no longer shipped. History of Changes,
Shift+F1, opened History.txt and Hotkey Summary, Alt+Shift+H, opened
HotKeys.txt. Both were hand-kept files that the Markdown documentation set
replaced, so on an upgraded installation both commands would have failed with
nothing but a Windows error. They now open History.htm and Hotkeys.htm, and the
audit checks that every document the program opens is one the installer ships.

Removed two variables left behind by the retired WebGet download path, which the
compiler had been warning about on every build.

Fixed the Elevate Version command, F11, which could find a new release but never
install it. It asked GitHub for FileDir_Setup.exe while the installer produced
FileDir_setup.exe, and GitHub download addresses are case sensitive, so every
download failed. A comment in the source said the two names had to match exactly,
and they did not; the audit now compares them at every build.

The build now stamps the version into every document, from version.txt. Typed by
hand, the version line in the ReadMe and the guide went stale within three
builds, which is the same fault the About box had for fourteen releases. The
documents are now one more thing version.txt is the single source for, and the
audit checks that each one carries a line the build can stamp.

Corrected the licence named at the top of this file, which still said the
modified GPL three releases after the change to MIT. The audit had been told to
ignore GNU licence text in the change history, because recording the change
means naming what it changed from, and that whole-file exemption hid a live
claim in the header. The exemption now covers the body only: the opening lines
of every document state what FileDir is licensed under now.

Every log now records the date and size of each script in the build. A fault
that has already been fixed is usually a stale copy of a file, and without this
there is no way to tell that from a fix that did not work. The build also proves
version.txt has no byte order mark after writing it, rather than assuming so.

Fixed two places where the installer worked against itself. It shipped the whole
Scripts folder, including the retired FileDir_Scripts_setup.exe that the
[InstallDelete] section then named -- and since [InstallDelete] runs before the
files are copied, the installer removed that file and put it straight back. It
now ships only the compiled .jsb scripts. The same fault had just been
introduced for Lbc.cs, newly shipped while a leftover line still deleted
lbc.cs, which on Windows is the same file. A new check compares the two
sections and refuses any file named in both.

Stopped sweeping __pycache__ into notes. Python recreates it the moment a script
runs, so every build moved a folder that came straight back and left another
dated copy behind.

Fixed the installer refusing to compile. BuildFileDir wrote version.txt with
Set-Content, which in Windows PowerShell adds a byte order mark. PowerShell
strips that mark again when it reads the file, so nothing looked wrong from
that side, but Inno Setup read it as part of the number and stopped with
"Value of [Setup] section directive VersionInfoVersion is invalid" against a
line that was perfectly correct. The build now reads version.txt tolerantly and
always writes it without a mark, so a file that already has one is repaired by
the next build, and the audit warns when it sees one.

cleanFileDir now untracks what the repository should not carry. Moving a file
into notes stages its own removal, but a file that stays at the root and should
not be tracked was untouched: build output, a generated source, a log, a working
document. .gitignore does nothing for those, since it has no effect on a file
already tracked. On the working folder that was 10 files, and the repository
went from 302 tracked files at the root to 76, every one of them claimed.

Fixed two faults in the audit itself. It failed the build because the installer
names FileDir.exe, which does not exist when the audit runs — the audit runs
before the compile on purpose, so that could never have passed on a clean tree.
And it listed the documents kept at the root in its own code as well as in
cleanFileDir, in neither RepoFiles.txt nor .gitignore, which is the same
two-lists fault the repository rule exists to prevent. There is one list now.

Fixed a build that would not start. The key map generator was a function inside
BuildFileDir.ps1 that emitted C# source, and it wrote the C# quotes as \" --
which is a C escape, not a PowerShell one, since PowerShell escapes a quote with
a backtick. The script therefore would not parse, and PowerShell parses a whole
script before running any of it, so the build never reached its own logging: it
produced a page of parser errors and an empty log. The generator moved to
makeKeyMap.py, where generating another language's source does not fight the
quoting, and the audit now refuses any PowerShell script containing a
backslash-escaped quote so the fault cannot return unnoticed.

Adopted the repository rule worked out in EdSharp, and made the two projects
share the code rather than only the idea. A file belongs only if it is named,
and there are two places to name one: FileDir_setup.iss, which lists everything
FileDir installs, and the new RepoFiles.txt, which lists what the build needs
and what lives here without being tracked. No pattern admits a file by the look
of its name, which is the fault that let saved web pages sit in the EdSharp
repository for weeks while its tidy reported everything clean.

homerPolicy.py holds that rule and is the same file in every Homer Tools
project: nothing in it names FileDir, and it finds the program's name from the
single setup script in the folder. auditFileDir.py and cleanFileDir.py both read
it, so the check and the sweep cannot disagree, and auditFileDir.py follows the
shape of EdSharp's audit so a check written for one project can be moved to the
other.

cleanFileDir now moves everything the project does not claim into a single
notes folder, whatever kind of file it is. The folder is inside the project and
ignored by git, so nothing leaves the machine and nothing is tracked that should
not be. On the working folder that is 222 items moved, leaving 85 at the root,
every one of them claimed. One folder rather than two because nothing reads the
distinction: none of it goes into the repository, and going through it is a job
for a person rather than a script. The audit also reports anything git is tracking
that nothing claims, which is the case .gitignore cannot see, because .gitignore
has no effect on a file that is already tracked.

Fixed one omission the new rule exposed at once: Lbc.cs was compiled into
FileDir.exe but was the single source the installer never shipped, so the source
that came with the program could not be rebuilt from what was there.

Reduced the project to two scripts, which are the only two commands to run:
BuildFileDir and cleanFileDir. The audit and the key map generator had been
separate scripts; both are now inside BuildFileDir, which is a PowerShell script
with a command wrapper of the same name. The build gained the word audit, which
runs the checks and compiles nothing.

Dropped the last references to the legacy download address. The program's
company name and the error dialog both pointed at the original FileDir's home. The reborn FileDir lives
on GitHub, so the unexpected-event dialog now offers Report a Problem, which puts
the message and the version on the clipboard and opens the issues page ready to
paste into. Dead download links in the older history entries are now plain text,
since the addresses no longer answer.

Tightened two rules across every script delivered with FileDir, and made the
audit enforce them. Each PowerShell script now opens its log before doing
anything that could fail, and installs a handler that records the message, the
exception type, the failing line, and the stack trace, so a failure can never
produce a console traceback and an unfinished log. The build script now records
the exit code of every external command it runs, along with the machine, the
user, and the processor architecture. And a delivered script does its job when
run with no parameters: requiring a confirmation word is a manual step in
disguise, and safety belongs in the design instead.

Added cleanFileDir, which moves the twenty years of working material that had
collected in the project folder — saved reference pages, downloaded sample
libraries, retired binaries, test data — into notes. It runs with no parameters
and does the work; nothing is deleted, so a file moved by mistake is one move
back. Add --survey to list what would move without moving it.

## Version 5.0 beta

*June 2026*

Rebuilt FileDir as a 64-bit application on the .NET Framework 4.8, replacing the original 32-bit, .NET 2.0 build.

Began replacing the Layout by Code libraries with the portable Homer helper modules. Screen-reader speech now goes through a UIA notification that JAWS, NVDA, and Narrator announce (Say.cs); configuration gains an optional FileDir.inix overlay over the classic FileDir.ini (Inix.cs); and the network access used by the Elevate Version command moved to Homer.Web (Web.cs).

Replaced the GetText text-extraction utility with 2htm, which converts Word, Excel, PowerPoint, PDF, and Markdown files to accessible HTML.

Added an application manifest (per-monitor DPI awareness and long-path support), an application icon, and a modernized installer with a single Alt+Control+F desktop shortcut.

Refactored the source to a consistent "Camel Type" style and upgraded the documentation from plain text to Markdown (FileDir.md and History.md).

End of Document
