# FileDir — Tutorials

**Version 5.0.60**  
August 2026  
Copyright 2006-2026 by Jamal Mazrui  
MIT License

Nine short walkthroughs, each a real job done from start to finish. Work
through the first one and the rest will make sense; after that, take whichever
matches what you need today.

Every key is named in full the first time it appears in a tutorial. If you
forget one, press Control+F1 for Key Describer and press the key: it says the
command's name and what it does instead of running it.

## Contents

- [0 - Overview](#0-overview)
- [1 - User Interface](#1-user-interface)
- [2 - Install and Launch](#2-install-and-launch)
- [3 - Open a Folder and Find a File](#3-open-a-folder-and-find-a-file)
- [4 - Mark Files and Copy Them](#4-mark-files-and-copy-them)
- [5 - Play a Page's Media in the Homer Player](#5-play-a-pages-media-in-the-homer-player)
- [6 - Clean Up a Downloads Folder](#6-clean-up-a-downloads-folder)
- [7 - Convert and Combine Documents](#7-convert-and-combine-documents)
- [8 - Ask About Files and Pictures](#8-ask-about-files-and-pictures)
- [9 - Conclusion](#9-conclusion)
- [1. Your First Five Minutes](#1-your-first-five-minutes)
- [2. Finding Something in a Crowded Folder](#2-finding-something-in-a-crowded-folder)
- [3. Tagging, and Why It Changes Everything](#3-tagging-and-why-it-changes-everything)
- [4. Copying and Moving Between Two Folders](#4-copying-and-moving-between-two-folders)
- [5. Reading a Document Without Opening It](#5-reading-a-document-without-opening-it)
- [6. Zipping and Unzipping](#6-zipping-and-unzipping)
- [6a. Converting a Folder to Another Format](#6a-converting-a-folder-to-another-format)
- [7. Translating a Folder of Files](#7-translating-a-folder-of-files)
- [8. Renaming a Batch of Files](#8-renaming-a-batch-of-files)
- [8a. Playing a Page of Podcasts](#8a-playing-a-page-of-podcasts)
- [9. Making FileDir Yours](#9-making-filedir-yours)

<!-- walkthrough: written by makeTutorials.py, do not edit between the markers -->

## 0 - Overview

What FileDir is, in a paragraph; the three reader keys every walk assumes; then the table of contents, one line per walk.

**Before you start:** Nothing is needed; this walk is listened to.

### Step 1

Navigate files and directories with FileDir, a file manager for working by ear. A folder is a list you arrow through, and a file is a line you hear.

### Step 2

Marking chooses files for the next command; two searches find a file by its name or by what it holds; FileDir tidies a folder, converts and joins documents, and describes pictures; and the Homer Player plays what a page holds. Every key is named for a word of its command, and every dialog works one way.

### Step 3

Two voices take these walks. I am the host; the other voice plays the screen reader. It is a simulation, so your own reader's words may differ a little.

### Step 4: Insert+Up Arrow

You know your screen reader's own keys already, and three of them are worth remembering whenever you feel lost or unsure. Insert plus Up Arrow says the line you are on again.

Screen reader:

- report dot d o c x

### Step 5: Insert+Tab

Insert plus Tab says what has the focus: its name, its role, and its value or state.

Screen reader:

- c colon backslash temp list box, report dot d o c x, 3 of 12

### Step 6: Insert+T

Insert plus T says the title of the window.

Screen reader:

- FileDir

### Step 7

On a laptop keyboard, Caps Lock usually stands in for Insert, though in some laptop layouts the line command moves to a letter, such as Caps Lock plus L. And if speech goes by before you catch it, your reader can replay it: Insert plus X in some readers, a speech history in others.

### Step 8

Now the table of contents. I say the number and the title; the reader says what the walk covers.

### Step 9

One, User Interface.

Screen reader:

- FileDir's window, the list you hear, the dialogs that all work one way, and where help is, each named and then shown by the reader; then the rules every key follows, so a key can be guessed before it is learned.

### Step 10

Two, Install and Launch.

Screen reader:

- The download, the installer's pages, a box for each tool, and FileDir opening by itself.

### Step 11

Three, Open a Folder and Find a File.

Screen reader:

- Arrowing a folder, jumping to a file by name, and opening it.

### Step 12

Four, Mark Files and Copy Them.

Screen reader:

- The semicolon marks; a command then acts on every marked file at once.

### Step 13

Five, Play a Page's Media in the Homer Player.

Screen reader:

- A podcast page's episodes found, queued and played; the two searches; extra info.

### Step 14

Six, Clean Up a Downloads Folder.

Screen reader:

- Copies, versions and nameless leftovers marked and deleted, and files renamed after what is inside them.

### Step 15

Seven, Convert and Combine Documents.

Screen reader:

- A document made into another kind, chapters joined into one, and a saved article cleared of clutter.

### Step 16

Eight, Ask About Files and Pictures.

Screen reader:

- A file read at once, a question asked about it, and a picture described in its own words.

### Step 17

Nine, Conclusion.

Screen reader:

- What to carry away, the words FileDir uses, the help built in, and where to learn more.

### Step 18

Ten walks, each under five minutes, under an hour together: the overview, the user interface, seven tasks, and the conclusion. They are a course, not a reference: each one assumes those before it.

**Something to try:** Listen to the walks in order; each one assumes the ones before it.

## 1 - User Interface

FileDir's window, the list you hear, the dialogs that all work one way, and where help is, each named and then shown by the reader; then the rules every key follows, so a key can be guessed before it is learned.

**Before you start:** FileDir is open on a folder of your own, such as Documents.

### Step 1

One want: to move around FileDir without hunting. Everything in it follows a few rules, and this walk shows each one as the screen reader hears it.

### Step 2: Insert+Tab

FileDir is one window, and its main view is a list box: one line for each file or folder in the folder you are in.

Screen reader:

- Documents, list box, Budget dot xlsx, 1 of 42

Confirm the wording with a live run: buildTutorials -live.

### Step 3: Down Arrow

Marks on a line say its kind. A backslash after a name means a folder.

Screen reader:

- Letters backslash, 2 of 42

Confirm the wording with a live run: buildTutorials -live.

### Step 4: Comma

Enter on a folder goes into it. Comma, or Shift plus Backspace, comes back up a level.

Screen reader:

- Documents, list box

Confirm the wording with a live run: buildTutorials -live.

### Step 5: Apostrophe

The Apostrophe says the current item's name. Shift plus Apostrophe says the name of the folder it is in.

Screen reader:

- Budget dot xlsx

Confirm the wording with a live run: buildTutorials -live.

### Step 6: Shift+O

Shift plus O, Say Order, says the sort order: first its word, then the answer.

Screen reader:

- Order, name

Confirm the wording with a live run: buildTutorials -live.

### Step 7: Semicolon

Marking marks the files a command will act on. The Semicolon marks the current item, and a greater-than sign before a name means it is marked.

Screen reader:

- Marked

Confirm the wording with a live run: buildTutorials -live.

### Step 8: Slash

The Slash untags it again. Control plus A marks everything, and Control plus Shift plus A untags everything.

Screen reader:

- Unmarked

Confirm the wording with a live run: buildTutorials -live.

### Step 9: Control+O

Several folders can be open at once, each in its own window. Control plus O opens a folder in a new window.

Screen reader:

- Open Folder dialog, Folder: edit combo

Confirm the wording with a live run: buildTutorials -live.

### Step 10: Up Arrow

Text boxes that ask for a folder complete the path as you type, and remember your recent answers: Up Arrow brings back the last one.

Screen reader:

- C colon backslash Users backslash Downloads

Confirm the wording with a live run: buildTutorials -live.

### Step 11: Escape

Every dialog works the same way: a label and its control, Tab between them, Alt with the underlined letter to jump to one, Control plus Enter for OK, and Escape to cancel.

Screen reader:

- Documents, list box

Confirm the wording with a live run: buildTutorials -live.

### Step 12: Shift+F4

Shift plus F4 says the titles of all the open windows, and Control plus Tab moves between them.

Screen reader:

- 2 windows: Documents, Downloads

Confirm the wording with a live run: buildTutorials -live.

### Step 13

A zip archive opens like a folder: Enter goes in, and its files are listed like any others.

### Step 14: F1

Help is in four places, the same in every Homer program. F1 opens the guide, the whole program in one document.

Screen reader:

- FileDir Guide

Confirm the wording with a live run: buildTutorials -live.

### Step 15: Alt+F1

Shift plus F1 says what the control with focus does. Control plus Shift plus F1 opens the history of changes, and Alt plus F1 says the version and offers a newer one if there is one.

Screen reader:

- About FileDir dialog

Confirm the wording with a live run: buildTutorials -live.

### Step 16: Escape

Escape closes it. The Help menu, F10 then H, holds all of these, and Play Tutorials, which plays these walks.

Screen reader:

- Documents, list box

Confirm the wording with a live run: buildTutorials -live.

### Step 17: Control+Slash

Control plus slash, Where Am I, says the folder and where you are in it; pressed twice, it shows that with every key and command, in a window you can search.

Screen reader:

- Where Am I

Confirm the wording with a live run: buildTutorials -live.

### Step 18: Escape

Every key is named for a word in its command: Control plus J for Jump, Control plus O for Open, Control plus Shift plus C for Copy to Folder. A key never comes from the middle of a word, and a Shift letter alone never changes anything: it says something, or moves.

Screen reader:

- Documents, list box

Confirm the wording with a live run: buildTutorials -live.

### Step 19: Control+F1

Control plus F1 is the Key Describer. While it is on, every key says what it does instead of doing it: the safe way to explore.

Screen reader:

- Key Describer on

Confirm the wording with a live run: buildTutorials -live.

### Step 20: Control+Z

Now Control plus Z only says what it would do.

Screen reader:

- Control plus Z, Zip Files, add current or marked files to zip archive

Confirm the wording with a live run: buildTutorials -live.

### Step 21: Control+F1

Control plus F1 again turns the describer off.

Screen reader:

- Key Describer off

Confirm the wording with a live run: buildTutorials -live.

### Step 22: Alt+Shift+R

Two settings are worth knowing now. Edit Settings, Alt plus Shift plus E, names your word processor, editor and player. Alt plus Shift plus R decides whether deleting sends to the Recycle Bin.

Screen reader:

- Recycle on

Confirm the wording with a live run: buildTutorials -live.

### Step 23

Messages are spoken as they happen, and shown on the status line, so one that is missed can be read again with the reader's own key for that line.

### Step 24

A short review. I say a command; the reader says its key. Rename the current item.

Screen reader:

- F2

### Step 25

Copy the marked items to another folder.

Screen reader:

- Control plus Shift plus C

### Step 26

Move them.

Screen reader:

- Control plus Shift plus M

### Step 27

Zip them.

Screen reader:

- Control plus Z

### Step 28

Go to the parent folder.

Screen reader:

- Comma, or Shift plus Backspace

### Step 29

Jump to an item by part of its name.

Screen reader:

- Control plus J

### Step 30

Every one of these is in Hotkeys, in the Help menu, listed by key and by command.

**Something to try:** Open a folder and name each thing as you reach it: the list, the line, the status line.

## 2 - Install and Launch

The download, the installer's pages, the finish page and its boxes, and FileDir opening by itself.

**Before you start:** The installer is downloaded, and your reader is running.

### Step 1: Enter

The installer is downloaded; Enter opens it. Windows may first ask whether to run a file from the Internet; Alt plus R, Run, answers it.

Screen reader:

- FileDir Setup dialog

### Step 2: Enter

Each page of the installer is a dialog like any other: Tab through it, Enter for Next. The last page is the finish page, with a box for each tool FileDir can use, in alphabetical order.

Screen reader:

- Next button

### Step 3

A box that is marked will be done; Spacebar changes it. Install means it is not there yet; Update, that a newer one is available; Reinstall, that it is there and current.

### Step 4: DownArrow

Down Arrow moves through the boxes. Each says its action first, then what the tool is for.

Screen reader:

- Install ExifTool 13.30 (reads what a recording or photo knows about itself) check box, checked

The version number changes with each release of the tool. Confirm with a live run: buildTutorials -live.

### Step 5: DownArrow

The two models for FileDir's AI commands have boxes too, with their size, since each is a few gigabytes: one translates and answers questions, the other describes pictures. Walk eight uses both.

Screen reader:

- Install qwen2 point 5 v l colon 7 b (describes pictures, about 5 point 5 GB) check box, checked

Confirm the wording with a live run: buildTutorials -live.

### Step 6: Enter

Enter on Finish, and FileDir opens by itself on a folder. The desktop shortcut's key, Alt plus Control plus F, opens it from anywhere after that, and brings it forward if it is open already.

Screen reader:

- FileDir, List box

### Step 7

A few seconds later, FileDir checks the web for a newer version and says the answer: Latest version, or F11 to elevate when one is out.

Screen reader:

- Latest version

### Step 8

What the boxes mean. The screen reader scripts give FileDir's own speech its polish. mpv plays for the Homer Player; Pandoc and the PDF tools convert documents; ffmpeg and ImageMagick convert sound, video and pictures; Ollama runs the models; Whisper turns speech into text. For each, the first word is its state: Install, Update or Reinstall.

### Step 9

The results box after Finish reports each item by name, one line each, and the same summary is saved in the logs folder under your local application data.

### Step 10

Where things went. FileDir is in Program Files; its settings, its Quick folder and its logs are under your local application data, in a folder named FileDir. An update never touches them.

### Step 11: F11

F11 checks for a newer FileDir and offers to fetch and run it, so the installer is a one-time visit. Alt plus F1 says the version at any time.

Screen reader:

- Elevate Version dialog

### Step 12: Escape

Escape. To remove FileDir later, Windows Settings, Apps; your Quick folder and settings stay unless you delete them.

Screen reader:

- FileDir, List box

### Step 13

FileDir is one instance: Alt plus Control plus F never opens a second copy, it brings the one forward. The window it brings forward is the last folder you were in, with its marks as you left them.

### Step 14

Before the installer, the download. The ReadMe on the project page has one link, FileDir underscore setup dot exe, and F11 inside an installed FileDir fetches the same file; a browser's download is the only time you touch a web page for FileDir.

### Step 15

A planned misstep. Run the installer while FileDir is open, and it asks you to close it first, by name; close it, press Retry, and the installer carries on.

### Step 16

The first run asks nothing. FileDir opens on the folder you were last in -- or on your Documents folder the first time -- and the reader says the folder's name and its count, then the first line.

### Step 17

What the scripts give. With the screen reader scripts installed, the reader's own commands know FileDir's list: the line is read with its marks said as words, marked and folder, rather than as symbols.

### Step 18

What to try first. Arrow the list, press Enter on a folder, press Backspace to come up, press F1. Five minutes of that, and walk three's keys are half known already.

### Step 19: F11

Updating later is F11 inside FileDir: it compares the installed version with the newest on the project page, says both, and offers to fetch and run the installer; the installer's finish page then shows the same boxes, each saying its state.

Screen reader:

- FileDir 5.0 is the newest version. OK button

### Step 20: Escape

Escape. Settings and the Quick folder survive every update; the installer puts the program in Program Files and leaves your local application data alone.

Screen reader:

- FileDir, List box

### Step 21

What this walk taught. I say the key; the reader says what it does.

### Step 22

Alt plus Control plus F.

Screen reader:

- Open FileDir

**Something to try:** Install FileDir and open it from its desktop shortcut.

## 3 - Open a Folder and Find a File

A folder as a list: arrowing it, jumping to a file by name with Jump, and opening what you find. This walk assumes walks two to three.

**Before you start:** FileDir is open on a folder of saved web pages.

### Step 1

Every folder opens as a list you arrow through. the reader says the folder and how many items are in it.

Screen reader:

- FileDir
- List box C:\PodcastDirectories
- 119 items

The count comes once, when the folder opens.

### Step 2: DownArrow

Up and Down Arrows move through the list; a letter jumps to the first name starting with it. Enter on a folder goes in; Backspace comes back up.

Screen reader:

- Blind Movers dot h t m

### Step 3: Control+J

Control plus J jumps to a file by name. FileDir asks for the text and remembers your last ten answers.

Screen reader:

- Jump
- Text edit combo

The window is named Jump because the key is J.

### Step 4: Enter

Type access and press Enter.

Screen reader:

- Access On dot h t m

Jump looks at names. Control plus K looks inside the files.

### Step 5: Control+G

Control plus G, Go To, takes a path, completing it as you type, or offers your recent folders from a list.

Screen reader:

- Go To dialog, Folder: edit combo

### Step 6: Escape

Escape. Alt plus R lists the folders opened this session, newest first; one Enter returns to any of them.

Screen reader:

- FileDir, List box

### Step 7

Initial Change, Shift+F10 then I, jumps to the next name starting with a different letter -- a fast way down a long folder; Extension Change, Shift+F10 then E, jumps to the next kind of file.

### Step 8: Control+F

Control plus F filters the folder to the files matching a pattern -- star dot m p 3, or two patterns with a bar between -- until it is cleared; the status says filtered.

Screen reader:

- Filter dialog, Pattern: edit combo

### Step 9: Escape

Escape. Control plus K, Keywords, finds a word inside the body of files, not in their names; walk five uses it on a page of episodes.

Screen reader:

- FileDir, List box

### Step 10

Control plus Shift plus Q adds the current file or folder to the Quick folder, your list of favorites; Control plus Q opens that folder, from anywhere, and Enter there goes straight to the item.

### Step 11

Opening what you find. Enter opens the file in the program Windows has for it; Control plus E opens it in your editor, EdSharp when it is installed; Control plus W in your word processor; Shift plus Enter opens it as text whatever it is, which is how a strange file is looked into.

### Step 12: Shift+Slash

The question mark, What Content, says what is inside the current file without opening it: its kind, its size, its dates, the number of lines in a text file.

Screen reader:

- Plain text, 12 kilobytes, 212 lines, changed 3 October 2026

### Step 13: Control+Shift+T

Control plus Shift plus T, Show Type Extended, says more: every property of the current item in one alphabetical list, such as a document's title and author, or a sound file's length. Walk five shows the Player's own Extra Info.

Screen reader:

- Type Extended, read only edit

Confirm the wording with a live run: buildTutorials -live.

### Step 14: Escape

Escape. Shift plus Apostrophe says the folder you are in with its path, and the Apostrophe alone the current line with its mark, for when you have been away.

Screen reader:

- FileDir, List box

### Step 15

A planned misstep. Type a letter meaning to jump and nothing moves, because no name starts with it; the reader says the same line again. Control plus J with a word inside the name finds it instead.

### Step 16

The way back: Alt plus Left Arrow returns to the folder you came from, as a browser's Back does; Alt plus Right Arrow goes forward again. Together with Recent Folders, Alt plus R, you are never lost.

### Step 17

A path can be typed anywhere a folder is asked for, with the drive, and FileDir completes it as you type; a network share works the same way, with its two backslashes.

### Step 18

What this walk taught. I say the key; the reader says what it does.

### Step 19

Control plus J.

Screen reader:

- Jump

**Something to try:** Open a folder of your own, jump to a file by its first letters, and open it.

## 4 - Mark Files and Copy Them

Marking two files with the semicolon and copying both at once: the one idea behind every FileDir command that acts on several files. This walk assumes walk three.

**Before you start:** A folder of files is open.

### Step 1: Semicolon

Arrow to a file you want, and press the semicolon to mark it. Marking marks a file for the next command without moving you.

Screen reader:

- Marked

The slash key untags. Shift plus Home marks everything from here to the top.

### Step 2: Semicolon

Arrow to another file and mark that one too. FileDir says how many are marked as the number changes.

Screen reader:

- 2 marked files

Alt plus Y says the count at any time.

### Step 3: Control+Shift+C

Press Control plus Shift plus C, C for Copy, to copy the marked files to a folder. FileDir asks where to.

Screen reader:

- Copy To
- Folder edit

The window is named for the command. The box remembers the last ten answers.

### Step 4: Enter

Type the folder, or press Alt plus B to browse for it, then Enter.

Screen reader:

- 2 files copied

Nothing is moved; Control plus Shift plus M moves instead.

### Step 5

Other ways to mark. Spacebar toggles the current item; the greater-than key marks and moves to the next, so a run of files is marked as fast as you can press it; the less-than key untags the same way. Control plus A marks all, Control plus Shift plus A clears all.

### Step 6

Among the marked, Control plus Down Arrow and Control plus Up Arrow go to the next and previous marked item; Control plus Shift plus Home and End to the first and last. Shift plus M says whether the item you are on is marked.

### Step 7

What a mark feeds. Control plus Shift plus C copies the marked files to a folder you choose; Control plus Shift plus M moves them; Control plus Z zips them into one archive; Delete recycles them, after asking once. The same marks, a different verb.

### Step 8

Control plus C, Control plus X and Control plus V copy, cut and paste marked files through the clipboard, as in Windows Explorer -- so files from two folders can be gathered and pasted in a third. Alt plus C appends to the clipboard without clearing it.

### Step 9

A planned misstep. Moving to a folder that already holds a file of the same name: FileDir asks whether to overwrite, and says whether the one there is older or newer, so the answer is informed.

Screen reader:

- Overwrite report dot d o c x? The existing file is newer. Yes button

### Step 10: Escape

Escape answers No, so nothing is overwritten. Control plus S saves the mark states of this window; Control plus Shift plus S restores them -- for when a long selection must survive a detour.

Screen reader:

- FileDir, List box

### Step 11

Marking by rule. Alt plus Period marks every file and leaves the folders; Alt plus Shift plus Period marks duplicate files -- any file with the same content as another in the folder, however named -- which is how a Downloads folder is cleaned.

### Step 12

Control plus I inverts the marks: marked becomes unmarked and unmarked marked, for when it is easier to say what you do not want. Alt plus Comma untags everything except the current item.

### Step 13

A filter and a mark together: Control plus F to show only star dot j p g, Control plus A to mark them all, Control plus Shift plus M to move them to Pictures. Three keys, and a year of photographs is sorted.

### Step 14: Shift+S

Shift plus S says the size of the marked files together, before a copy to a small drive; Alt plus S says the size of the folder you are in.

Screen reader:

- 2 files, 48 megabytes

### Step 15

Renaming many: Control plus R takes a pattern with wildcards -- star dot j p e g to star dot j p g -- and renames every marked file by it, saying the count. F2 renames the current one by name.

### Step 16

Control plus Z zips the marked files into one archive named for the folder, or for a name you give; Control plus U unpacks the current archive into a folder of its name. Both say what they did and how many.

### Step 17

What this walk taught. I say the key; the reader says what it does.

### Step 18

Control plus Shift plus C.

Screen reader:

- Copy to Folder

**Something to try:** Mark three files and move them to a folder of your own.

## 5 - Play a Page's Media in the Homer Player

A saved podcast page's episodes found and queued in the Homer Player; the transport keys; the two searches, by name and by everything known; and Extra Info. This walk assumes walk three, and the player's own help, F1 inside it, has the rest.

**Before you start:** FileDir is open on a folder of saved podcast directories, on Access On dot h t m.

### Step 1: Control+P

This page lists the episodes of a podcast. Control plus P, Play Media, plays what is in it: FileDir reads the page, finds the media links, and opens the Player.

Screen reader:

- Play Media
- Looking for media links in Access On dot h t m
- Access On dot h t m
- Track list, 92 tracks from links in Access On dot h t m: List box

The window is named after the play list until something plays. Nothing plays yet.

### Step 2: Tab

The Player is a dialog, so Tab moves through it. In order: the track list, extra info, the sort order, next and previous track, forward and backward, the jump size, the two chapter buttons, where in track, rate, volume, then execute, stop, defaults, help and close.

Screen reader:

- Extra Info: edit read only

Every control has its own Alt key: T for the track list, X for extra info, O for order, E for execute, S for stop, H for help.

### Step 3: Shift+Tab

Three keys do most of the work. Enter plays the track the cursor is on. Space plays and pauses from anywhere but a button. Escape closes the Player.

Screen reader:

- Track list, 92 tracks from links in Access On dot h t m: List box
- Access On is coming soon

Shift plus Tab goes back the way you came.

### Step 4: DownArrow

The track list holds one line for each episode: its name, and its length where the page gave one. There is no number in front, so pressing a letter jumps to the first episode beginning with it.

Screen reader:

- Welcome to Access on, and AI to help you use your technology, 1 colon 09 colon 23

Arrowing through the list chooses nothing and plays nothing.

### Step 5: Enter

Press Enter to play the one you are on.

Screen reader:

- Playing

Now the window title is the track, so your screen reader's title key says what is playing.

### Step 6

There are two modes, and Enter follows them. While something plays, Enter is stop. While nothing plays, Enter is execute playback. The status line says which: press your screen reader's key for it.

Screen reader:

- Playing track 2 of 92, 12 min 3 sec of 1 hr 9 min

The status line is never announced. It waits until you ask.

### Step 7: Control+RightArrow

Control with an arrow is the transport. Sideways is time inside the track, up and down is tracks in the queue, the Page keys are chapters, and adding Shift means all the way.

Screen reader:

- 13 min 3 sec of 1 hr 9 min

The jump is a minute to begin with. Alt plus I offers fifteen seconds up to an hour.

### Step 8: Space

Press Space to pause.

Screen reader:

- Paused

Space plays and pauses from any control except a button, where Space presses the button.

### Step 9: Control+J

Now the two searches, which answer different questions. Control plus J jumps by the line the list shows. Type braillenote and press Enter.

Screen reader:

- Jump
- Text edit combo
- The BrailleNote Evolve from HumanWare

That title has the word in it, so Jump finds it.

### Step 10: Control+K

Control plus K searches everything known about each episode: the presenter, the date, the address, and the summary the page gave. Type meta glasses and press Enter.

Screen reader:

- Keywords
- Text edit combo
- Workaround for the Braille Screen Input Uber bug, Android becomes more restrictive, and assigning a Braille keyboard command to Sound Curtin

Those words are nowhere in that title. They are in the summary, which is why Keywords found it and Jump could not.

### Step 11: F3

Keywords takes more than one word. An ampersand means both, a bar means either, and a star stands for anything in the middle. F3 repeats whichever search you used last, and Shift plus F3 goes back.

Screen reader:

- 0 more matches for meta glasses

Control plus F filters the list to what matches; Control plus Shift plus F clears it.

### Step 12: Alt+X

Alt plus X is extra info: everything known about the episode the cursor is on, one field to a line, sorted by field. The cursor starts at the top.

Screen reader:

- Extra Info: edit read only
- Address https colon slash slash pinecast dot com slash listen

The fields come from the page, from the play list, and from ExifTool for a file on this computer.

### Step 13: Alt+H

Alt plus H is help. It leads with the keys that have no button, because those are the hardest to find.

Screen reader:

- Player Help
- PLAYER
- Every control has its own Alt key, the letter underlined in its name.
- These commands have no control, so they are listed first.
- FINDING A TRACK
- Control plus J jump to a track by name, as the list shows it
- Control plus K keywords, search everything known about the tracks
- F3, Shift plus F3 repeat the last jump or keyword search

Read it by line, or copy it. OK closes it.

### Step 14: Escape

Escape leaves the help. Escape again closes the Player, remembering the settings for this play list and where each episode had reached.

Screen reader:

- FileDir
- List box C:\PodcastDirectories

Open the same page tomorrow and it starts where you stopped.

### Step 15

That is the whole of it. One key to find a file, one key to play what is in it, Control with the arrows to move about, and Escape to come back.

Alt plus H inside the Player lists every key. F1 lists every control with what it does.

### Step 16

What this walk taught. I say the key; the reader says what it does.

### Step 17

Control plus P.

Screen reader:

- Play Media

### Step 18

Control plus K.

Screen reader:

- Keywords

### Step 19

Alt plus X.

Screen reader:

- Extra Info

**Something to try:** Open a podcast page of your own, play an episode, pause it, and search the queue for a word.

## 6 - Clean Up a Downloads Folder

One want: a Downloads folder full of copies, half-finished versions, nameless leftovers and names that say nothing, made tidy. FileDir marks each kind for you, deletes only after asking, and renames files after what is inside them. This walk assumes walks three and four.

**Before you start:** FileDir is open on your Downloads folder, which holds a few repeated downloads, a page saved with its leftovers, and pictures and PDFs with names such as IMG underscore 4021.

### Step 1

One want: a Downloads folder I can find things in. It holds the same file downloaded twice, report dash 1 beside report, files named only with numbers, and pictures called IMG underscore something.

### Step 2: Alt+Shift+Y

Alt plus Shift plus Y, Y for Yield, says how many items are marked and their size. A clean start should have none.

Screen reader:

- Yield marked
- No items.

### Step 3: Alt+Shift+Period

First, exact copies. Alt plus Shift plus Period is Mark Duplicate Files. It compares the files byte by byte, keeps the first of each set, and marks the rest.

Screen reader:

- report (1) dot p d f
- budget copy dot x l s x
- 2 duplicates marked. Nothing was deleted.

### Step 4

The reader named each file it marked, then the count. Nothing was deleted: marking only points, as in walk four.

### Step 5: Alt+Shift+Comma

Next, versions of the same thing: content dot p d f, content dash 1 dot p d f. Alt plus Shift plus Comma is Mark Similar Files, the key beside it. It keeps the largest of each group, since a broken download is the smaller one.

Screen reader:

- content dash 1 dot p d f
- 1 similar file marked, keeping the largest of each. Nothing was deleted.

### Step 6

Chapter 1 and Part 2 are left alone. Only a number set off by a dash, a space or brackets counts as a copy.

### Step 7: Shift+F10

Last, the leftovers of a saved web page: files named 2 dash dot h t m, or just a number. Mark Nameless Files has no key of its own, so it is on the Context Menu. Shift plus F10 opens it.

Screen reader:

- Context Menu
- Extension Change, E

The menu's first line, sorted by name. Confirm with a live run: buildTutorials -live.

### Step 8: N

Each line has a letter. N, November, is Mark Nameless Files.

Screen reader:

- 2 dash dot h t m
- 1 dot j p g
- 2 nameless files marked. Nothing was deleted.

N comes from the kit's Context Menu layout for FileDir's commands without keys. Confirm with a live run: buildTutorials -live.

### Step 9: Alt+Shift+Y

Alt plus Shift plus Y again.

Screen reader:

- Yield marked
- 5 files
- 3.2 megabytes

### Step 10: Control+DownArrow

Five marked. Before deleting, I listen to each one. Control plus Down Arrow goes to the next marked item.

Screen reader:

- report (1) dot p d f, marked, 4 of 38

Confirm the wording with a live run: buildTutorials -live.

### Step 11: Slash

A planned misstep. One of the nameless files, 1 dot j p g, is a photo I want to keep. I go to it with Control plus Down Arrow and press Slash, which unmarks.

Screen reader:

- Unmarked

### Step 12: Delete

Now Delete. With items marked, FileDir asks first whether to act on the marked ones or on the current one alone.

Screen reader:

- Delete recycle
- FileDir dialog
- The current item is not marked.
- Marked items (4) button, Alt plus M

Taken from the kit's Marked or Current dialog. Confirm with a live run: buildTutorials -live.

### Step 13: Enter

Enter chooses the marked items. Then a last check, with every name listed.

Screen reader:

- Confirm dialog
- Sure? report (1) dot p d f, budget copy dot x l s x, content dash 1 dot p d f, 2 dash dot h t m
- No button, Alt plus N

Confirm the wording with a live run: buildTutorials -live.

### Step 14: Alt+Y

No has the focus, so a stray Enter deletes nothing. Alt plus Y, Y for Yes, deletes.

Screen reader:

- report (1) dot p d f
- Done!

The reader says each name as it goes, then Done. Confirm with a live run: buildTutorials -live.

### Step 15

They went to the Recycle Bin. Control plus B opens it, if one was a mistake.

### Step 16: Control+Shift+I

Now the names that say nothing. I mark the pictures and PDFs with the semicolon, from walk four, then press Control plus Shift plus I, I for Identify: Rename to Identify Content.

Screen reader:

- Rename to Identify Content
- Harbor at dawn dot j p g
- Lease agreement 2026 dot p d f
- 2 files renamed.

Confirm the wording with a live run: buildTutorials -live.

### Step 17

It reads each file's own title, a photo's caption, a PDF's title, a song's name, and renames the file after it, saying each new name. It does not ask first; F2 renames any one by hand.

### Step 18: Control+Shift+I

A planned misstep: a scan with no title inside it. I press Control plus Shift plus I on it, and FileDir leaves it as it is and says why.

Screen reader:

- Rename to Identify Content
- Not renamed. Scan 7 dot p d f: nothing inside it identifies its content

### Step 19: Control+F2

Last, order. Chapter 10 lists before Chapter 2, because the names sort letter by letter. Control plus F2 is Reorder Names, in the F2 family of renaming.

Screen reader:

- Reorder Names dialog
- 12 names will change:
- Rename button

Confirm the wording with a live run: buildTutorials -live.

### Step 20: Enter

It lists each old name beside its new one before changing anything. Enter renames.

Screen reader:

- 12 files renamed.

### Step 21

What this walk taught. I say the key; the reader says what it does.

### Step 22

Alt plus Shift plus Period.

Screen reader:

- Mark Duplicate Files

### Step 23

Alt plus Shift plus Comma.

Screen reader:

- Mark Similar Files

### Step 24

Shift plus F10, then N.

Screen reader:

- Mark Nameless Files

### Step 25

Control plus Shift plus I.

Screen reader:

- Rename to Identify Content

### Step 26

Control plus F2.

Screen reader:

- Reorder Names

### Step 27

What I did not have to do. Open each file to find out whether it was a copy.

Screen reader:

- The bytes were compared for you.

### Step 28

Type a new name for every picture.

Screen reader:

- Each name came from inside the file.

**Something to try:** Run the three Mark commands on your own Downloads folder, hear what each marked with Control plus Down Arrow, and delete only what you are sure of.

## 7 - Convert and Combine Documents

One want: documents in the form you need -- a Word file as a web page, a book's chapters as one file with a table of contents, a saved article without its menus -- without opening any of them. Control plus Shift plus X, X for Export, does the first two; Save Main Content, on the Context Menu, does the third, and Check Accessibility, beside it, finds what would trouble a reader before a document is shared. This walk assumes walks four and six.

**Before you start:** FileDir is open on a folder that holds report dot d o c x, three chapters as Word files, a subfolder and a saved web page.

### Step 1

One want: documents in the form I need, without opening them. First, a Word report as a web page.

### Step 2: Control+Shift+X

I arrow to the report. Control plus Shift plus X is Export Type, X for Export, as in DbDo and EdSharp.

Screen reader:

- Export Type
- Pick dialog
- htm, web page, 1 of 12

The list's length depends on the conversions this computer has. Confirm with a live run: buildTutorials -live.

### Step 3: DownArrow

Each line starts with the extension, so a letter jumps to it, and the list holds only what this file can truly become. Down Arrow hears the next.

Screen reader:

- md, Markdown, 2 of 12

Confirm the wording with a live run: buildTutorials -live.

### Step 4: Shift+F1

Shift plus F1 says what a line makes, and the tools FileDir tries, in order.

Screen reader:

- Makes a Markdown file. Tries Pandoc.

The kit's targetHint gives the sentence. Confirm with a live run: buildTutorials -live.

### Step 5: UpArrow

I want the web page. Up Arrow back to it, and Enter converts.

Screen reader:

- htm, web page, 1 of 12

### Step 6: Enter

Enter.

Screen reader:

- Writing htm files
- report dot d o c x, 1 of 1
- 1 file written.

### Step 7

The web page lands beside the report with the same name, and focus moves to it. Nothing is ever overwritten: a second report dot h t m would get a number. FileDir remembers the choice, so a Word file next time starts on web page.

### Step 8: Control+Shift+X

A planned misstep. I press Control plus Shift plus X on a folder by mistake.

Screen reader:

- Export Type
- No file to convert.

### Step 9

A folder is not converted, only the files in it. Nothing happened, and focus is where it was.

### Step 10: Semicolon

Now the chapters, three files to become one. Walk six's Reorder Names made sure they list in order. I mark all three with the semicolon.

Screen reader:

- Marked

### Step 11: Control+Shift+X

Control plus Shift plus X. With items marked, FileDir first asks which to act on, as Delete did in walk six.

Screen reader:

- Export Type
- FileDir dialog
- The current item is one of the marked.
- Marked items (3) button, Alt plus M

Taken from the kit's Marked or Current dialog. Confirm with a live run: buildTutorials -live.

### Step 12: End

Enter for the marked ones. With two or more documents marked, the list ends with three ways to join them. End goes to the last line.

Screen reader:

- md, combined, one Markdown file of them all, 15 of 15

Confirm the wording with a live run: buildTutorials -live.

### Step 13: UpArrow

Up Arrow, to the Word document.

Screen reader:

- docx, combined, one Word document of them all, 14 of 15

Confirm the wording with a live run: buildTutorials -live.

### Step 14: Enter

Enter. FileDir asks for the new file's name, starting from the folder's.

Screen reader:

- Combine dialog
- File name: edit, Chapters dot d o c x

Confirm the wording with a live run: buildTutorials -live.

### Step 15: Enter

The name will do. Enter.

Screen reader:

- Combining 3 documents
- Chapters dot d o c x written.

### Step 16

One Word document: a table of contents first, then each chapter as a section under its title, in the order the list showed them. Alt plus A, Alpha Order, sets that order before combining.

### Step 17: Control+Shift+A

Before I share the book, I check it for accessibility problems. Control plus Shift plus A unmarks the chapters first, so the next command acts on the book alone.

Screen reader:

- Unmark All

### Step 18: Shift+F10

Check Accessibility has no key. Shift plus F10 opens the Context Menu from walk six; M, Mike, opens its Misc group.

Screen reader:

- Context Menu
- Extension Change, E

### Step 19: M

M.

Screen reader:

- Misc submenu
- Check Accessibility, A

Letters from the kit's Context Menu layout for FileDir. Confirm with a live run: buildTutorials -live.

### Step 20: A

A, Alpha, is Check Accessibility.

Screen reader:

- Check Accessibility
- Accessibility Check 2026-12-18 1930 dot h t m written.

The name carries the date and time it was made. Confirm with a live run: buildTutorials -live.

### Step 21

The report opens in the browser. It uses the rules extCheck uses, for Word, Excel, PowerPoint and Markdown files: a summary first, then a heading for each file with problems, and one list item to each problem, saying the rule, where it is, and how to fix it. Marked files are checked together, and a kind of file the rules do not read is named at the end. Alt plus F4 closes the browser.

### Step 22

Last, a saved web page, an article buried in menus, banners and sidebars. I arrow to it.

### Step 23: Shift+F10

Save Main Content is in the same Misc group. Shift plus F10.

Screen reader:

- Context Menu
- Extension Change, E

### Step 24: M

M.

Screen reader:

- Misc submenu
- Check Accessibility, A

Letters from the kit's Context Menu layout for FileDir. Confirm with a live run: buildTutorials -live.

### Step 25: S

S, Sierra, is Save Main Content.

Screen reader:

- Save Main Content
- Saved Pasta recipe main dot h t m

### Step 26

A new page, named with the word main, holds only the article. The question mark reads it, as walk eight shows. With no page current or marked, the command asks for a web address instead.

### Step 27

What this walk taught. I say the key; the reader says what it does.

### Step 28

Control plus Shift plus X.

Screen reader:

- Export Type

### Step 29

Control plus Shift plus A.

Screen reader:

- Unmark All

### Step 30

Shift plus F10, then M, then A.

Screen reader:

- Check Accessibility

### Step 31

Shift plus F10, then M, then S.

Screen reader:

- Save Main Content

### Step 32

What I did not have to do. Open each chapter and paste it into one document.

Screen reader:

- The chapters were joined, with a table of contents.

### Step 33

Delete the menus and sidebars from a saved page by hand.

Screen reader:

- The article was kept, and the rest left out.

**Something to try:** Mark the chapters of something you are writing, combine them into one Word document, open it to hear its table of contents, and check it with Check Accessibility.

## 8 - Ask About Files and Pictures

One want: to know what a document says and what a photo shows, without opening either. The question mark reads a file at once; Shift plus F12 asks a model on this computer about it; Describe Images writes what a picture shows into the picture itself; and Computer Report answers what this computer holds. This walk assumes walks six and seven.

**Before you start:** A model is installed for FileDir's AI commands, with the model that describes pictures, and the folder holds a long report, the article saved in walk seven, and the photos renamed in walk six.

### Step 1

One want: to know what is in a file before deciding to open it. Nothing here leaves the computer.

### Step 2: Question

The quickest look is the question mark, Say What Content. On the article saved in walk seven, it reads the title and then the article, at once.

Screen reader:

- Pasta recipe
- Bring a large pot of salted water to the boil.

Confirm the wording with a live run: buildTutorials -live.

### Step 3: Control

Control stops the speech, as it does anywhere. On a Word file or a PDF the question mark reads the text; on a zip, it lists what the zip holds.

The reader stops talking, silent until the next key.

### Step 4: Shift+F12

A long report is another matter: I want its gist. I arrow to it. Shift plus F12 is Chat about File: the question travels with the file's text.

Screen reader:

- Chat about File dialog
- Question: edit

### Step 5: Summarize this in three sentences.

I type the question.

Screen reader:

- Summarize this in three sentences.

### Step 6: Enter

Enter asks.

Screen reader:

- Asking qwen2 point 5 colon 7 b. This can take a while.
- Chat about File dialog
- Answer: read only edit, This is the quarterly budget report for the Seattle office.

Confirm the wording with a live run: buildTutorials -live.

### Step 7: DownArrow

The answer is in a box I can arrow through line by line. Down Arrow reads the next.

Screen reader:

- Spending rose by 8 percent, mostly for travel.

Confirm the wording with a live run: buildTutorials -live.

### Step 8: Escape

An answer is a summary to check against the report, not a fact to rely on. Escape returns to the list.

Screen reader:

- Quarterly report dot d o c x, 3 of 14

Confirm the wording with a live run: buildTutorials -live.

### Step 9: F12

A planned misstep. F12 without Shift is Chat with AI, which brings no file along. Asked to summarize this, it would answer about nothing in particular.

Screen reader:

- Chat with AI dialog
- Question: edit

### Step 10: Escape

Escape closes it unasked. Shift is what brings the file. F12 alone is for questions about nothing on disk, such as what an EPUB file is.

Screen reader:

- Quarterly report dot d o c x, 3 of 14

Confirm the wording with a live run: buildTutorials -live.

### Step 11: Shift+F10

Now the pictures. Walk six gave this one a name from its caption; I want to know what it shows, and to keep that in the file. Describe Images has no key, so it is on the Context Menu, under Misc, as Save Main Content was.

Screen reader:

- Context Menu
- Extension Change, E

### Step 12: M

M, for Misc.

Screen reader:

- Misc submenu
- Check Accessibility, A

Letters from the kit's Context Menu layout for FileDir. Confirm with a live run: buildTutorials -live.

### Step 13: D

D, Delta.

Screen reader:

- Describe Images
- Describing with qwen2 point 5 v l colon 7 b
- A harbor at dawn, with fishing boats tied to a wooden pier.

The last line is the short description, which FileDir says at once for one picture. Confirm with a live run: buildTutorials -live.

### Step 14

The model that sees pictures runs on this computer. Its words went into the picture itself: a short alternative text and a longer description, in the fields made for accessibility, the caption photo programs show, and the Title and Comments Windows shows. The file's date was kept.

### Step 15

Marked pictures are described one after another, each with its count and percent, ending with how many were described. A first picture can take a minute while the model loads.

### Step 16: Shift+F10

A planned misstep: Describe Images again on the same picture. Shift plus F10.

Screen reader:

- Context Menu
- Extension Change, E

### Step 17: M

M.

Screen reader:

- Misc submenu
- Check Accessibility, A

### Step 18: D

D. The picture already has a description, so FileDir asks first.

Screen reader:

- Describe Images
- Describe Images dialog
- This picture already has a description. Replace it?
- No button, Alt plus N

Confirm the wording with a live run: buildTutorials -live.

### Step 19: Enter

No has the focus, so Enter keeps what is there.

Screen reader:

- Nothing to describe.

### Step 20: Question

And the question mark on a picture says its description, whoever wrote it.

Screen reader:

- A harbor at dawn, with fishing boats tied to a wooden pier.

Confirm the wording with a live run: buildTutorials -live.

### Step 21: Shift+F10

Last, a question about the computer itself: what it holds and how it is set up, as a program like Belarc Advisor reports it. Computer Report is in the same Misc group.

Screen reader:

- Context Menu
- Extension Change, E

### Step 22: M

M.

Screen reader:

- Misc submenu
- Check Accessibility, A

### Step 23: C

C, Charlie, is Computer Report. It says each part as it reads it.

Screen reader:

- Computer Report
- Hardware
- Computer Report HOMEPC 2026-12-18 dot h t m written.

The parts spoken and the computer's name vary. Confirm with a live run: buildTutorials -live.

### Step 24

The report opens in the browser, with a Markdown copy beside it. It starts with a summary, then has a heading for each part: accessibility settings, drives, hardware, network, printers, security, software, startup programs, user accounts and Windows. It reads Windows itself, nothing leaves the computer, and license keys and passwords are left out.

### Step 25

What this walk taught. I say the key; the reader says what it does.

### Step 26

Question mark.

Screen reader:

- Say What Content

### Step 27

Shift plus F12.

Screen reader:

- Chat about File

### Step 28

F12.

Screen reader:

- Chat with AI

### Step 29

Shift plus F10, then M, then D.

Screen reader:

- Describe Images

### Step 30

Shift plus F10, then M, then C.

Screen reader:

- Computer Report

### Step 31

What I did not have to do. Send a picture to a website to learn what it shows.

Screen reader:

- The picture never left this computer.

### Step 32

Type a description into every photo's properties.

Screen reader:

- The description was written into each file.

**Something to try:** Describe a photo of your own, then press the question mark on it to hear what was written into it.

## 9 - Conclusion

The conclusion and summary of the walks; the words FileDir uses, in two voices; then more information: the help built into the program and where to learn more.

**Before you start:** Nothing is needed.

### Step 1

What to carry away: a key is named for a word of its command, so it can be guessed. Then one thing from each task walk; I say it, and the reader gives the key.

### Step 2

Walk two: the installer is a one-time visit; F11 brings each update.

Screen reader:

- F11

### Step 3

Walk three: a folder is a list; a letter, Jump and a filter get you down it.

Screen reader:

- Control plus F

### Step 4

Walk four: mark, then act -- copy, move, zip, delete -- on every marked file at once.

Screen reader:

- Control plus Shift plus M

### Step 5

Walk five: everything a page or a folder holds, played in the Homer Player.

Screen reader:

- Control plus P

### Step 6

Walk six: FileDir marks the copies for you, and deletes only after asking.

Screen reader:

- Alt plus Shift plus Period

### Step 7

Walk seven: one file into another kind, or many into one.

Screen reader:

- Control plus Shift plus X

### Step 8

Walk eight: a question about a file, answered on this computer.

Screen reader:

- Shift plus F12

### Step 9

Where the walks stop and the guide begins: scheduled jobs, the clipboard commands, the web links in the Quick folder, printing, and the settings that change what is said. F1 has all of it, in the same order as the menus.

### Step 10

Now the words FileDir uses, in alphabetical order. I say the term; the reader says what it means.

### Step 11

combined document.

Screen reader:

- One file made from the marked documents, with a table of contents. Control plus Shift plus X.

### Step 12

Context Menu.

Screen reader:

- The commands that have no key, each with a letter to press. Shift plus F10.

### Step 13

duplicate.

Screen reader:

- A file whose bytes repeat an earlier file's. Alt plus Shift plus Period marks them.

### Step 14

filter.

Screen reader:

- The folder narrowed to the names that match. Control plus F; Control plus Shift plus F clears it.

### Step 15

Homer Player.

Screen reader:

- The player every Homer program shares, for a queue of tracks. Control plus P.

### Step 16

jump.

Screen reader:

- Reaching a file by typing a few letters of its name. Control plus J; F3 finds the next.

### Step 17

keywords.

Screen reader:

- A search across everything known about each file: name, title, text. Control plus K.

### Step 18

marked.

Screen reader:

- Chosen for the next command. The semicolon marks; Slash unmarks; Shift plus M says whether the current item is.

### Step 19

nameless file.

Screen reader:

- A file whose name holds no letter, such as 2 dash dot h t m. Shift plus F10, then N, marks them.

### Step 20

Quick folder.

Screen reader:

- Your favorite files, folders and links. Control plus Q opens it.

### Step 21

similar files.

Screen reader:

- Versions of one file, such as content and content dash 1. Alt plus Shift plus Comma marks all but the largest.

### Step 22

sort.

Screen reader:

- The order of the list: Alt plus A by name, Alt plus D by date; Shift reverses it.

### Step 23

yield.

Screen reader:

- How many items there are, and their size. Alt plus Y for all; Alt plus Shift plus Y for the marked.

### Step 24: Control+F1

Last, help: built in, and the same in every Homer program. With the Key Describer on, Control plus F1, each help key says what it does instead of doing it.

Screen reader:

- Key Describer On

### Step 25: F1

The guide.

Screen reader:

- Documentation|F1|Open the FileDir guide.

The Key Describer speaks the command, its key and what it does, and runs nothing (10 December 2026). Confirm the wording with a live run: buildTutorials -live.

### Step 26: Alt+Shift+F1

The quick start.

Screen reader:

- ReadMe|Alt plus Shift plus F1|Open the quick start.

The Key Describer speaks the command, its key and what it does, and runs nothing (10 December 2026). Confirm the wording with a live run: buildTutorials -live.

### Step 27: Control+Shift+F1

What changed, newest first.

Screen reader:

- History of Changes|Control plus Shift plus F1|Open the history of FileDir's changes, newest first.

The Key Describer speaks the command, its key and what it does, and runs nothing (10 December 2026). Confirm the wording with a live run: buildTutorials -live.

### Step 28: Alt+F1

The version.

Screen reader:

- About|Alt plus F1|Say FileDir's version and release date.

The Key Describer speaks the command, its key and what it does, and runs nothing (10 December 2026). Confirm the wording with a live run: buildTutorials -live.

### Step 29: Shift+F1

What the control or the item with focus is.

Screen reader:

- What This Does|Shift plus F1|Say what the control with focus does, or what the item you are on in a list is.

The Key Describer speaks the command, its key and what it does, and runs nothing (10 December 2026). Confirm the wording with a live run: buildTutorials -live.

### Step 30: Control+Slash

Where you are; pressed twice, every key, in a window you can search.

Screen reader:

- Where Am I|Control plus slash|Say where you are, what has focus and its keys.

The Key Describer speaks the command, its key and what it does, and runs nothing (10 December 2026). Confirm the wording with a live run: buildTutorials -live.

### Step 31: Alt+F12

These walks.

Screen reader:

- Play Tutorials|Alt plus F12|Play the spoken tutorials.

The Key Describer speaks the command, its key and what it does, and runs nothing (10 December 2026). Confirm the wording with a live run: buildTutorials -live.

### Step 32: Alt+F10

Every command in one list, with its key, to search.

Screen reader:

- Alternate Menu|Alt plus F10|Pick any command from one list, in menu, name or key order.

The Key Describer speaks the command, its key and what it does, and runs nothing (10 December 2026). Confirm the wording with a live run: buildTutorials -live.

### Step 33: Shift+F10

Commands that have no key, each with a letter.

Screen reader:

- Context Menu|Shift plus F10|Pick from a menu of the commands that have no key.

The Key Describer speaks the command, its key and what it does, and runs nothing (10 December 2026). Confirm the wording with a live run: buildTutorials -live.

### Step 34: Control+F1

Control plus F1 again, and keys act again. The commands with no key, such as Hotkeys, the tutorials' text and this version's announcement, are on the Help menu and in Alt plus F10.

Screen reader:

- No Key Describer

### Step 35

The ReadMe is the short start; the guide is the reference; Hotkeys lists every key three ways. All three are in the help folder of the installation, and on the project's GitHub page.

### Step 36

F11 checks for a newer version and offers to install it. The project is at github dot com, slash JamalMazrui, slash FileDir.

### Step 37

FileDir is one of the Homer Suite, free programs for working by ear: navigate files and directories with FileDir; create and edit documents with EdSharp; manage and query data with DbDo; browse and view pages with HomerView. They share their keys and their player, so learning one is most of learning the next.

**Something to try:** Open the folder you use most, mark three files, and move them; then do one thing from each task walk.

<!-- walkthrough ends -->

## 1. Your First Five Minutes

**The job: get oriented.**

1. Press **Alt+Control+F**. FileDir opens on a folder, and the title bar gives
   its path.
2. **Arrow up and down** the list. Folders come first, then files, each sorted
   by name.
3. Press **Apostrophe** to hear the name of the item you are on. This is the
   key you will press most.
4. Press **Shift+S** for its size, **Shift+D** for its date, **Shift+T** for its
   type, and **Alt+P** for the full path.
5. Press **Shift+5** to hear how far down the list you are, as a percent of how
   many there are; Alt+Delete adds the item's number.
6. Press **Enter** on a folder. A new window opens on it, and the first window
   is still there behind it.
7. Press **Backspace** to open the folder above. Notice that this opened another
   window too.
8. Press **Control+F6** to move between the windows you have open, and
   **Control+F4** to close the one you are in.
9. Press **Shift+Backspace**. This time the same window moves up instead of
   opening a new one. That pairing is everywhere in FileDir: the plain key
   opens, and Shift reuses.
10. Press **F1** for the guide when you want the whole picture.

**What you learned:** where you are, what you are on, and the difference between
opening and going.

## 2. Finding Something in a Crowded Folder

**The job: get to one file among hundreds.**

1. Open a folder with a lot in it — your Downloads folder will do.
2. **Type the first few letters** of the name. FileDir moves as you type.
3. Press **Control+J** for Jump. Type any part of a name and press Enter, and
   FileDir goes to the next item containing it. Not just the start: any part.
4. Press **Control+J** again and press Enter with the box empty to repeat the
   last jump.
5. Try jumping to a **backslash**. That is the folder symbol, so it takes you to
   the next folder. The attribute symbols all work this way: a right parenthesis
   for hidden, a right bracket for read only, a right brace for system.
6. Press **Control+F** for Filter. Type a word and the list narrows to items
   containing it. Clear the filter to bring the rest back.
7. Press **Alt+Shift+F** for File Find to search inside files rather than in
   names, when what you remember is a phrase in a document rather than its name.

**What you learned:** four different ways to find something, each quicker than
scrolling.

## 3. Tagging, and Why It Changes Everything

**The job: act on many files at once.**

Tagging is the idea the rest of FileDir is built on. A command works on what you
tagged; with nothing tagged, it works on the item you are on. So you never have
to tag, and when you do, one command does the work of twenty.

1. Move to a file and press **Space**. It is now tagged. Press Space again to
   untag it.
2. Tag three or four files this way.
3. Press **Alt+Shift+L** to hear the list of what you have tagged.
4. Press **Alt+Shift+Y** to hear how many they are and how much they come to
   altogether.
5. Press **Greater Than** on an untagged file: it tags and moves down, which is
   quicker when you are tagging a run by hand. **Less Than** untags and moves
   down.
6. Now a range. Move to where a run starts and press **F8**. Move to where it
   ends and press **Shift+F8**. Everything between is tagged.
7. Press **Alt+Shift+F8** to untag a range the same way.
8. Press **Slash** to untag everything, and **Semicolon** to tag everything.
9. Press **Alt+I** — Invert Tagged — to swap what is tagged for what is not.
   Tagging the three files you do not want and inverting is often quicker than
   tagging the forty you do.
10. Press **Control+S** to save your tags, so you can come back to the same set
    later.

**What you learned:** the whole tag vocabulary. Every command from here on uses
it.

## 4. Copying and Moving Between Two Folders

**The job: get files from one place to another.**

1. Open the folder you are copying **from**.
2. Press **Control+O** to open the folder you are copying **to** in a second
   window. Type or paste its path.
3. Press **Control+F6** to go back to the first window.
4. **Tag** the files you want, as in tutorial 3.
5. Press **Control+Shift+C** for Copy to Folder. FileDir asks where to. The other open
   window is offered, so you usually just press Enter.
6. Press **Control+F6** to look at the destination and confirm they arrived.
7. Press **Control+Shift+M**, Move to Folder, instead of Control+Shift+C to move
   rather than copy.
8. Press **Alt+P** on a file and then paste elsewhere: FileDir put the full path
   on the clipboard, which is often what you actually wanted.

**What you learned:** two windows are two folders, and tagging plus one key
moves any number of files.

## 5. Reading a Document Without Opening It

**The job: find out what is in a file without waiting for Word.**

1. Move to a document — a .docx, a .pdf, a .md, or a plain text file.
2. Press **Question Mark**. FileDir converts the file to text and reads it out.
   Word and PowerPoint files need Office installed; PDF and Markdown do not.
3. Press **Control+Shift+X** — Export Type — on a tagged set and pick plain text to
   write each one out as a .txt file you can read or search.
4. Press **Alt+Shift+C** — Append File Contents — to put the text of every tagged file on
   the clipboard, one after another. Useful for gathering notes scattered across
   a folder.
5. Press **Control+T** to open the file in your text editor when you want to change it
   rather than read it.

**What you learned:** the fastest way to answer "what is this file?"

## 6. Zipping and Unzipping

**The job: pack files up and take them apart.**

1. **Tag** the files you want to pack.
2. Press **Control+Z** for Zip. FileDir asks for a name and makes the
   archive in the current folder.
3. Move to the new archive and press **Enter**. You are now looking inside it as
   though it were a folder.
4. Press **Backspace** to come out again.
5. Tag one or more archives and press **Control+U** — Unarchive — to
   extract them. FileDir handles nearly every archive format, not only zip.
6. Press **Alt+U**, Unarchive without Subfolders, to extract without recreating
   the folders inside, when you want everything in one place.
7. Choose **Unarchive Test** on the Misc menu to test an archive without
   extracting anything.

**What you learned:** archives are just folders, and packing is one key.

## 6a. Converting a Folder to Another Format

**The job: turn a folder of Word documents into Markdown, or anything into
anything.**

This needs Pandoc, which the FileDir installer marks by default. If you unmarked
it, run `installPandoc.cmd` in the FileDir folder as an administrator.

1. Open the folder and **tag** the files to convert.
2. Press **Control+Shift+X** for Export Type.
3. A list of ten formats appears, each with its extension named. **Arrow to the
   one you want** and press Enter. FileDir remembers your choice for next time.
4. Listen. FileDir says which file it is on and how many there are.
5. A file that cannot become the format you chose is skipped, and FileDir says
   so by name.
6. At the end you hear how many were converted, how many skipped, and how many
   failed. The folder refreshes so the new files are there.
7. Press **Question Mark** on one to hear the result.

**What you learned:** batch conversion between any two formats Pandoc handles,
and what to do about the ones it does not.

## 7. Translating a Folder of Files

**The job: read documents in a language you do not speak, without sending them
anywhere.**

This needs Ollama, which the FileDir installer offers as a checkbox. If you did
not mark it, run `installOllama.cmd` in the FileDir folder, or install FileDir
again and mark the box. If you already installed Ollama for EdSharp or DbDo, it
is already here — one installation serves them all.

1. Open the folder holding the documents.
2. **Tag** the ones to translate. One is fine; twenty is the point.
3. Press **Alt+Shift+F7** for Translate File.
4. Type the language you want — Spanish, French, Arabic, whatever it is — and
   press Enter. FileDir remembers your answer for next time.
5. Listen. FileDir says which file it is on and which part of it, because a
   model takes its time and silence is hard to tell from a fault.
6. When it finishes, the folder refreshes and you will see a new file beside
   each original, named `<name>.<language>.txt`. Nothing was overwritten.
7. Press **Question Mark** on one to hear the translation.

**Two things worth knowing.** The translation happens on your own computer:
nothing is uploaded, which is why this is safe for something private. And if you
install the larger qwen2.5:7b model, FileDir uses it automatically and the
translations are noticeably better; you do not configure anything.

**What you learned:** batch translation of a whole folder, entirely offline.

## 8. Renaming a Batch of Files

**The job: fix forty file names at once.**

1. **Tag** the files to rename.
2. Press **Control+R** for Rename Tagged.
3. Give the pattern you want. FileDir shows you what each name will become
   before anything changes.
4. Read the list, and press Enter to go ahead or Escape to think again.
5. Press **Control+N** to make a new folder first if the renamed files should
   live somewhere of their own.

**What you learned:** renaming is a review-then-commit operation, so a mistake
costs you nothing.

## 8a. Playing a Page of Podcasts

**The job: listen to episodes linked from a saved web page, without leaving
FileDir.**

1. Move to the page -- a saved .htm, or a Markdown directory of shows.
2. Press **Control+P** for Play Media. FileDir reads the page, finds the
   media links, and opens the Homer Player with one track per link, named with
   the words the page used.
3. You land in the **Track list**. Arrow through it: nothing plays while you
   read, and nothing is chosen until you say so.
4. Press **Enter**, or **Alt+E** for Execute playback, to play the one you are
   on.
5. While it plays: **Shift+Right** and **Shift+Left** jump by the increment,
   **Shift+Down** and **Shift+Up** move to the next and previous track,
   **Scroll Lock** pauses and resumes. Each of those plays what it lands on, so
   you can hear whether you got where you meant to.
6. **Alt+Shift+A** says where you are in the track; **Alt+Shift+W** says the
   track, its number and the position together.
7. To change how the list is arranged, press **Alt+O**, arrow to Title or
   Length, and press **Enter** -- reading the choices changes nothing; Enter
   applies the one you are on.
8. **Escape** closes. Everything you set is remembered for that page, and so is
   where each track had reached, so opening it again starts where you stopped.

**To keep a piece of an episode:** play to where it should begin and press
**F8**, play to where it should end and press **Shift+F8**, then **Alt+C** for
Clip to file. FileDir writes that piece as its own media file and puts the file
on the clipboard.

## 9. Making FileDir Yours

**The job: change the things that annoy you.**

1. Press **Control+F1** and wander the keys for a while. Key Describer is the
   fastest way to find out what is there.
2. Press **Alt+F10** for the Alternate Menu and read the whole command list
   alphabetically. Filter it with Control+F.
3. Press **Control+Slash** twice to open Where Am I, which lists every command
   three ways: by name, by key, and grouped by the modifier a key starts with.
4. Press **Alt+Shift+C** for Configuration Options and set what you want changed
   for good.
5. Press **Alt+Shift+M** for Manual Options to change something for this session
   only.
6. Press **F11** now and then for Elevate Version, which checks whether a newer
   FileDir has been released.

**What you learned:** where the settings are, and how to explore the rest on
your own.

End of Document
