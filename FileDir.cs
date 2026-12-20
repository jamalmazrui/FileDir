// FileDir -- a keyboard-driven file and directory manager for Windows.
//
// Copyright 2006-2026 by Jamal Mazrui
// MIT License. See License.md, which carries the terms in full.
//
// No version or date is written here. Both went stale the moment they were
// typed: this header said "5.0 beta" and "June 17, 2026" through nineteen
// releases, and claimed the modified GPL for months after the change to MIT.
// The version comes from version.txt by way of BuildVersion, generated at build
// time, and the date is the build date of the assembly.

using BrendanGrant.Helpers.FileAssociation;
using ICSharpCode.SharpZipLib.Zip;
//using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.FileIO;
using Microsoft.Win32;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Media;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
//using System.Timers;
using System.Windows.Forms;
using Tektosyne.NetMail ;
using Tektosyne.Win32Api;

[assembly: AssemblyTitle("FileDir")]
[assembly: AssemblyProduct("FileDir")]
// Single-sourced from AppVersion in FileDir_setup.iss: Build.cmd generates
// Version.cs (BuildVersion.Version) from it.  This replaces the wildcard "5.0.*",
// which made the assembly version a build TIMESTAMP unrelated to the release --
// so the program, the installer, and the release tag could never agree.
// AssemblyFileVersion also stamps the Win32 version resource, so the version is
// visible in Explorer's file properties and readable by tools.
[assembly: AssemblyVersion(BuildVersion.Version)]
[assembly: AssemblyFileVersion(BuildVersion.Version)]
[assembly: AssemblyDescription("FileDir file manager")]
[assembly: AssemblyCompany("NonvisualDevelopment.org")]
[assembly: AssemblyCopyright("Copyright 2006 - 2026 by Jamal Mazrui")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCulture("")]		

namespace FileDir {

class singleInstanceApplication : WindowsFormsApplicationBase {

public singleInstanceApplication() {
this.IsSingleInstance = true;
// Move to startup delegate to speed up subsequent invocations
/*
this.UnhandledException += UnhandledExceptionMethod;

Homer.Util.initJfw();
//Homer.LbcAsk.show("Path", Environment.GetEnvironmentVariable("PATH").Split('\n'));
*/
} // singleInstanceApplication method

void UnhandledExceptionMethod(object sender, Microsoft.VisualBasic.ApplicationServices.UnhandledExceptionEventArgs e) {
/*
Exception ex = (Exception) e.Exception;
if (Homer.LbcAsk.confirmDialog("Confirm", "Unexpected event!\n" + ex.Message + ".\nExit FileDir?", "N") == "Y") {
e.ExitApplication = true;
}
else {
e.ExitApplication = false;
}
*/

Exception ex = (Exception) e.Exception;
string sMessage = ex.Message;
sMessage += "\n\nStack trace:\n" + ex.StackTrace;
string[] aButtons = {"&Report a Problem", "Copy to Clipboard", "Exit FileDir"};
string sButton = Homer.LbcAsk.choose("Unexpected Event", sMessage, aButtons, 0);
  switch (sButton) {
case "&Report a Problem" :
// The message is put on the clipboard first, then the issues page opens, so
// the report can simply be pasted in.  This used to mail a legacy address that
// belonged to the original FileDir; the reborn FileDir lives on GitHub, where a
// report can be tracked and answered in public.
App.say("Message copied. Please add the steps that led to it.");
try {
Clipboard.SetText("FileDir " + BuildVersion.Version + "\n\n" + sMessage);
Process.Start("https://github.com/JamalMazrui/FileDir/issues/new");
}
catch {
}
break;
case "Copy to Clipboard" :
Clipboard.SetText(sMessage);
break;
case "Exit FileDir" :
e.ExitApplication = true;
return;
}
e.ExitApplication = false;
} // UnhandledExceptionMethod

protected override void OnCreateMainForm() {
App.frame = new Frame();
// The kit's standard dialogs (10 November 2026): FileDir's main window, speech, settings and recent folders.
Homer.LbcAsk.oMainForm = App.frame;
Homer.LbcAsk.fSay = delegate(object oText, bool bGlobal) { return App.say(oText, bGlobal); };
Homer.LbcAsk.fReadSetting = delegate(string sSection, string sKey) { return App.readValue(App.sIniFile, sSection, sKey, ""); };
Homer.LbcAsk.fWriteSetting = delegate(string sSection, string sKey, string sValue) { App.writeValue(App.sIniFile, sSection, sKey, sValue); };
Homer.LbcAsk.fRecentFolders = delegate() { return App.lsRecentDirs; };
Homer.LbcAsk.fMapDrive = NetworkDrive.mapDrive2Share;
this.MainForm = App.frame;
Homer.Util.setForegroundWindow((int) App.frame.Handle);
} // OnCreateMainForm method

protected override bool OnStartup(StartupEventArgs e) {
this.UnhandledException += UnhandledExceptionMethod;
Homer.Util.initJfw();
return true;
} // onStartUp method

protected override void OnStartupNextInstance(StartupNextInstanceEventArgs e) {
Homer.Util.activateTitle(App.frame.Text);
//Homer.Util.setForegroundWindow((int) App.frame.Handle);
Homer.Util.forceWindow(App.frame.TopLevelControl.Handle);
int iCount = e.CommandLine.Count;
if (iCount == 0) return;
string sPath = e.CommandLine[0];
if (sPath == null) return;
// A FILE HANDED OVER IS SHOWN IN ITS FOLDER (19 October 2026): DbDo's Show in FileDir passes the
// database it has open. An archive still opens as before; any other file opens its folder with the
// file selected.
else if (iCount == 1 && File.Exists(sPath) && !App.frame.testZip(sPath)) App.frame.showFileInFolder(sPath);
else if (iCount == 1 && App.itemExists(sPath)) App.frame.activate_Helper(sPath);
else Process.Start("Explorer.exe", Microsoft.VisualBasic.Interaction.Command());
} // onStartUpNextInstance method


} // singleInstanceApplication class

public static class App {
// Dotted-numeric version used by the Elevate Version command to compare with
// the latest release tag.
// The version number is NOT stored here.  It lives in exactly one place --
// AppVersion in FileDir_setup.iss -- and Build.cmd generates Version.cs
// from it at build time, defining BuildVersion.Version.  The program, the
// installer, and the release tag can therefore never disagree.
public const string VersionString = BuildVersion.Version;

public static string fetchLatestReleaseTag(string sOwnerRepo) {
// Return the tag of the latest GitHub release for "owner/repo", e.g. "v5.0.0".
// The public REST API is tried first (no credentials needed); on any failure
// the releases/latest page is fetched and its post-redirect address, which
// ends in the tag, is used instead. Returns "" if neither path yields a tag.
// Homer.Web supplies the User-Agent header and modern TLS that GitHub needs.
string sApiUrl = "https://api.github.com/repos/" + sOwnerRepo + "/releases/latest";
string sFinalUrl = "";
string sJson = Homer.Web.getPage(sApiUrl, out sFinalUrl);
if (sJson.Length > 0) {
Match matchTag = Regex.Match(sJson, "\"tag_name\"\\s*:\\s*\"([^\"]+)\"");
if (matchTag.Success) return matchTag.Groups[1].Value;
}
string sPageUrl = "https://github.com/" + sOwnerRepo + "/releases/latest";
Homer.Web.getPage(sPageUrl, out sFinalUrl);
string sRedirect = (sFinalUrl == null ? "" : sFinalUrl).TrimEnd('/');
int iSlash = sRedirect.LastIndexOf('/');
if (iSlash >= 0 && iSlash < sRedirect.Length - 1) {
string sTag = sRedirect.Substring(iSlash + 1);
if (!sTag.Equals("latest", StringComparison.OrdinalIgnoreCase)) return sTag;
}
return "";
} // fetchLatestReleaseTag method

public static int compareVersions(string sA, string sB) {
// Compare two dotted-numeric version strings, e.g. "5.0.1" versus "5.0.0".
// Returns a negative value if sA is older, zero if equal, positive if newer.
// Missing trailing parts count as zero (so "5.0" equals "5.0.0"); any part
// that is not an integer falls back to ordinal string comparison.
string[] asA = (sA == null ? "" : sA).Split('.');
string[] asB = (sB == null ? "" : sB).Split('.');
int iCount = Math.Max(asA.Length, asB.Length);
int iIndex, iValA, iValB;
for (iIndex = 0; iIndex < iCount; iIndex++) {
string sPartA = iIndex < asA.Length ? asA[iIndex].Trim() : "0";
string sPartB = iIndex < asB.Length ? asB[iIndex].Trim() : "0";
bool bNumA = int.TryParse(sPartA, out iValA);
bool bNumB = int.TryParse(sPartB, out iValB);
if (bNumA && bNumB) { if (iValA != iValB) return iValA - iValB; }
else { int iCmp = string.CompareOrdinal(sPartA, sPartB); if (iCmp != 0) return iCmp; }
}
return 0;
} // compareVersions method

// ONE KEY DESCRIBER, THE KIT'S (7 November 2026, both audits): FileDir kept a flag of its own, so the kit's router
// did not know the describer was on and keys it handles could act. The name stays so FileDir's code reads as before.
public static bool bKeyDescriber { get { return Homer.KeyMap.bKeyDescriber; } set { Homer.KeyMap.bKeyDescriber = value; } }
public static Dictionary<string, string> dDirectory = new Dictionary<string, string>();
public static Frame frame = null;
public static string sAppDir;

// THE HOMER LAYOUT. The program sits in exec; its settings are in configs, its
// sounds in data, its documents in help, and the screen reader scripts in
// scripts\jaws. The kit's Paths works these out from where the program is, so
// the same code runs from C:\FileDir\exec while developing and from
// C:\Program Files\FileDir\exec once installed.
public static string sShippedConfigs { get { return Homer.Paths.shippedConfigs(); } }
public static string sShippedData { get { return Homer.Paths.shippedData(); } }
public static string sShippedHelp { get { return Homer.Paths.shippedHelp(); } }
public static string sShippedJaws { get { return Path.Combine(Homer.Paths.shippedScripts(), "jaws"); } }
public static string sDataDir;
public static string sIniFile;
public static string sSpeechLog;
public static string sDefaultDir = "";
public static string sDefaultOrder = "";
public static string sDefaultFilter = "";
public static string sTextEditor = "EdSharp.exe";
public static string sWordProcessor = "WinWord.exe";
public static string sTempFile;
public static List<string> lsTempFile = new List<string>();
// THE HISTORY IS THE KIT'S WindowHistory (6 December 2026), so Back and Forward work alike in every Homer MDI app.
public static List<string> lsRecentDirs { get { return Homer.WindowHistory.lsVisits; } }

// WHERE THE HISTORY IS KEPT, and why it needed rebuilding.
//
// A visit used to be recorded in ONE place: the FolderWindow constructor. So a
// folder was remembered only when a new window was made for it. Going to a
// folder that already had a window -- which activate_Helper does, returning
// early after activating it -- recorded nothing at all, and neither did
// refreshing or any command that reused the window in place. The Quick folder
// on the Accent key is the everyday case: go there twice and the second visit
// left no trace.
//
// recordVisit is now called from the one place every arrival passes through, so
// it does not matter how a folder was reached.
// THE VISIT THAT FLASHED PAST (6 December 2026, Jamal: "if I pick a quick folder and then want to return to the folder
// previously, Alt+LeftArrow does not get me there"). Go to Quick Folder closes the current window, then opens Quick;
// in between, Windows brings another open window to the front for an instant, and that instant was recorded, so Back
// from Quick went to the window that had flashed past. The kit's WindowHistory now records a folder only once its
// window has stayed in front for a third of a second, and keeps the list, the place in it and the replay flag.
public static int iHistoryAt { get { return Homer.WindowHistory.iAt; } set { Homer.WindowHistory.iAt = value; } }
public static bool bReplaying { get { return Homer.WindowHistory.bReplaying; } set { Homer.WindowHistory.bReplaying = value; } }

public static void recordVisit(string sPath) {
// Add a folder to the history once it has stayed in front, unless this arrival IS the history moving.
if (sPath == null || sPath.Trim().Length == 0) return;
Homer.WindowHistory.visit(sPath);
} // recordVisit method

public static string[] recentDistinct() {
// The history for the Recent Folders list: newest first, each folder once.
//
// The history itself keeps every visit in order, because Back and Forward need
// that. A person picking from a list wants each place named once, most recent
// at the top, which is a different question about the same data.
List<string> lsSeen = new List<string>();
for (int i = lsRecentDirs.Count - 1; i >= 0; i--) {
string sPath = lsRecentDirs[i];
bool bHad = false;
foreach (string sOther in lsSeen) if (Homer.Util.stringEquiv(sOther, sPath)) bHad = true;
if (!bHad) lsSeen.Add(sPath);
}
return lsSeen.ToArray();
} // recentDistinct method
public static bool Recycle = true;
public static bool DirsBeforeFiles = true;
public static bool bZipOpener = true;
public static string sUserName = "";
public static string sPassword = "";
public static string sSenderAddress = "";
public static string sOutgoingServer = "";
public static string[] aTags = {};
static string sCopyTextValue = "";
public static string sCopyText {
get { return sCopyTextValue; }
set { sCopyTextValue = value; rememberInternal("Copy", value); }
} // sCopyText property
static string sMoveTextValue = "";
public static string sMoveText {
get { return sMoveTextValue; }
set { sMoveTextValue = value; rememberInternal("Move", value); }
} // sMoveText property
public static string sFilterText = "";
static string sEvaluateTextValue = "";
public static string sEvaluateText {
get { return sEvaluateTextValue; }
set { sEvaluateTextValue = value; rememberInternal("Evaluate", value); }
} // sEvaluateText property
static string sCalculateTextValue = "";
public static string sCalculateText {
get { return sCalculateTextValue; }
set { sCalculateTextValue = value; rememberInternal("Calculate", value); }
} // sCalculateText property
static int iCalculateItemValue = 0;
public static int iCalculateItem {
get { return iCalculateItemValue; }
set { iCalculateItemValue = value; rememberInternal("CalculateItem", value.ToString()); }
} // iCalculateItem property
static string sFileFindTextValue = "";
public static string sFileFindText {
get { return sFileFindTextValue; }
set { sFileFindTextValue = value; rememberInternal("FileFind", value); }
} // sFileFindText property
static string sFileFindFilterTextValue = "*.*";
public static string sFileFindFilterText {
get { return sFileFindFilterTextValue; }
set { sFileFindFilterTextValue = value; rememberInternal("FileFindFilter", value); }
} // sFileFindFilterText property
public static string sFileFindDir = "*.*";
public static string[] aFileFind = {};
public static int iFileFind = -1;
static string sGoToTextValue = "";
public static string sGoToText {
get { return sGoToTextValue; }
set { sGoToTextValue = value; rememberInternal("GoTo", value); }
} // sGoToText property
static string sJumpTextValue = "";
public static string sJumpText {
get { return sJumpTextValue; }
set { sJumpTextValue = value; rememberInternal("Jump", value); }
} // sJumpText property
static string sKeywordsTextValue = "";
public static string sKeywordsText {
get { return sKeywordsTextValue; }
set { sKeywordsTextValue = value; rememberInternal("Keywords", value); }
} // sKeywordsText property
static string sOpenTextValue = "";
public static string sOpenText {
get { return sOpenTextValue; }
set { sOpenTextValue = value; rememberInternal("Open", value); }
} // sOpenText property
public static string sOrderText = "";
public static string sRenameWildcardsText = "";
static string sRenameRegexTextValue = "";
public static string sRenameRegexText {
get { return sRenameRegexTextValue; }
set { sRenameRegexTextValue = value; rememberInternal("RenameRegex", value); }
} // sRenameRegexText property
static string sUnarchiveTextValue = "";
public static string sUnarchiveText {
get { return sUnarchiveTextValue; }
set { sUnarchiveTextValue = value; rememberInternal("Unarchive", value); }
} // sUnarchiveText property
public static string sUnarchivePassword = "";
static string sWebTextValue = "";
public static string sWebText {
get { return sWebTextValue; }
set { sWebTextValue = value; rememberInternal("Web", value); }
} // sWebText property
static string sZipTextValue = "";
public static string sZipText {
get { return sZipTextValue; }
set { sZipTextValue = value; rememberInternal("Zip", value); }
} // sZipText property
static string sZipListValue = "";
public static string sZipList {
get { return sZipListValue; }
set { sZipListValue = value; rememberInternal("ZipList", value); }
} // sZipList property
static string sVirtualFolderValue = "";
public static string sVirtualFolder {
get { return sVirtualFolderValue; }
set { sVirtualFolderValue = value; rememberInternal("VirtualFolder", value); }
} // sVirtualFolder property
static string sBatchMailValue = "";
public static string sBatchMail {
get { return sBatchMailValue; }
set { sBatchMailValue = value; rememberInternal("BatchMail", value); }
} // sBatchMail property
public static Stopwatch stopwatch = new Stopwatch();
//public static Timer timer = null;
public static System.Timers.Timer timer = null;
static string sTimerIntervalValue = "0";
public static string sTimerInterval {
get { return sTimerIntervalValue; }
set { sTimerIntervalValue = value; rememberInternal("TimerInterval", value); }
} // sTimerInterval property
static string sTimerStopValue = "0:00";
public static string sTimerStop {
get { return sTimerStopValue; }
set { sTimerStopValue = value; rememberInternal("TimerStop", value); }
} // sTimerStop property
public static DateTime dtTimerStart = DateTime.Now;
public static TimeSpan tsElapsed = new TimeSpan();

// ---- Speech adapter (Homer port) ----------------------------------
// Speech flows through Homer.Say.sayForced: JAWS and NVDA are addressed
// through their own interfaces, and otherwise a native UIA notification is
// raised, which Narrator and other compatible readers announce.  Exactly one
// announcement is produced per message.  FileDir's original gating is preserved
// unchanged: when extra speech is off the text is appended to the speech
// log instead of voiced; a non-global announcement is suppressed unless
// FileDir is the active window and ScrollLock is off. Homer.Say.attach is
// called once from the Frame constructor so the live region exists.
[DllImport("user32.dll", EntryPoint = "GetForegroundWindow")]
static extern IntPtr getForegroundWindow();

public static bool isAppActiveWindow() {
IntPtr h = getForegroundWindow();
foreach (Form frm in Application.OpenForms) if (frm.Handle == h) return true;
return false;
} // isAppActiveWindow method

public static bool say(object oText) {
return say(oText, false);
} // say method

public static bool say(object oText, bool bGlobal) {
// WHAT IS NOT SPOKEN IS STILL LOGGED (10 November 2026): no extra-speech switch, and the runtime log holds every
// message, spoken or not, with the reason; speech.log, which held only the unspoken ones, is retired.
if (!bGlobal) {
if (!isAppActiveWindow()) { Homer.Say.noteUnspoken(oText.ToString(), "FileDir is not the active window"); return false; }
if (Control.IsKeyLocked(Keys.Scroll)) { Homer.Say.noteUnspoken(oText.ToString(), "Scroll Lock is on"); return false; }
}

Homer.Say.sayForced(oText.ToString());
return true;
} // say method

// ---- Config layer (Homer port): FileDir.inix over classic .ini -----
// Mirrors EdSharp. Reads are .inix-first with .ini fallback; writes go to
// the .ini (the existing Win32 path) and also sync into FileDir.inix when
// that file exists, so an override never masks a value the app just
// changed. When no FileDir.inix is present, behavior is exactly as before
// (pure .ini), so existing settings are preserved. Only the main settings
// file (App.sIniFile) is layered; other .ini files (e.g. the hotkey map)
// pass straight through. Built on the portable Homer.InixCodec.
static List<Homer.InixCodec.Section> lsInixSections = null;
static bool bInixLoaded = false;

public static string getInixPath() {
if (string.IsNullOrEmpty(App.sIniFile)) return null;
if (App.sIniFile.ToLower().EndsWith(".ini")) return App.sIniFile.Substring(0, App.sIniFile.Length - 4) + ".inix";
return App.sIniFile + ".inix";
} // getInixPath method

static void ensureInixLoaded() {
if (bInixLoaded) return;
bInixLoaded = true;
try {
string sPath = getInixPath();
if (sPath != null && File.Exists(sPath)) lsInixSections = Homer.InixCodec.read(sPath);
}
catch { lsInixSections = null; }
} // ensureInixLoaded method

static bool inixTryGet(string sSection, string sKey, out string sValue) {
sValue = null;
ensureInixLoaded();
if (lsInixSections == null) return false;
foreach (Homer.InixCodec.Section sec in lsInixSections) {
if (!string.Equals(sec.Name, sSection, StringComparison.OrdinalIgnoreCase)) continue;
foreach (Homer.InixCodec.Pair pair in sec.Pairs) if (string.Equals(pair.Key, sKey, StringComparison.OrdinalIgnoreCase)) { sValue = pair.Value; return true; }
}
return false;
} // inixTryGet method


public static string readValue(string sFile, string sSection, string sKey, string sDefault) {
string sValue;
if (!string.IsNullOrEmpty(sFile) && string.Equals(sFile, App.sIniFile, StringComparison.OrdinalIgnoreCase)) {
// FileDir's settings come from FileDir.inix alone (10 November 2026); what it does not set is FileDir's default.
return inixTryGet(sSection, sKey, out sValue) ? sValue : sDefault;
}
return Homer.Util.readValue(sFile, sSection, sKey, sDefault);
} // readValue method

public static bool writeValue(string sFile, string sSection, string sKey, string sValue) {
// FileDir's own settings go to FileDir.inix alone (10 November 2026); any other file, such as a hotkey map, is
// written as before.
string sInix = (!string.IsNullOrEmpty(sFile) && string.Equals(sFile, App.sIniFile, StringComparison.OrdinalIgnoreCase)) ? getInixPath() : null;
if (sInix == null) return Homer.Util.writeValue(sFile, sSection, sKey, sValue);
bool bResult = false;
try { bResult = Homer.InixCodec.writeValue(sInix, sSection, sKey, sValue); }
catch (Exception ex) { Homer.Log.info("settings: " + sSection + " " + sKey + " not written to " + sInix + ": " + ex.Message); }
bInixLoaded = false; lsInixSections = null;
return bResult;
} // writeValue method

// ---- LbcVB replacement (Homer/BCL port) ----------------------------
// Replaces the former LbcVB.dll Visual Basic helper module. Link
// extraction AND file transfer (HTTP, HTTPS, FTP) now go through Homer.Web,
// shared with EdSharp and DbDo; the rest map onto
// the BCL: SoundPlayer/SystemSound for audio, SmtpClient for mail, DPAPI
// ProtectedData for the optional password store, and ComputerInfo for the
// system summary.
static System.Media.SoundPlayer soundPlayer = null;

// THE HOMER SEARCH SYNTAX (31 October 2026, kit 1.95.0). A name pattern -- File
// Find's filter, and the folder filter when Path List or Zip reads a tree -- is
// read by Homer.Search as a name: *.doc|*.rtf, !*.bak, report & 2026. Windows'
// own patterns took * and ? but not |, so the folder filter's own syntax made
// these commands fail. Empty, * and *.* mean every file, as they always have.
static bool allFiles(string sSpec) {
string s = (sSpec ?? "").Trim();
return s.Length == 0 || s == "*" || s == "*.*";
} // allFiles method

public static System.Collections.ObjectModel.ReadOnlyCollection<string> getFiles(string sDir, string sSpec) {
List<string> lsMatch = new List<string>();
List<List<Homer.Search.Term>> llPattern = Homer.Search.parse(sSpec);
bool bAll = allFiles(sSpec);
foreach (string sFile in Directory.GetFiles(sDir, "*", System.IO.SearchOption.AllDirectories)) {
if (bAll || Homer.Search.isMatch(Path.GetFileName(sFile), llPattern, true, false)) lsMatch.Add(sFile);
}
return new System.Collections.ObjectModel.ReadOnlyCollection<string>(lsMatch);
} // getFiles method

// findInFiles: the files whose names match sSpec and whose text matches sText,
// both in the Homer search syntax -- the text read as text, so red & blue finds
// a file holding both words anywhere.
public static System.Collections.ObjectModel.ReadOnlyCollection<string> findInFiles(string sDir, string sText, string sSpec) {
List<string> lsMatch = new List<string>();
List<List<Homer.Search.Term>> llText = Homer.Search.parse(sText);
foreach (string sFile in getFiles(sDir, sSpec)) {
try { if (Homer.Search.isMatch(File.ReadAllText(sFile), llText, false, false)) lsMatch.Add(sFile); }
catch {}
}
return new System.Collections.ObjectModel.ReadOnlyCollection<string>(lsMatch);
} // findInFiles method

public static string reloadJaws_Helper() {
// Ask a running JAWS to re-read its configurations.
//
// JAWS loads its compiled scripts once, at startup. Writing a newer .jsb into
// the settings folder changes nothing until JAWS looks again, which is exactly
// why the mpv scripts sat there correctly installed and compiled while JAWS
// went on reporting the default set.
//
// ReloadAllConfigs is Freedom Scientific's own answer, and their documentation
// describes this case: recompile a script and see the effect without
// restarting. It is a script function, so it has to be called from INSIDE
// JAWS -- freedomsci.jawsapi is the COM object that lets a program outside ask
// JAWS to run one. HomerView's installer does the same and records having once
// chased a fault for an hour against scripts that were still the previous
// build.
//
// LATE BINDING, through reflection, on purpose. A compile-time reference would
// tie FileDir to a type library that exists only where JAWS is installed, and
// FileDir has to run on machines with no JAWS at all. This way its absence is
// an ordinary failed lookup rather than a program that will not start.
//
// RunFunction reports that the call was SCHEDULED, not that it finished, so its
// answer is worth logging and worth nothing else. If a command afterwards
// behaves like an older build, restarting JAWS is still the certain cure.
try {
Type jawsType = Type.GetTypeFromProgID("freedomsci.jawsapi");
if (jawsType == null) return "JAWS is not running or not installed, so no reload was needed.";
object oJaws = Activator.CreateInstance(jawsType);
if (oJaws == null) return "JAWS could not be reached to ask for a reload.";
object oAnswer = jawsType.InvokeMember("RunFunction",
System.Reflection.BindingFlags.InvokeMethod, null, oJaws,
new object[] {"ReloadAllConfigs"});
try {
System.Runtime.InteropServices.Marshal.ReleaseComObject(oJaws);
}
catch (Exception) {
}
return "Asked JAWS to reload its configurations: scheduled = "
+ (oAnswer == null ? "unknown" : oAnswer.ToString())
+ ". No restart should be needed.";
}
catch (Exception ex) {
// Not a failure of the install: the scripts are on disk either way, and a
// restart of JAWS loads them.
return "JAWS could not be asked to reload (" + ex.Message
+ "). Restart JAWS to load the new scripts.";
}
} // reloadJaws_Helper method

public static string sizeFriendly(long lBytes) {
// A size a person can take in at once, for speech.
//
// WHY NOT A LIBRARY. Humanizer has a ByteSize humanizer and it is a fine
// library, but it says "1.15 GB": an abbreviation, two decimal places, and a
// NuGet package on a .NET Framework 4.8 build -- which is the Span trap that
// already cost this project a silent failure in 2htm. It also cannot say what
// is wanted here, so there is nothing to gain and a dependency to lose.
//
// WHAT IS WANTED, and why:
//
//   "k" for kilobytes, because a screen reader reads KB as two letters and
//     everyone knows what k means on a file size.
//   "megabytes" and "gigabytes" in full, because MB and GB read as letters too
//     and the words are short enough to say.
//   ONE decimal place at most, and only below ten. "9.4 megabytes" carries
//     information; "94.3 megabytes" is a number nobody holds on to. This is the
//     ordinary significant-figures habit, and it satisfies "no more than one
//     decimal place" without ever printing a pointless ".0".
//   The noun matches the count, so "1 byte" and "1 megabyte" are singular and
//     zero is said plainly as "0 bytes".
//
// Divided by 1024, matching what File Explorer shows for the same file, so the
// two never disagree in front of somebody.
if (lBytes < 0) return "unknown";
if (lBytes < 1024) return lBytes + (lBytes == 1 ? " byte" : " bytes");

string[] aSingular = {"k", "megabyte", "gigabyte", "terabyte", "petabyte"};
string[] aPlural = {"k", "megabytes", "gigabytes", "terabytes", "petabytes"};
double nValue = lBytes;
int iUnit = -1;
while (nValue >= 1024 && iUnit < aSingular.Length - 1) {
nValue /= 1024;
iUnit++;
}

// Below ten, one decimal place; at ten and above, none. A whole number is
// said as a whole number: "2 megabytes", never "2.0 megabytes".
if (nValue < 10) {
double nRounded = Math.Round(nValue, 1);
if (nRounded == Math.Floor(nRounded)) {
long lWhole = (long) nRounded;
return lWhole + " " + (lWhole == 1 ? aSingular[iUnit] : aPlural[iUnit]);
}
return nRounded.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)
+ " " + aPlural[iUnit];
}
long lRounded = (long) Math.Round(nValue);
return lRounded + " " + (lRounded == 1 ? aSingular[iUnit] : aPlural[iUnit]);
} // sizeFriendly method

static string formatBytesShort(double nBytes) {
string[] aUnit = {"bytes", "KB", "MB", "GB", "TB"};
int i = 0;
while (nBytes >= 1024 && i < aUnit.Length - 1) { nBytes /= 1024; i++; }
return string.Format("{0:0.##} {1}", nBytes, aUnit[i]);
} // formatBytesShort method

public static string yieldInOperatingSystem() {
Microsoft.VisualBasic.Devices.ComputerInfo computerInfo = new Microsoft.VisualBasic.Devices.ComputerInfo();
string s = "";
s += string.Format("Full Name = {0}", computerInfo.OSFullName) + "\r\n";
s += string.Format("Version = {0}", computerInfo.OSVersion) + "\r\n";
s += string.Format("User Interface Culture = {0}", computerInfo.InstalledUICulture) + "\r\n";
s += string.Format("Platform = {0}", computerInfo.OSPlatform) + "\r\n";
s += string.Format("Total physical memory = {0}", formatBytesShort(computerInfo.TotalPhysicalMemory)) + "\r\n";
s += string.Format("Available physical memory = {0}", formatBytesShort(computerInfo.AvailablePhysicalMemory)) + "\r\n";
s += string.Format("Total virtual memory = {0}", formatBytesShort(computerInfo.TotalVirtualMemory)) + "\r\n";
s += string.Format("Available virtual memory = {0}", formatBytesShort(computerInfo.AvailableVirtualMemory)) + "\r\n";
return s;
} // yieldInOperatingSystem method

public static void downloadFile(string sUrl, string sFile, string sUserName, string sPassword) {
// Homer.Web handles HTTP, HTTPS, and FTP with modern TLS and a real User-Agent.
// This replaces Microsoft.VisualBasic.Devices.Network, so no VB runtime is
// involved and EdSharp, FileDir, and DbDo all transfer files the same way.
if (!Homer.Web.downloadTo(sUrl, sFile, sUserName, sPassword)) throw new IOException("Download failed: " + sUrl);
} // downloadFile method

public static void uploadFile(string sFile, string sUrl, string sUserName, string sPassword) {
if (!Homer.Web.uploadFrom(sFile, sUrl, sUserName, sPassword)) throw new IOException("Upload failed: " + sUrl);
} // uploadFile method

public static void sendMail(string sUserName, string sPassword, string sSenderAddress, string sOutgoingServer, string sSubject, string sText, string sRecipient) {
System.Net.Mail.MailMessage mailMessage = new System.Net.Mail.MailMessage(sSenderAddress, sRecipient, sSubject, sText);
System.Net.Mail.SmtpClient smtpClient = new System.Net.Mail.SmtpClient(sOutgoingServer, 25);
smtpClient.EnableSsl = false;
smtpClient.Credentials = new System.Net.NetworkCredential(sUserName, sPassword);
smtpClient.Send(mailMessage);
} // sendMail method

public static List<string[]> getLinks(string sUrl) {
return Homer.Web.getLinks(sUrl);
} // getLinks method

public static void playWav(string sWav) {
if (soundPlayer == null) soundPlayer = new System.Media.SoundPlayer();
soundPlayer.SoundLocation = sWav;
soundPlayer.PlaySync();
} // playWav method

public static void stopWav() {
if (soundPlayer != null) soundPlayer.Stop();
} // stopWav method

public static void playSystemSound(System.Media.SystemSound sound) {
if (sound != null) sound.Play();
} // playSystemSound method

public static void encrypt2File(string sText, string sFile) {
byte[] aData = System.Text.Encoding.UTF8.GetBytes(sText);
byte[] aEncoded = System.Security.Cryptography.ProtectedData.Protect(aData, null, System.Security.Cryptography.DataProtectionScope.CurrentUser);
File.WriteAllBytes(sFile, aEncoded);
} // encrypt2File method

public static string file2Decrypt(string sFile) {
byte[] aEncoded = File.ReadAllBytes(sFile);
byte[] aData = System.Security.Cryptography.ProtectedData.Unprotect(aEncoded, null, System.Security.Cryptography.DataProtectionScope.CurrentUser);
return System.Text.Encoding.UTF8.GetString(aData);
} // file2Decrypt method

// Extended file properties via the Windows Shell, replacing the former
// GetProps.js JScript run through LbcJS. Late-bound COM through dynamic,
// fully guarded: any failure yields an empty string so the Type Extended
// command still shows its file-association details.
public static string getShellProperties(string sPath) {
string sReturn = "";
try {
Type tShell = Type.GetTypeFromProgID("Shell.Application");
if (tShell == null) return sReturn;
dynamic shell = Activator.CreateInstance(tShell);
dynamic folder = shell.NameSpace(Path.GetDirectoryName(sPath));
if (folder == null) return sReturn;
dynamic item = folder.ParseName(Path.GetFileName(sPath));
if (item == null) return sReturn;
for (int i = 0; i < 320; i++) {
string sHeader = folder.GetDetailsOf(null, i) as string;
string sValue = folder.GetDetailsOf(item, i) as string;
if (!string.IsNullOrEmpty(sHeader) && !string.IsNullOrEmpty(sValue)) sReturn += sHeader + " = " + sValue + "\r\n";
}
}
catch {}
return sReturn;
} // getShellProperties method

// Dynamic expression/script evaluator. Runs JScript .NET in a separate
// assembly (FileDirScript.dll, built from FileDir.js by jsc.exe) loaded by
// reflection, so FileDir.cs keeps no compile-time JScript dependency --
// the EdSharp / DbDo model. The active directory window (frm) and its data
// table (tbl) are exposed to scripts. Returns the script's last value as
// a string, "ERROR: ..." on fault, or an empty string when unavailable.
public static string runScript(string sCode, object frm, object tbl) {
try {
string sDll = Path.Combine(App.sAppDir, "FileDirScript.dll");
if (!File.Exists(sDll)) return "ERROR: FileDirScript.dll not found";
Assembly assembly = Assembly.LoadFrom(sDll);
Type tJs = assembly.GetType("FileDirScript.JS");
if (tJs == null) return "ERROR: FileDirScript.JS not found";
MethodInfo methodInfo = tJs.GetMethod("runScript", new Type[] {typeof(string), typeof(object), typeof(object)});
if (methodInfo == null) return "ERROR: runScript not found";
return (string) methodInfo.Invoke(null, new object[] {sCode, frm, tbl});
}
catch (Exception ex) { return "ERROR: " + ex.Message; }
} // runScript method

public static string getPortableExecutableKind() {
PortableExecutableKinds peKind  ;
ImageFileMachine machine  ;

// Module module = App.Shell.GetType().Module;
Module module = Assembly.GetExecutingAssembly().ManifestModule;
module.GetPEKind(out peKind, out machine);

if ((peKind & PortableExecutableKinds.ILOnly) != 0) // Assembly is platform independent.
{}
else { // assembly is platform dependent
switch (machine) {
case ImageFileMachine.I386: // i386, x86, IA-32, ... dependent.
break;
case ImageFileMachine.IA64: // IA-64 dependent.
break;
case ImageFileMachine.AMD64: // AMD-64, x64 dependent.
break;
} // switch
} // if

Dictionary<string, string> dFlags = new Dictionary<string, string>();
dFlags.Add("NotAPortableExecutableImage", "The file is not in portable executable (PE) file format.");
dFlags.Add("ILOnly", "The executable contains only Microsoft intermediate language (MSIL), and is therefore neutral with respect to 32-bit or 64-bit platforms.");
dFlags.Add("Required32Bit", "The executable can be run on a 32-bit platform, or in the 32-bit Windows on Windows (WOW) environment on a 64-bit platform.");
dFlags.Add("PE32Plus", "The executable requires a 64-bit platform.");
dFlags.Add("Unmanaged32Bit", "The executable contains pure unmanaged code.");
dFlags.Add("I386", "Targets a 32-bit Intel processor.");
dFlags.Add("IA64", "Targets a 64-bit Intel processor.");
dFlags.Add("AMD64", "Targets a 64-bit AMD processor.");
string sReturn = "";
string sPEKind = peKind.ToString();
string[] aPEKind = sPEKind.Split(',');
string sMachine = machine.ToString();
foreach (string s in aPEKind) {
sPEKind = s.Trim();
if (dFlags.ContainsKey(sPEKind)) sReturn += dFlags[sPEKind] + "\n\n";
else sReturn += sPEKind + "\n\n";
} // foreach

// Not useful info
// if (dFlags.ContainsKey(sMachine)) sReturn += dFlags[sMachine] + "\n\n";
// else sReturn += sMachine + "\n\n";
sReturn += "Running in " + (IntPtr.Size == 8 ? "64" : "32") + "-bit mode.";
// sReturn = sReturn.Replace("\nTargets a ", "\nRunning on a ");
// Dialog.Show("Portable Executable Kind", sReturn);
return sReturn;
} // getPortableExecutableKind method



public static void SetDrive(string sDir) {
string sDrive = sDir.Substring(0, 1).ToUpper();
string sOldDir;
if (App.dDirectory.TryGetValue(sDrive, out sOldDir)) sDir = sOldDir;
if (sDir.Length == 1) sDir += @":\";
App.SetDirectory(sDir);
}

public static string GetDirectory(string sDir) {
string sDrive = sDir.Substring(0, 1).ToUpper();
string sOldDir;
if (App.dDirectory.TryGetValue(sDrive, out sOldDir)) sDir = sOldDir;
return sDir;
}

public static void SetDirectory(string sDir) {
string sOldDir = Directory.GetCurrentDirectory();
string sOldDrive = sDir.Substring(0, 1).ToUpper();
if (App.dDirectory.ContainsKey(sOldDrive)) App.dDirectory.Remove(sOldDrive);
App.dDirectory.Add(sOldDrive, sOldDir);
Directory.SetCurrentDirectory(sDir);
}

public static bool killFile(string sFile) {
if (!File.Exists(sFile)) return true;

FileAttributes attr = File.GetAttributes(sFile);
File.SetAttributes(sFile, (attr | FileAttributes.ReadOnly) ^ FileAttributes.ReadOnly);
File.Delete(sFile);
return File.Exists(sFile);
} // killFile method

public static bool itemExists(string sPath) {
return (Directory.Exists(sPath) || File.Exists(sPath));
} // itemExists method

public static void deleteItem(string sPath, bool bRecycle) {
FileAttributes attr = File.GetAttributes(sPath);
FileAttributes flag = FileAttributes.ReadOnly;
File.SetAttributes(sPath, (attr | flag) ^ flag);
if (Directory.Exists(sPath)) deleteDirectory(sPath, bRecycle);
else if (File.Exists(sPath)) deleteFile(sPath, bRecycle);
} // deleteItem method

public static void deleteDirectory(string sPath, bool bRecycle) {
if (!Directory.Exists(sPath)) return;
if (bRecycle) FileSystem.DeleteDirectory(sPath, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin, UICancelOption.ThrowException);
//if (bRecycle) FileSystem.DeleteDirectory(sPath, UIOption.AllDialogs, RecycleOption.SendToRecycleBin, UICancelOption.ThrowException);
else FileSystem.DeleteDirectory(sPath, UIOption.OnlyErrorDialogs, RecycleOption.DeletePermanently, UICancelOption.ThrowException);
//else FileSystem.DeleteDirectory(sPath, UIOption.AllDialogs, RecycleOption.DeletePermanently, UICancelOption.ThrowException);
} // deleteDirectory method

public static void deleteFile(string sPath, bool bRecycle) {
if (!File.Exists(sPath)) return;
if (bRecycle) FileSystem.DeleteFile(sPath, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin, UICancelOption.ThrowException);
else FileSystem.DeleteFile(sPath, UIOption.OnlyErrorDialogs, RecycleOption.DeletePermanently, UICancelOption.ThrowException);
} // deleteFile method

// REPLACE SAFELY (8 October 2026, from an audit by another AI): each of these
// deleted the destination first and copied or moved second, so a copy that
// failed -- a full disk, a locked file, a dropped share, or Cancel -- lost the
// destination for nothing; and a destination that was the source itself was
// deleted before anything was copied. Now the same path is refused, and an
// existing destination is set aside, put back if the copy or move fails, and
// removed (to the Recycle Bin when that is the setting) only after it succeeds.
static string setAside(string sSource, string sTarget) {
if (string.Equals(Path.GetFullPath(sSource).TrimEnd('\\'), Path.GetFullPath(sTarget).TrimEnd('\\'), StringComparison.OrdinalIgnoreCase))
throw new IOException("The source and the destination are the same: " + sTarget);
if (!Directory.Exists(sTarget) && !File.Exists(sTarget)) return "";
// A RECOVERY NAME OF ITS OWN (14 October 2026, from an audit by another AI): the
// copy kept aside was always "<target>.FileDir-previous", and an existing one was
// deleted first, so a second failed replacement erased the first one's recovery
// copy. Each replacement now gets a recovery name that does not exist yet.
string sAside = Homer.Util.recoveryPath(sTarget);
if (Directory.Exists(sTarget)) Directory.Move(sTarget, sAside);
else File.Move(sTarget, sAside);
return sAside;
} // setAside method

static void settleAside(string sAside, string sTarget, bool bDone, bool bRecycle) {
settleAside(sAside, sTarget, bDone, bRecycle, false);
} // settleAside method

// A FAILED MOVE KEEPS WHAT IT MOVED (30 October 2026, from an audit by another AI).
// A move to another drive copies and deletes file by file, so when it fails part
// way the files already at the destination are gone from the source. Putting the
// earlier destination back used to delete what was there first, and those files
// with it. For a move, bKeepPartial is true: what the move left is set aside under
// a recovery name of its own and said, and nothing is deleted. A failed copy still
// clears its partial copy, since the source is whole.
static void settleAside(string sAside, string sTarget, bool bDone, bool bRecycle, bool bKeepPartial) {
if (sAside == "") return;
if (bDone) {
if (Directory.Exists(sAside)) App.deleteDirectory(sAside, bRecycle);
else App.deleteFile(sAside, bRecycle);
return;
}
// A FAILED RESTORE IS SAID (14 October 2026, from an audit by another AI): putting
// the earlier version back could fail silently, leaving the person unaware that it
// sat under another name. Now the log names both paths, and the person is told
// where the earlier version is kept.
string sPartial = "";
try {
if (bKeepPartial && (Directory.Exists(sTarget) || File.Exists(sTarget))) {
sPartial = Homer.Util.recoveryPath(sTarget);
if (Directory.Exists(sTarget)) Directory.Move(sTarget, sPartial);
else File.Move(sTarget, sPartial);
Homer.Log.warn("The move did not finish; what it had already moved is kept at " + sPartial);
App.say("The move did not finish. What it had already moved is kept at " + sPartial);
}
else if (Directory.Exists(sTarget)) Directory.Delete(sTarget, true);
else if (File.Exists(sTarget)) File.Delete(sTarget);
if (Directory.Exists(sAside)) Directory.Move(sAside, sTarget);
else File.Move(sAside, sTarget);
Homer.Log.info("The operation did not finish, so the earlier version was put back: " + sTarget);
} catch (Exception ex) {
Homer.Log.warn("The operation did not finish, and the earlier version could not be put back at " + sTarget + ": " + ex.Message + ". It is kept at " + sAside);
App.say("The earlier version could not be put back. It is kept at " + sAside);
}
} // settleAside method

public static void copyDirectory(string sSource, string sTarget, bool bRecycle) {
string sAside = setAside(sSource, sTarget);
bool bDone = false;
try {
FileSystem.CopyDirectory(sSource, sTarget, UIOption.AllDialogs, UICancelOption.ThrowException);
bDone = true;
} finally { settleAside(sAside, sTarget, bDone, bRecycle); }
} // copyDirectory method

public static void moveDirectory(string sSource, string sTarget, bool bRecycle) {
string sAside = setAside(sSource, sTarget);
bool bDone = false;
try {
FileSystem.MoveDirectory(sSource, sTarget, UIOption.AllDialogs, UICancelOption.ThrowException);
bDone = true;
} finally { settleAside(sAside, sTarget, bDone, bRecycle, true); }
} // moveDirectory method

public static void copyFile(string sSource, string sTarget, bool bRecycle) {
string sAside = setAside(sSource, sTarget);
bool bDone = false;
try {
FileSystem.CopyFile(sSource, sTarget, UIOption.AllDialogs, UICancelOption.ThrowException);
bDone = true;
} finally { settleAside(sAside, sTarget, bDone, bRecycle); }
} // copyFile method

public static void moveFile(string sSource, string sTarget, bool bRecycle) {
string sAside = setAside(sSource, sTarget);
bool bDone = false;
try {
FileSystem.MoveFile(sSource, sTarget, UIOption.AllDialogs, UICancelOption.ThrowException);
bDone = true;
} finally { settleAside(sAside, sTarget, bDone, bRecycle, true); }
} // moveFile method

// The find and filter prompts in every Lbc dialog keep a short history of what
// was typed. Lbc does not decide where that lives; this does, in the same file
// as everything else FileDir remembers, one line per prompt.
public static void wireListHistory() {
Homer.LbcDialog.historyRead = delegate(string sKey) {
List<string> lsPast = new List<string>();
string sLine = App.readValue(App.sIniFile, "History", sKey, "");
if (sLine.Length == 0) return lsPast;
foreach (string sPart in sLine.Split('\t')) if (sPart.Length > 0) lsPast.Add(sPart);
return lsPast;
};
Homer.LbcDialog.historyWrite = delegate(string sKey, List<string> lsValues) {
// Tab separated, because a tab is the one character a person will not type
// into a find box and so cannot break the line.
App.writeValue(App.sIniFile, "History", sKey, string.Join("\t", lsValues.ToArray()));
};
} // wireListHistory method

public static void readIni() {
// Reading is not answering: nothing read from the file is written back to it.
bLoadingIni = true;
try {
App.Recycle = App.readValue(App.sIniFile, "Settings", "RecycleWithDelete", (App.Recycle ? "y" : "n")).Trim().ToLower() == "n" ? false : true;
App.DirsBeforeFiles = App.readValue(App.sIniFile, "Settings", "DirsBeforeFiles", (App.DirsBeforeFiles ? "y" : "n")).Trim().ToLower() == "n" ? false : true;
App.bZipOpener = App.readValue(App.sIniFile, "Settings", "ZipOpener", (App.bZipOpener ? "y" : "n")).Trim().ToLower() == "n" ? false : true;
App.sTextEditor = App.readValue(App.sIniFile, "Settings", "TextEditor", App.sTextEditor);
App.sWordProcessor = App.readValue(App.sIniFile, "Settings", "WordProcessor", App.sWordProcessor);
App.sUserName = App.readValue(App.sIniFile, "Settings", "UserName", App.sUserName);
App.sPassword = App.readValue(App.sIniFile, "Settings", "Password", App.sPassword);
App.sUnarchivePassword = App.readValue(App.sIniFile, "Settings", "UnarchivePassword", App.sUnarchivePassword);
App.sSenderAddress = App.readValue(App.sIniFile, "Settings", "SenderAddress", App.sSenderAddress);
App.sOutgoingServer = App.readValue(App.sIniFile, "Settings", "OutgoingServer", App.sOutgoingServer);
// if (File.Exists(Path.Combine(App.sDataDir, "p.bin"))) App.sPassword = App.file2Decrypt(Path.Combine(App.sDataDir, "p.bin"));
// if (File.Exists(Path.Combine(App.sDataDir, "u.bin"))) App.sUnarchivePassword = App.file2Decrypt(Path.Combine(App.sDataDir, "u.bin"));
App.sDefaultDir = App.readValue(App.sIniFile, "Internal", "DefaultDir", App.sDefaultDir);
App.sDefaultOrder = App.readValue(App.sIniFile, "Internal", "DefaultOrder", App.sDefaultOrder);
App.sDefaultFilter = App.readValue(App.sIniFile, "Internal", "DefaultFilter", App.sDefaultFilter);
App.sCopyText = App.readValue(App.sIniFile, "Internal", "Copy", App.sCopyText);
App.sEvaluateText = App.readValue(App.sIniFile, "Internal", "Evaluate", App.sEvaluateText);
App.sCalculateText = App.readValue(App.sIniFile, "Internal", "Calculate", App.sCalculateText);
App.iCalculateItem = Int32.Parse(App.readValue(App.sIniFile, "Internal", "CalculateItem", App.iCalculateItem.ToString()));
App.sFileFindText = App.readValue(App.sIniFile, "Internal", "FileFind", App.sFileFindText);
App.sFileFindFilterText = App.readValue(App.sIniFile, "Internal", "FileFindFilter", App.sFileFindFilterText);
App.sGoToText = App.readValue(App.sIniFile, "Internal", "GoTo", App.sGoToText);
App.sJumpText = App.readValue(App.sIniFile, "Internal", "Jump", App.sJumpText);
App.sKeywordsText = App.readValue(App.sIniFile, "Internal", "Keywords", App.sKeywordsText);
App.sMoveText = App.readValue(App.sIniFile, "Internal", "Move", App.sMoveText);
App.sOpenText = App.readValue(App.sIniFile, "Internal", "Open", App.sOpenText);
App.sRenameWildcardsText = App.readValue(App.sIniFile, "Internal", "RenameWildcards", App.sRenameWildcardsText);
App.sRenameRegexText = App.readValue(App.sIniFile, "Internal", "RenameRegex", App.sRenameRegexText);
App.sUnarchiveText = App.readValue(App.sIniFile, "Internal", "Unarchive", App.sUnarchiveText);
App.sWebText = App.readValue(App.sIniFile, "Internal", "Web", App.sWebText);
App.sZipText = App.readValue(App.sIniFile, "Internal", "Zip", App.sZipText);
App.sZipList = App.readValue(App.sIniFile, "Internal", "ZipList", App.sZipList);
App.sVirtualFolder = App.readValue(App.sIniFile, "Internal", "VirtualFolder", App.sVirtualFolder);
App.sBatchMail = App.readValue(App.sIniFile, "Internal", "BatchMail", App.sBatchMail);
App.sTimerInterval = App.readValue(App.sIniFile, "Internal", "TimerInterval", App.sTimerInterval);
App.sTimerStop = App.readValue(App.sIniFile, "Internal", "TimerStop", App.sTimerStop);
}
finally { bLoadingIni = false; }
} // readIni method

// REMEMBERED THE MOMENT IT IS ANSWERED, not when the program closes.
//
// Everything a command asks for -- the folder to copy to, the name of a play
// list, the address to fetch -- used to be held in memory and written to
// FileDir.ini on the way out. That is fine until a session ends any other way:
// a crash, a hang, a power cut, or a program killed because a dialog would not
// close. Then the answers a person gave that day are gone, and the next session
// starts with the defaults, which is exactly what it feels like when it
// happens.
//
// Each of these values is now a property whose setter writes it. Nothing at any
// call site changed: an assignment that used to reach only memory now reaches
// the disk as well, once, the moment the person answers.
static bool bLoadingIni = false;

static void rememberInternal(string sKey, string sValue) {
if (bLoadingIni) return;
if (string.IsNullOrEmpty(sIniFile)) return;
try { App.writeValue(sIniFile, "Internal", sKey, sValue == null ? "" : sValue); }
catch (Exception) { }
} // rememberInternal method

public static void writeIni() {
App.writeValue(App.sIniFile, "Settings", "RecycleWithDelete", (App.Recycle ? "y" : "n"));
App.writeValue(App.sIniFile, "Settings", "DirsBeforeFiles", (App.DirsBeforeFiles ? "y" : "n"));
App.writeValue(App.sIniFile, "Settings", "ZipOpener", (App.bZipOpener ? "y" : "n"));
App.writeValue(App.sIniFile, "Settings", "TextEditor", App.sTextEditor);
App.writeValue(App.sIniFile, "Settings", "WordProcessor", App.sWordProcessor);
App.writeValue(App.sIniFile, "Settings", "UserName", App.sUserName);
App.writeValue(App.sIniFile, "Settings", "Password", App.sPassword);
App.writeValue(App.sIniFile, "Settings", "UnarchivePassword", App.sUnarchivePassword);
// App.encrypt2File(App.sPassword, Path.Combine(App.sDataDir, "p.bin"));
App.writeValue(App.sIniFile, "Settings", "SenderAddress", App.sSenderAddress);
App.writeValue(App.sIniFile, "Settings", "OutgoingServer", App.sOutgoingServer);
// App.encrypt2File(App.sUnarchivePassword, Path.Combine(App.sDataDir, "u.bin"));
App.writeValue(App.sIniFile, "Internal", "DefaultDir", App.sDefaultDir);
App.writeValue(App.sIniFile, "Internal", "DefaultOrder", App.sDefaultOrder);
App.writeValue(App.sIniFile, "Internal", "DefaultFilter", App.sDefaultFilter);
App.writeValue(App.sIniFile, "Internal", "Copy", App.sCopyText);
App.writeValue(App.sIniFile, "Internal", "Evaluate", App.sEvaluateText);
App.writeValue(App.sIniFile, "Internal", "Calculate", App.sCalculateText);
App.writeValue(App.sIniFile, "Internal", "CalculateItem", App.iCalculateItem.ToString());
App.writeValue(App.sIniFile, "Internal", "FileFind", App.sFileFindText);
App.writeValue(App.sIniFile, "Internal", "FileFindFilter", App.sFileFindFilterText);
App.writeValue(App.sIniFile, "Internal", "GoTo", App.sGoToText);
App.writeValue(App.sIniFile, "Internal", "Jump", App.sJumpText);
App.writeValue(App.sIniFile, "Internal", "Keywords", App.sKeywordsText);
App.writeValue(App.sIniFile, "Internal", "Move", App.sMoveText);
App.writeValue(App.sIniFile, "Internal", "Open", App.sOpenText);
App.writeValue(App.sIniFile, "Internal", "RenameRegex", App.sRenameRegexText);
App.writeValue(App.sIniFile, "Internal", "Unarchive", App.sUnarchiveText);
App.writeValue(App.sIniFile, "Internal", "Web", App.sWebText);
App.writeValue(App.sIniFile, "Internal", "Zip", App.sZipText);
App.writeValue(App.sIniFile, "Internal", "ZipList", App.sZipList);
App.writeValue(App.sIniFile, "Internal", "VirtualFolder", App.sVirtualFolder);
App.writeValue(App.sIniFile, "Internal", "BatchMail", App.sBatchMail);
App.writeValue(App.sIniFile, "Internal", "TimerInterval", App.sTimerInterval);
App.writeValue(App.sIniFile, "Internal", "TimerStop", App.sTimerStop);
} // writeIni method

[STAThread]
static void Main(string[] args) {
string sApp = System.Reflection.Assembly.GetExecutingAssembly().Location;
sAppDir = Path.GetDirectoryName(sApp);

// The session log, in the Homer Tools convention: one file per run at
// %LOCALAPPDATA%\FileDir\logs\FileDir_<timestamp>.log, beside the setup log the
// installer writes.  It opens with the version and the environment, and every
// outside program FileDir runs adds a line with its exit code, so a conversion
// that failed can be diagnosed rather than guessed at.  The newest thirty are
// kept.  Copy Log, Control+F12, puts the path on the clipboard.
//
// This is started before anything else can fail, and starting it can never fail
// the program: a read-only profile simply means no log.
Homer.Paths.start("FileDir");
Homer.Log.start("FileDir");
Homer.Log.keyValue("Version", BuildVersion.Version);
Homer.Log.keyValue("Program", sApp);
Homer.Log.keyValue("Arguments", string.Join(" ", args));

// F11 OFFERS THE NEWER VERSION. Elevate asks GitHub what the latest release is
// and Lbc's Help box offers to fetch and run the installer, so a person updates
// without visiting a web page.
Homer.Elevate.configure("JamalMazrui", "FileDir", BuildVersion.Version);

// --install-jaws-settings: copy this app's JAWS script family into every
// installed version of JAWS and compile it there, then exit.  The installer's
// Finish page runs this, and the Help menu can run it again later.  The work is
// done by the shared Homer.JawsSettingsInstaller, the same code DbDo and EdSharp
// use -- replacing the separate FileDir_Scripts_setup.exe that used to ship.
bool bQuietJaws = false;
foreach (string sArg in args) if (String.Compare(sArg, "--quiet", true) == 0) bQuietJaws = true;
foreach (string sArg in args) {
if (String.Compare(sArg, "--install-jaws-settings", true) != 0) continue;
int iCopied = 0;
int iCompiled = 0;
string sMessage = Homer.JawsSettingsInstaller.install("FileDir", App.sShippedJaws, new string[] {"FileDir.jsd", "FileDir.jcf", "Homer.jsh", "Homer.jsd", "MSAA.jsh"}, new string[] {"Homer"}, out iCopied, out iCompiled);

// The mpv scripts go in beside them, by the same route.
//
// JAWS matches a script file to the running program by name, so mpv.jss loads
// itself whenever mpv.exe is in front, with nothing to configure. mpv is
// entirely keyboard driven and has no menus, so without this its commands are
// invisible: there is nothing to explore and nothing to read.
//
// Installed whether or not mpv is on the machine yet. The files are harmless
// where there is no mpv, and installing them now means the player works
// properly the day somebody marks that box, rather than needing the FileDir
// installer run a second time.
int iMpvCopied = 0;
int iMpvCompiled = 0;
try {
string sMpvSaid = Homer.JawsSettingsInstaller.install("mpv", App.sShippedJaws,
// mpv.jcf goes with them. Every application in the JAWS settings folder whose
// scripts work has a configuration file beside them; mpv had scripts, a key
// map and a compiled .jsb and no .jcf, and JAWS reported the application as
// mpv.exe while loading the default settings.
new string[] {"mpv.jsd", "mpv.jcf"}, new string[0], out iMpvCopied, out iMpvCompiled);
iCopied += iMpvCopied;
iCompiled += iMpvCompiled;
// SAID SEPARATELY, and this is the point of the change.
//
// Both sets were added into one tally, so the log read "99 copied, 27
// compiled" and listed nine FOLDERS -- and there was no way to tell from it
// whether a single mpv file had been written or compiled. When JAWS then
// reported the default scripts, the log could not say whether the scripts were
// missing, uncompiled, or present and simply not being matched to the player.
// Three quite different faults, and no way to choose between them.
//
// A count of zero here is the answer to the first two on its own.
Homer.Log.info("mpv scripts: " + iMpvCopied + " copied, " + iMpvCompiled + " compiled.");
if (sMpvSaid != null && sMpvSaid.Trim().Length > 0)
Homer.Log.info("  " + sMpvSaid.Replace("\r\n", " | "));
// And where they went, so their presence can be checked without guessing at
// the folder.
foreach (string sFile in new string[] {"mpv.jss", "mpv.jkm", "mpv.jsb", "mpv.jsd", "mpv.jcf"}) {
string sSettings = Path.Combine(
Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
Path.Combine("Freedom Scientific", "JAWS"));
if (!Directory.Exists(sSettings)) continue;
try {
// System.IO.SearchOption written out in full: Microsoft.VisualBasic.FileIO
// declares a SearchOption of its own, and both are in scope here, so the bare
// name is ambiguous and the compiler refuses it.
foreach (string sFound in Directory.GetFiles(sSettings, sFile, System.IO.SearchOption.AllDirectories))
Homer.Log.info("  " + sFound);
}
catch (Exception) {
}
}
}
catch (Exception ex) {
// A failure here must not cost the FileDir scripts, which are the point of
// the command.
Homer.Log.info("The mpv scripts were not installed: " + ex.Message);
}

// AND ASK JAWS TO RELOAD, SO NOBODY HAS TO RESTART IT.
//
// JAWS loads its compiled scripts once, at startup. Writing a newer .jsb into
// the settings folder changes nothing until JAWS looks again, which is why the
// mpv scripts sat there correctly installed and compiled while JAWS went on
// reporting the default set. HomerView's installer records the same lesson and
// the same cure, having once chased a fault for an hour against scripts that
// were still the previous build.
Homer.Log.info(App.reloadJaws_Helper());
// The detail always goes to the log.  It is worth having -- which folders in
// which JAWS versions received which files -- and it is worth having later
// rather than in front of somebody who is installing a file manager.
Homer.Log.info("JAWS settings: " + iCopied + " copied, " + iCompiled + " compiled.");
foreach (string sLine in sMessage.Replace("\r\n", "\n").Split('\n'))
if (sLine.Trim().Length > 0) Homer.Log.info("  " + sLine.Trim());
// The box appears only when a person asked for this from the Help menu.  The
// installer passes --quiet, because a wall of "JAWS 2024 / enu: jkm jss jsb"
// lines is a report to nobody: it interrupts an installation to say that the
// thing the person marked has happened, which the Results box says at the end
// anyway, in one line, along with everything else.
if (!bQuietJaws && sMessage.Length > 0) Homer.LbcMessage.show(sMessage, "FileDir - JAWS Settings");
return;
}

// --uninstall-jaws-settings: remove exactly the files a previous install
// placed in the JAWS settings folders, tracked in the per-app log, then
// exit. The uninstaller runs this hidden, so no dialog is shown; silence
// is the correct behavior there.
foreach (string sArg in args) {
if (String.Compare(sArg, "--uninstall-jaws-settings", true) != 0) continue;
int iDeleted = 0;
Homer.JawsSettingsInstaller.uninstall("FileDir", out iDeleted);
return;
}

sAppDir = Homer.Util.getShortPath(sAppDir);
string sRoot = Path.GetFileNameWithoutExtension(sApp);
string sName = sRoot + ".ini";
sDataDir = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
sDataDir = Path.Combine(sDataDir, sRoot);
if (!Directory.Exists(sDataDir)) Directory.CreateDirectory(sDataDir);
sDataDir = Homer.Util.getShortPath(sDataDir);
string sQuickDir = Path.Combine(sDataDir, "Quick");
if (!Directory.Exists(sQuickDir)) Directory.CreateDirectory(sQuickDir);
sIniFile = Path.Combine(sDataDir, sName);
// .INIX, NOT .INI (10 November 2026). Homer apps keep settings in .inix, and FileDir.ini is retired: what it holds
// that FileDir.inix does not -- read as Windows wrote it, in the system's code page -- is added to the .inix, never
// over a value already there, and the old file is renamed FileDir.ini.migrated, not deleted. FileDir reads and
// writes only the .inix from then on.
try {
string sInix = getInixPath();
if (sInix != null && File.Exists(sIniFile)) {
int iAdded = 0;
List<Homer.InixCodec.Section> lsOld = Homer.InixCodec.parseLines(File.ReadAllText(sIniFile, System.Text.Encoding.Default).Replace("\r\n", "\n").Split('\n'));
foreach (Homer.InixCodec.Section sec in lsOld) {
foreach (Homer.InixCodec.Pair pair in sec.Pairs) {
if (string.IsNullOrEmpty(pair.Value)) continue;
if (File.Exists(sInix) && Homer.InixCodec.readValue(sInix, sec.Name, pair.Key, null) != null) continue;
if (Homer.InixCodec.writeValue(sInix, sec.Name, pair.Key, pair.Value)) iAdded++;
}
}
string sRetired = sIniFile + ".migrated";
if (File.Exists(sRetired)) sRetired = sIniFile + "." + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".migrated";
File.Move(sIniFile, sRetired);
Homer.Log.info("settings: " + iAdded + " value(s) added to " + sInix + " from " + sIniFile + ", which is now " + sRetired);
}
}
catch (Exception ex) { Homer.Log.info("settings: " + sIniFile + " could not be retired: " + ex.Message); }
App.readIni();
App.wireListHistory();
// sTempFile = Path.Combine(sDataDir, "FileDir.tmp");
sTempFile = Path.Combine(Homer.Util.getShortPath(sDataDir), "FileDir.tmp");
sSpeechLog = Path.Combine(sDataDir, "speech.log");
if (File.Exists(sSpeechLog)) File.Delete(sSpeechLog);

try {
//Application.EnableVisualStyles();
Application.SetCompatibleTextRenderingDefault(true);

// THE KEYS AS DECLARED (15 November 2026, the keyboard audit's Phase 1): "FileDir.exe /exportkeys <file>" builds the
// main window without showing it, declares its keys and writes them all with the kit's KeyMap, then ends. It runs
// before the single instance, so a FileDir already open is never handed the request. The kit's check compares the
// file with configs\Hotkeys.inix, so a key shown is a key that runs.
if (Homer.KeyMap.exportKeysPath() != "") {
App.frame = new Frame();
App.frame.declareKeys();
Homer.KeyMap.exportAndExit("FileDir");
}
singleInstanceApplication application = new singleInstanceApplication();
application.Run(args);

App.sDefaultDir = Directory.GetCurrentDirectory();
if (App.lsRecentDirs.Count > 1){
string s = App.lsRecentDirs[App.lsRecentDirs.Count - 1];
if (App.itemExists(s)) App.sDefaultDir = s;
}
App.sDefaultOrder = App.sOrderText;
App.sDefaultFilter = App.sFilterText;
App.writeIni();
foreach (string sPath in lsTempFile) {
if (File.Exists(sPath)) {
try {
File.Delete(sPath);
}
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
}
}
}
} // try
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
} // catch
//GC.KeepAlive(timer);
} // Main method

public static long DirSize(DirectoryInfo d) {
long Size = 0;
// Add file sizes.
FileInfo[] fis = d.GetFiles();
foreach (FileInfo fi in fis)
{
Size += fi.Length;
}
// Add subdirectory sizes.
DirectoryInfo[] dis = d.GetDirectories();
foreach (DirectoryInfo di in dis)
{
Size += DirSize(di);
}
return(Size);
}

} // App class

public class Frame : Form {
public string LastDescription = "";
public Dictionary<string, string> hashOrder = new Dictionary<string, string>();
public int iMdiChild;
public MenuStrip menuMain;
public HomerToolStripMenuItem menuFile;
public HomerToolStripMenuItem menuFileRefreshFolder;
public HomerToolStripMenuItem menuFileNewViewCopy;
public HomerToolStripMenuItem menuFileNewItemCopy;
public HomerToolStripMenuItem menuFileNewFolder;
public HomerToolStripMenuItem menuFileOpenFolder;
public HomerToolStripMenuItem menuFileGoToFolder;
public HomerToolStripMenuItem menuFileOpenSpecialFolder;
public HomerToolStripMenuItem menuFileGoToSpecialFolder;
public HomerToolStripMenuItem menuFileOpenDrive;
public HomerToolStripMenuItem menuFileGoToDrive;
public HomerToolStripMenuItem menuFileOpenVirtualFolder;
public HomerToolStripMenuItem menuFileGoToVirtualFolder;
public HomerToolStripMenuItem menuFileOpenParentFolder;
public HomerToolStripMenuItem menuFileGoToParentFolder;
public HomerToolStripMenuItem menuFileComeUpLevel;
public HomerToolStripMenuItem menuFileOpenRootFolder;
public HomerToolStripMenuItem menuFileGoToRootFolder;
public HomerToolStripMenuItem menuFileOpenQuickFolder;
public HomerToolStripMenuItem menuFileGoToQuickFolder;
public HomerToolStripMenuItem menuFileQuickShortcut;
public HomerToolStripMenuItem menuFileQuickURL;
public HomerToolStripMenuItem menuFileFind;
public HomerToolStripMenuItem menuFileProperties;
public HomerToolStripMenuItem menuFileOpenItem;
public HomerToolStripMenuItem menuFileGoToItem;
public HomerToolStripMenuItem menuFilePrintTagged;
public HomerToolStripMenuItem menuFileRecentFolders;
public HomerToolStripMenuItem menuFileGoBack;
public HomerToolStripMenuItem menuFileGoForward;
public HomerToolStripMenuItem menuFileWindowToggle;
public HomerToolStripMenuItem menuFileCurrentWindows;
public HomerToolStripMenuItem menuFileNextWindow;
public HomerToolStripMenuItem menuFilePreviousWindow;
public HomerToolStripMenuItem menuFileClose;
public HomerToolStripMenuItem menuFileCloseAllButCurrent;
public HomerToolStripMenuItem menuFileExit;
public HomerToolStripMenuItem menuFileRestartWindows;

public HomerToolStripMenuItem menuEdit;
public HomerToolStripMenuItem menuEditTagAndNext;
public HomerToolStripMenuItem menuEditUntagAndNext;
public HomerToolStripMenuItem menuEditTagAndPrevious;
public HomerToolStripMenuItem menuEditUntagAndPrevious;
public HomerToolStripMenuItem menuEditTagToBottom;
public HomerToolStripMenuItem menuEditUntagToBottom;
public HomerToolStripMenuItem menuEditTagToTop;
public HomerToolStripMenuItem menuEditUntagToTop;
public HomerToolStripMenuItem menuEditTag;
public HomerToolStripMenuItem menuEditUntag;
public HomerToolStripMenuItem menuEditToggleTag;
public HomerToolStripMenuItem menuEditTagAll;
public HomerToolStripMenuItem menuEditUntagAll;
public HomerToolStripMenuItem menuEditTagAllFiles;
public HomerToolStripMenuItem menuEditTagDuplicateFiles;
public HomerToolStripMenuItem menuEditTagSimilarFiles;
public HomerToolStripMenuItem menuEditTagNamelessFiles;
public HomerToolStripMenuItem menuEditReorderNames;
public HomerToolStripMenuItem menuEditFindDuplicates;
public HomerToolStripMenuItem menuEditTagWithRegularExpression;
public HomerToolStripMenuItem menuEditUntagAllButCurrent;
public HomerToolStripMenuItem menuEditStartTagOrUntag;
public HomerToolStripMenuItem menuEditCompleteTag;
public HomerToolStripMenuItem menuEditCompleteUntag;
public HomerToolStripMenuItem menuEditInvertTagged;
public HomerToolStripMenuItem menuEditSaveTags;
public HomerToolStripMenuItem menuEditRestoreTags;
public HomerToolStripMenuItem menuEditCopyToClipboardTagged;
public HomerToolStripMenuItem menuEditCopyAppendToClipboardTagged;
public HomerToolStripMenuItem menuEditCutToClipboardTagged;
//public HomerToolStripMenuItem menuEditCopyPathTagged;
public HomerToolStripMenuItem menuEditCopyNameTagged;
public HomerToolStripMenuItem menuEditPathList;
public HomerToolStripMenuItem menuEditCopyTagged;
public HomerToolStripMenuItem menuEditMoveTagged;
public HomerToolStripMenuItem menuEditDeleteAndRecycleTagged;
public HomerToolStripMenuItem menuEditDeleteTagged;
public HomerToolStripMenuItem menuEditDeleteTaggedWithoutRecycle;
public HomerToolStripMenuItem menuEditDeleteFileNow;
public HomerToolStripMenuItem menuEditDeleteFileNowWithoutRecycle;
public HomerToolStripMenuItem menuEditRename;
public HomerToolStripMenuItem menuEditRenameWithWildcards;
public HomerToolStripMenuItem menuEditRenameWithRegex;
public HomerToolStripMenuItem menuEditRenameToTitle;
public HomerToolStripMenuItem menuEditPasteFromClipboard;
public HomerToolStripMenuItem menuEditPasteCopy;
public HomerToolStripMenuItem menuEditPasteMove;
public HomerToolStripMenuItem menuEditStampTagged;
public HomerToolStripMenuItem menuEditHideTagged;
public HomerToolStripMenuItem menuEditShowTagged;
public HomerToolStripMenuItem menuEditReadOnlyTagged;
public HomerToolStripMenuItem menuEditReadWriteTagged;
public HomerToolStripMenuItem menuEditSystemTagged;
public HomerToolStripMenuItem menuEditGeneralTagged;
public HomerToolStripMenuItem menuEditPathToClipboard;
public HomerToolStripMenuItem menuEditShortPathToClipboard;
public HomerToolStripMenuItem menuEditFullFolderToClipboard;
public HomerToolStripMenuItem menuEditClearClipboard;
public HomerToolStripMenuItem menuEditExportClipboardToFile;
public HomerToolStripMenuItem menuEditAppendClipboard;

public HomerToolStripMenuItem menuNavigate;
public HomerToolStripMenuItem menuNavigateJump;
public HomerToolStripMenuItem menuNavigateReverseJump;
public HomerToolStripMenuItem menuNavigateJumpAgain;
public HomerToolStripMenuItem menuNavigateKeywords;
public HomerToolStripMenuItem menuNavigateKeywordsAgain;
public HomerToolStripMenuItem menuNavigateKeywordsBack;
public HomerToolStripMenuItem menuNavigateSearchAgain;
public HomerToolStripMenuItem menuNavigateNextPart;
public HomerToolStripMenuItem menuNavigatePreviousPart;
public HomerToolStripMenuItem menuNavigateNextSiblingFolder;
public HomerToolStripMenuItem menuNavigatePreviousSiblingFolder;
public HomerToolStripMenuItem menuNavigateNextVisitedFolder;
public HomerToolStripMenuItem menuNavigatePreviousVisitedFolder;
public HomerToolStripMenuItem menuNavigateSearchBack;
public HomerToolStripMenuItem menuNavigateSetFilter;
public HomerToolStripMenuItem menuNavigateClearFilter;
public HomerToolStripMenuItem menuNavigateBeginningFile;
public HomerToolStripMenuItem menuNavigateBeginningTagged;
public HomerToolStripMenuItem menuNavigateEndTagged;
public HomerToolStripMenuItem menuNavigateNextTagged;
public HomerToolStripMenuItem menuNavigatePreviousTagged;
public HomerToolStripMenuItem menuNavigateInitialChange;
public HomerToolStripMenuItem menuNavigateExtensionChange;

public HomerToolStripMenuItem menuQuery;
public HomerToolStripMenuItem menuQueryDate;
public HomerToolStripMenuItem menuQueryList;
public HomerToolStripMenuItem menuQueryListTagged;
public HomerToolStripMenuItem menuQueryListCurrent;
public HomerToolStripMenuItem menuQueryListCurrentTagged;
public HomerToolStripMenuItem menuQuerySelected;
public HomerToolStripMenuItem menuQueryListFiles;
public HomerToolStripMenuItem menuQueryPath;
public HomerToolStripMenuItem menuQuerySize;
public HomerToolStripMenuItem menuQueryType;
public HomerToolStripMenuItem menuQueryTypeExtended;
public HomerToolStripMenuItem menuQueryWindowsOpen;
public HomerToolStripMenuItem menuQueryYield;
public HomerToolStripMenuItem menuQueryYieldTagged;
public HomerToolStripMenuItem menuQueryYieldFiles;
public HomerToolStripMenuItem menuQueryYieldCurrent;
public HomerToolStripMenuItem menuQueryYieldCurrentTagged;
public HomerToolStripMenuItem menuQueryYieldOnDrive;
public HomerToolStripMenuItem menuQueryYieldInOperatingSystem;
public HomerToolStripMenuItem menuQueryYieldWithRegex;
public HomerToolStripMenuItem menuQueryStatus;
public HomerToolStripMenuItem menuQueryCharacterEncoding;
public HomerToolStripMenuItem menuQueryPercentThrough;
public HomerToolStripMenuItem menuQuerySayPercent;
public HomerToolStripMenuItem menuQueryFilter;
public HomerToolStripMenuItem menuQuerySayFilter;
public HomerToolStripMenuItem menuQuerySayMarked;
public HomerToolStripMenuItem menuQuerySayOrder;
public HomerToolStripMenuItem menuQueryName;
public HomerToolStripMenuItem menuQueryFolderName;
public HomerToolStripMenuItem menuQueryClipboard;
public HomerToolStripMenuItem menuQueryNow;
public HomerToolStripMenuItem menuQueryWhat;

public HomerToolStripMenuItem menuMisc;
public HomerToolStripMenuItem menuMiscConfigurationOptions;
public HomerToolStripMenuItem menuMiscEnvironmentVariables;
public HomerToolStripMenuItem menuMiscRecycleToggle;
public HomerToolStripMenuItem menuMiscOpenRecycleBin;
public HomerToolStripMenuItem menuMiscAlphaOrder;
public HomerToolStripMenuItem menuMiscReverseAlphaOrder;
public HomerToolStripMenuItem menuMiscDateOrder;
public HomerToolStripMenuItem menuMiscReverseDateOrder;
public HomerToolStripMenuItem menuMiscSizeOrder;
public HomerToolStripMenuItem menuMiscReverseSizeOrder;
public HomerToolStripMenuItem menuMiscTypeOrder;
public HomerToolStripMenuItem menuMiscReverseTypeOrder;
public HomerToolStripMenuItem menuMiscSendToWordProcessor;
public HomerToolStripMenuItem menuMiscSendToTextEditor;
public HomerToolStripMenuItem menuMiscOutputTagged;
public HomerToolStripMenuItem menuMiscAppendTagged;
public HomerToolStripMenuItem menuMiscConvertEncodingTagged;
public HomerToolStripMenuItem menuMiscTranslateTagged;
public HomerToolStripMenuItem menuMiscDescribeImages;
public HomerToolStripMenuItem menuMiscCheckAccessibility;
public HomerToolStripMenuItem menuMiscExtractTagged;
public HomerToolStripMenuItem menuMiscBurnTagged;
public HomerToolStripMenuItem menuMiscMailAttachTagged;
public HomerToolStripMenuItem menuMiscBatchMail;
public HomerToolStripMenuItem menuMiscZipTagged;
public HomerToolStripMenuItem menuMiscZipTaggedThenDelete;
public HomerToolStripMenuItem menuMiscZipList;
public HomerToolStripMenuItem menuMiscUnarchiveTagged;
public HomerToolStripMenuItem menuMiscUnarchiveTaggedWithoutSubfolders;
public HomerToolStripMenuItem menuMiscUnarchiveTaggedToSameName;
public HomerToolStripMenuItem menuMiscUnarchiveTest;
public HomerToolStripMenuItem menuMiscUnarchivePassword;
public HomerToolStripMenuItem menuMiscCommandPrompt;
public HomerToolStripMenuItem menuMiscExplorerDir;
public HomerToolStripMenuItem menuMiscOpenInDbDo;
public HomerToolStripMenuItem menuMiscWebDownload;
public HomerToolStripMenuItem menuMiscSaveMainContent;
public HomerToolStripMenuItem menuMiscComputerReport;
public HomerToolStripMenuItem menuMiscEvaluate;
public HomerToolStripMenuItem menuMiscConvertUnits;
public HomerToolStripMenuItem menuMiscStartTimer;
public HomerToolStripMenuItem menuMiscStopTimer;
public HomerToolStripMenuItem menuMiscChatWithAI;
public HomerToolStripMenuItem menuMiscChatAboutFile;
public HomerToolStripMenuItem menuMiscConfigureTimer;
public HomerToolStripMenuItem menuMiscPlayList;
public HomerToolStripMenuItem menuMiscHomerPlayer;
public HomerToolStripMenuItem menuMiscPlayFolder;
public HomerToolStripMenuItem menuMiscRecordPlayback;
public HomerToolStripMenuItem menuMiscIterateProcesses;
public HomerToolStripMenuItem menuMiscInquireDifferences;
public HomerToolStripMenuItem menuMiscNetworkConnections;
public HomerToolStripMenuItem menuMiscVolumeFormat;
public HomerToolStripMenuItem menuMiscWindowsControlPanel;

public HomerToolStripMenuItem menuWindowArrangeIcons;
public HomerToolStripMenuItem menuWindowCascade;
public HomerToolStripMenuItem menuWindowTileHorizontal;
public HomerToolStripMenuItem menuWindowTileVertical;
public HomerToolStripMenuItem menuWindowDriveA;
public HomerToolStripMenuItem menuWindowDriveB;
public HomerToolStripMenuItem menuWindowDriveC;
public HomerToolStripMenuItem menuWindowDriveD;
public HomerToolStripMenuItem menuWindowDriveE;
public HomerToolStripMenuItem menuWindowDriveF;
public HomerToolStripMenuItem menuWindowDriveG;
public HomerToolStripMenuItem menuWindowDriveH;
public HomerToolStripMenuItem menuWindowDriveI;

public HomerToolStripMenuItem menuHelp;
public HomerToolStripMenuItem menuHelpAbout;
public HomerToolStripMenuItem menuHelpDocumentation;
public HomerToolStripMenuItem menuHelpChangeHistory;
public HomerToolStripMenuItem menuHelpWhatThisDoes;
public HomerToolStripMenuItem menuHelpWhereAmI;
public HomerToolStripMenuItem menuHelpKeyDescriber;
public HomerToolStripMenuItem menuHelpHotKeys;
public HomerToolStripMenuItem menuHelpContextMenu;
public HomerToolStripMenuItem menuHelpWindowsContextMenu;
public HomerToolStripMenuItem menuHelpExplorerMenu;
public HomerToolStripMenuItem menuHelpSendToMenu;
public HomerToolStripMenuItem menuHelpAlternateMenu;
public HomerToolStripMenuItem menuHelpElevateVersion;
public HomerToolStripMenuItem menuHelpCopyLog;
public HomerToolStripMenuItem menuHelpPlayTutorials;
public HomerToolStripMenuItem menuHelpReadMe;
public HomerToolStripMenuItem menuHelpHotkeysPage;

public ToolStripStatusLabel statusLabel;
public Frame() {
this.SuspendLayout();
hashOrder_Helper();

menuMain = new MenuStrip();
// NAMED FOR THE PROGRAM (10 November 2026): Axe.Windows found the menu bar with no name; nothing else names a menu bar for the reader, so it takes the program's name, read as "<program> menu bar".
menuMain.AccessibleName = Application.ProductName;
/*
menuMain.AutoSize = true;
menuMain.CanOverflow = false;
menuMain.LayoutStyle = ToolStripLayoutStyle.Flow;
*/
//menuMain.Stretch = false;

menuFile = menu_Helper("&File");
menuFileRefreshFolder = menu_Helper("Refresh Folder", ". or F5", MenuFileRefreshFolder_Click);
// NEW COPY (21 November 2026, key groups): DbDo's name for the same job on the same key; it was New Item Copy.
menuFileNewItemCopy = menu_Helper("New Copy", "Control+Shift+N", MenuFileNewItemCopy_Click);
menuFileNewFolder = menu_Helper("&New Folder ...", "Control+N", menuFileNewFolder_Click);
menuFileOpenFolder = menu_Helper("&Open Folder ...", "Control+O", menuFileOpenFolder_Click);
menuFileGoToFolder = menu_Helper("&Go to Folder ...", "Control+G", menuFileGoToFolder_Click);
menuFileOpenSpecialFolder = menu_Helper("Open Special Folder ...", "Control+Shift+O", menuFileOpenSpecialFolder_Click);
menuFileGoToSpecialFolder = menu_Helper("Go to Special Folder ...", "Control+Shift+G", menuFileGoToSpecialFolder_Click);
menuFileOpenDrive = menu_Helper("Open Drive ...", "Alt+O", menuFileOpenDrive_Click);
menuFileGoToDrive = menu_Helper("Go to Drive ...", "Alt+G", menuFileGoToDrive_Click);
menuFileOpenVirtualFolder = menu_Helper("Open Virtual Folder ...", "Alt+Shift+O", menuFileOpenVirtualFolder_Click);
menuFileGoToVirtualFolder = menu_Helper("Go to Virtual Folder ...", "Alt+Shift+G", menuFileGoToVirtualFolder_Click);
menuFileOpenParentFolder = menu_Helper("Open Parent Folder", "Backspace", menuFileOpenParentFolder_Click);
menuFileGoToParentFolder = menu_Helper("Go to Parent Folder", ", or Shift+Backspace", menuFileGoToParentFolder_Click);
menuFileOpenRootFolder = menu_Helper("Open Root Folder", @"\", menuFileOpenRootFolder_Click);
menuFileGoToRootFolder = menu_Helper("Go to Root Folder", @"Shift+\", menuFileGoToRootFolder_Click);
menuFileOpenQuickFolder = menu_Helper("Open Quick Folder", "Control+Q", menuFileOpenQuickFolder_Click);
menuFileGoToQuickFolder = menu_Helper("Go to Quick Folder", "`", menuFileGoToQuickFolder_Click);
menuFileQuickShortcut = menu_Helper("Quick Shortcut ...", "Control+Shift+Q", menuFileQuickShortcut_Click);
menuFileQuickURL = menu_Helper("Quick url ...", "Alt+Shift+Q", menuFileQuickURL_Click);
menuFileFind = menu_Helper("File Find ...", "Alt+Shift+F", menuFileFind_Click);
// NO DOTS (3 December 2026): Properties only shows a window, so by Microsoft's rule it takes no ellipsis.
menuFileProperties = menu_Helper("Properties", "Alt+Enter", menuFileProperties_Click);
menuFileOpenItem = menu_Helper("Open Item", "Enter", MenuFileOpenItem_Click);
menuFileGoToItem = menu_Helper("Go to Item", "Shift+Enter", MenuFileGoToItem_Click);
// NO KEY, ON THE MISC MENU (9 November 2026): Control+P plays media in every Homer app.
menuFilePrintTagged = menu_Helper("&Print", "", menuFilePrintTagged_Click);
menuFileRecentFolders = menu_Helper("Recent Folders ...", "Alt+R", menuFileRecentFolders_Click);
menuFileGoBack = menu_Helper("Go Back", "Alt+LeftArrow", MenuFileGoBack_Click);
menuFileGoForward = menu_Helper("Go Forward", "Alt+RightArrow", MenuFileGoForward_Click);
// Window Toggle (Shift+W) retired 5 November 2026: Control+Tab and Control+Shift+Tab already move between windows,
// and Shift+W is Say Whole Record across the suite. Its handler is kept, unbound.
menuFileCurrentWindows = menu_Helper("Current Windows ...", "F4", menuFileCurrentWindows_Click);
menuFileNextWindow = menu_Helper("Next Window", "Control+Tab", MenuFileNextWindow_Click);
menuFilePreviousWindow = menu_Helper("Previous Window", "Control+Shift+Tab", MenuFilePreviousWindow_Click);
menuFileClose = menu_Helper("Close Window", "Control+F4", MenuFileClose_Click);
menuFileCloseAllButCurrent = menu_Helper("Close All but Current Window", "Control+Shift+F4", menuFileCloseAllButCurrent_Click);
menuFileExit = menu_Helper("Exit FileDir", "Alt+F4", MenuFileExit_Click);
menuFileRestartWindows = menu_Helper("Restart Windows", "Alt+Shift+F4", MenuFileRestartWindows_Click);
//menuFile.DropDownItems.AddRange(new ToolStripItem[] {menuFileRefreshFolder, menuFileNewViewCopy,
menuFile.DropDownItems.AddRange(new ToolStripItem[] {menuFileRefreshFolder, menuFileNewItemCopy, menuFileNewFolder, menuFileOpenFolder, menuFileGoToFolder, menuFileOpenSpecialFolder, menuFileGoToSpecialFolder, menuFileOpenDrive, menuFileGoToDrive, menuFileOpenVirtualFolder, menuFileGoToVirtualFolder, menuFileOpenParentFolder, menuFileGoToParentFolder, menuFileOpenRootFolder, menuFileGoToRootFolder, menuFileOpenQuickFolder, menuFileGoToQuickFolder, menuFileQuickShortcut, menuFileQuickURL, menuFileFind, menuFileProperties, menuFileOpenItem, menuFileGoToItem, menuFileRecentFolders, menuFileGoBack, menuFileGoForward, menuFileCurrentWindows, menuFileNextWindow, menuFilePreviousWindow, menuFileClose, menuFileCloseAllButCurrent, menuFileExit, menuFileRestartWindows});

menuEdit = menu_Helper("&Edit");
menuEditTagAndNext = menu_Helper("Mark and Next", "Shift+DownArrow", MenuEditTagAndNext_Click);
menuEditUntagAndNext = menu_Helper("Unmark and Next", "Control+Shift+DownArrow", MenuEditUntagAndNext_Click);
menuEditTagAndPrevious = menu_Helper("Mark and Previous", "Shift+UpArrow", MenuEditTagAndPrevious_Click);
menuEditUntagAndPrevious = menu_Helper("Unmark and Previous", "Control+Shift+UpArrow", MenuEditUntagAndPrevious_Click);
// THE MARKING GROUP IS DBDO'S (21 November 2026, key groups): Mark to First and Last on Control+Shift+Home and End, Unmark to First and
// Last with Alt added, First and Last Marked on Control+PageUp and PageDown, as in DbDo, whose grid gives plain Home
// and End to columns. FileDir keeps Shift+Home and End, and Alt+Shift+Home and End, as second keys, the Windows habit.
// They were Mark to Top and Bottom, Unmark to Top and Bottom, and Beginning and End Marked.
menuEditTagToBottom = menu_Helper("Mark to Last", "Control+Shift+End or Shift+End", MenuEditTagToBottom_Click);
menuEditUntagToBottom = menu_Helper("Unmark to Last", "Alt+Control+Shift+End or Alt+Shift+End", MenuEditUntagToBottom_Click);
menuEditTagToTop = menu_Helper("Mark to First", "Control+Shift+Home or Shift+Home", MenuEditTagToTop_Click);
menuEditUntagToTop = menu_Helper("Unmark to First", "Alt+Control+Shift+Home or Alt+Shift+Home", MenuEditUntagToTop_Click);
menuEditTag = menu_Helper("Mark Item", "SemiColon", MenuEditTag_Click);
menuEditUntag = menu_Helper("Unmark Item", "/ or Alt+Shift+NumPad5", MenuEditUntag_Click);
menuEditToggleTag = menu_Helper("Toggle Mark", "Space or Control+Space", MenuEditToggleTag_Click);
menuEditTagAll = menu_Helper("Mark &All", "Control+A", MenuEditTagAll_Click);
menuEditUntagAll = menu_Helper("Unmark All", "Control+Shift+A", MenuEditUntagAll_Click);
menuEditTagAllFiles = menu_Helper("Mark All Files", "Alt+.", MenuEditTagAllFiles_Click);
menuEditTagDuplicateFiles = menu_Helper("Mark Duplicate Files", "Alt+Shift+.", MenuEditTagDuplicateFiles_Click);
menuEditTagSimilarFiles = menu_Helper("Mark Similar Files", "Alt+Shift+,", MenuEditTagSimilarFiles_Click);
// MARK NAMELESS FILES (17 December 2026, Jamal: "how much of the PlainKeys/KeyLine command line utilities have been
// integrated in FileDir ... delNameless"). No key of its own, as he asked for "a minimum of extra keys": unbound, it is
// on the Context Menu, Shift+F10, with the other tidying commands' work beside it on the Edit menu.
menuEditTagNamelessFiles = menu_Helper("Mark Nameless Files", "", MenuEditTagNamelessFiles_Click);
// CONTROL+F2 (21 November 2026): Reorder Names renames files, so it joins the F2 rename family on Control, the
// modifier for commands that change data. Alt+Shift+K began no word of its name.
menuEditReorderNames = menu_Helper("Reorder Names", "Control+F2", MenuEditReorderNames_Click);
menuEditFindDuplicates = menu_Helper("Find Duplicates in Tree", "Alt+Shift+J", MenuEditFindDuplicates_Click);
menuEditTagWithRegularExpression = menu_Helper("Mark with Regex ...", "Control+Shift+.", MenuEditTagWithRegularExpression_Click);
menuEditUntagAllButCurrent = menu_Helper("Unmark All but Current", "Alt+,", MenuEditUntagAllButCurrent_Click);
menuEditStartTagOrUntag = menu_Helper("Start Mark or Unmark", "F8", MenuEditStartTagOrUntag_Click);
menuEditCompleteTag = menu_Helper("Complete Mark", "Shift+F8", MenuEditCompleteTag_Click);
menuEditCompleteUntag = menu_Helper("Complete Unmark", "Alt+Shift+F8", MenuEditCompleteUntag_Click);
// WHAT IS SHOWN IS WHAT RUNS (15 November 2026, the keyboard audit's A6): Alt+Shift+I was shown here but runs Inquire
// Differences. Every I and D key Inquire Differences could move to is taken, so Invert Marked keeps Control+I, recorded
// as an exception in the kit's SuiteCatalog.inix.
menuEditInvertTagged = menu_Helper("&Invert Marked", "Control+I", MenuEditInvertTagged_Click);
menuEditSaveTags = menu_Helper("&Save Marks", "Control+S", MenuEditSaveTags_Click);
menuEditRestoreTags = menu_Helper("Restore Marks", "Control+Shift+S", MenuEditRestoreTags_Click);
menuEditCopyToClipboardTagged = menu_Helper("&Copy", "Control+C", menuEditCopyToClipboardTagged_Click);
menuEditCopyAppendToClipboardTagged = menu_Helper("Copy Append", "Alt+C", menuEditCopyAppendToClipboardTagged_Click);
menuEditCutToClipboardTagged = menu_Helper("Cut", "Control+X", menuEditCutToClipboardTagged_Click);
//menuEditCopyPathTagged = menu_Helper("Copy Path Tagged to Clipboard", "Alt+C", menuEditCopyPathTagged_Click);
// NAME TO CLIPBOARD (21 November 2026, key groups): the clipboard group names its "put this on the clipboard" commands "<thing> to
// Clipboard", as Path to Clipboard on Alt+Shift+P beside it. It was Copy Name.
menuEditCopyNameTagged = menu_Helper("Name to Clipboard", "Alt+Shift+N", menuEditCopyNameTagged_Click);
// CONTROL+SHIFT+L (21 November 2026, the AV group), L for List: Record Playback took Control+Shift+P, beside Play Media.
menuEditPathList = menu_Helper("Path List to Clipboard", "Control+Shift+L", menuEditPathList_Click);
menuEditCopyTagged = menu_Helper("Copy to Folder", "Control+Shift+C", menuEditCopyTagged_Click);
// CONTROL+SHIFT+M (21 November 2026, Jamal's choice): Move to Folder beside Copy to Folder on Control+Shift+C. Mail
// Body and Mail Attachment became Mail, on Control+M, which freed the key.
menuEditMoveTagged = menu_Helper("Move to Folder", "Control+Shift+M", menuEditMoveTagged_Click);
menuEditDeleteTagged = menu_Helper("Delete", "Delete", menuEditDeleteTagged_Click);
menuEditDeleteTaggedWithoutRecycle = menu_Helper("Delete without Recycle", "Shift+Delete", menuEditDeleteTaggedWithoutRecycle_Click);
menuEditDeleteAndRecycleTagged = menu_Helper("Delete and Recycle", "Control+Delete", MenuEditDeleteAndRecycleTagged_Click);
menuEditDeleteFileNow = menu_Helper("Delete and Recycle File Now", "Control+D", MenuEditDeleteFileNow_Click);
menuEditDeleteFileNowWithoutRecycle = menu_Helper("Delete File Now", "Control+Shift+D", MenuEditDeleteFileNowWithoutRecycle_Click);
menuEditRename = menu_Helper("Rename ...", "F2 or Shift+F2", menuEditRename_Click);
menuEditRenameWithWildcards = menu_Helper("Rename with Wildcards ...", "Control+R", menuEditRenameWithWildcards_Click);
menuEditRenameWithRegex = menu_Helper("Rename with Regex ...", "Control+Shift+R", menuEditRenameWithRegex_Click);
menuEditRenameToTitle = menu_Helper("Rename to Identify Content", "Control+Shift+I", MenuEditRenameToTitle_Click);
menuEditPasteFromClipboard = menu_Helper("Paste", "Control+V", menuEditPasteFromClipboard_Click);
// PASTE KEYS ON CONTROL (21 November 2026): Paste Move changes the disk, so it takes Control+Shift+V beside Paste on
// Control+V. Paste Copy keeps no key: after Copy, Paste already copies. Volume Format gave up Control+Shift+V.
menuEditPasteCopy = menu_Helper("Paste Copy", "", menuEditPasteCopy_Click);
menuEditPasteMove = menu_Helper("Paste Move", "Control+Shift+V", menuEditPasteMove_Click);
menuEditStampTagged = menu_Helper("Stamp with Date and Time ...", "", menuEditStampTagged_Click);
menuEditHideTagged = menu_Helper("Hide Items", "", menuEditHideTagged_Click);
menuEditShowTagged = menu_Helper("Show Items", "", menuEditShowTagged_Click);
menuEditReadOnlyTagged = menu_Helper("Make Read Only", "]", menuEditReadOnlyTagged_Click);
menuEditReadWriteTagged = menu_Helper("Make Writable", "[", menuEditReadWriteTagged_Click);
menuEditSystemTagged = menu_Helper("Make System", "", menuEditSystemTagged_Click);
menuEditGeneralTagged = menu_Helper("Make Ordinary", "", menuEditGeneralTagged_Click);
// RETIRED INTO COPY (22 November 2026, Jamal's ruling: no two commands copy the same paths). Control+C puts the current or
// marked items on the clipboard both as files and as their full paths in text, so Path to Clipboard only repeated it
// for the current item. Off the menu, as Homer Player is; Alt+Shift+P is free, and "Path to Clipboard" in an old key
// list runs Copy. Name to Clipboard, Alt+Shift+N, stays: names alone, as plain lines of text.
menuEditPathToClipboard = null;
menuEditShortPathToClipboard = menu_Helper("Short Path to Clipboard", "", menuEditShortPathToClipboard_Click);
menuEditFullFolderToClipboard = menu_Helper("Folder to Clipboard", "", menuEditFullFolderToClipboard_Click);
menuEditClearClipboard = menu_Helper("Clear Clipboard", "Alt+Shift+'", menuEditClearClipboard_Click);
menuEditExportClipboardToFile = menu_Helper("Save Clipboard ...", "Control+Apostrophe", menuEditExportClipboardToFile_Click);
menuEditAppendClipboard = menu_Helper("Append Clipboard ...", "Control+Shift+Apostrophe", menuEditAppendClipboard_Click);
menuEdit.DropDownItems.AddRange(new ToolStripItem[] {menuEditTagAndNext, menuEditUntagAndNext, menuEditTagAndPrevious, menuEditUntagAndPrevious, menuEditTagToBottom, menuEditUntagToBottom, menuEditTagToTop, menuEditUntagToTop, menuEditTag, menuEditUntag, menuEditToggleTag, menuEditTagAll, menuEditUntagAll, menuEditTagAllFiles, menuEditTagDuplicateFiles, menuEditTagSimilarFiles, menuEditTagNamelessFiles, menuEditReorderNames, menuEditFindDuplicates, menuEditTagWithRegularExpression, menuEditUntagAllButCurrent, menuEditStartTagOrUntag, menuEditCompleteTag, menuEditCompleteUntag, menuEditInvertTagged, menuEditSaveTags, menuEditRestoreTags, menuEditCopyToClipboardTagged, menuEditCopyAppendToClipboardTagged, menuEditCutToClipboardTagged, menuEditCopyNameTagged, menuEditPathList, menuEditCopyTagged, menuEditMoveTagged, menuEditDeleteTagged, menuEditDeleteAndRecycleTagged, menuEditDeleteTaggedWithoutRecycle, menuEditDeleteFileNow, menuEditDeleteFileNowWithoutRecycle, menuEditRename, menuEditRenameWithWildcards, menuEditRenameWithRegex, menuEditRenameToTitle, menuEditPasteFromClipboard, menuEditPasteCopy, menuEditPasteMove, menuEditStampTagged, menuEditHideTagged, menuEditShowTagged, menuEditReadOnlyTagged, menuEditReadWriteTagged, menuEditSystemTagged, menuEditGeneralTagged, menuEditShortPathToClipboard, menuEditFullFolderToClipboard, menuEditClearClipboard, menuEditExportClipboardToFile, menuEditAppendClipboard});

menuNavigate = menu_Helper("&Navigate");
// FORWARD JUMP AND FORWARD KEYWORDS (3 December 2026), as in DbDo: a command's name has two words at least, and the
// pairs read Forward and Reverse. The old names still find them in the Alternate Menu (declareKeys).
menuNavigateJump = menu_Helper("Forward &Jump ...", "Control+J", menuNavigateJump_Click);
// REVERSE JUMP (21 November 2026, key groups), as in DbDo and as Reverse Keywords beside it.
menuNavigateReverseJump = menu_Helper("Reverse Jump ...", "Control+Shift+J", menuNavigateReverseJump_Click);
// RETIRED (25 November 2026, Jamal: "retire Alt+G and Alt+J for repeating a go-to or jump. Instead, use the F3 and
// Shift+F3 mechanism."): Search Next (F3) repeats the last Jump or Keywords and calls these two to do it, so they stay
// made, with no key and on no menu; Alt+J and Alt+K are free, as in DbDo.
menuNavigateJumpAgain = menu_Helper("Jump Again", "", menuNavigateJumpAgain_Click);
menuNavigateKeywords = menu_Helper("Forward &Keywords ...", "Control+K", menuNavigateKeywords_Click);
menuNavigateKeywordsAgain = menu_Helper("Keywords Again", "", menuNavigateKeywordsAgain_Click);
menuNavigateKeywordsBack = menu_Helper("Reverse Keywords", "Control+Shift+K", menuNavigateKeywordsBack_Click);
menuNavigateSearchAgain = menu_Helper("Search Next", "F3", menuNavigateSearchAgain_Click);
menuNavigateNextPart = menu_Helper("Next Pane", "F6", menuNavigateNextPart_Click);
menuNavigatePreviousPart = menu_Helper("Previous Pane", "Shift+F6", menuNavigatePreviousPart_Click);
menuNavigateNextSiblingFolder = menu_Helper("Next Sibling Folder", "Control+F6", menuNavigateNextSiblingFolder_Click);
menuNavigatePreviousSiblingFolder = menu_Helper("Previous Sibling Folder", "Control+Shift+F6", menuNavigatePreviousSiblingFolder_Click);
menuNavigateNextVisitedFolder = menu_Helper("Next Visited Folder", "Alt+F6", menuNavigateNextVisitedFolder_Click);
menuNavigatePreviousVisitedFolder = menu_Helper("Previous Visited Folder", "Alt+Shift+F6", menuNavigatePreviousVisitedFolder_Click);
menuNavigateSearchBack = menu_Helper("Search Previous", "Shift+F3", menuNavigateSearchBack_Click);
// FILTER ITEMS (21 November 2026, key groups), as DbDo's Filter Records on the same key; it was Set Filter.
menuNavigateSetFilter = menu_Helper("&Filter Items ...", "Control+F", menuNavigateSetFilter_Click);
menuNavigateClearFilter = menu_Helper("Clear Filter", "Control+Shift+F", menuNavigateClearFilter_Click);
menuNavigateBeginningFile = menu_Helper("Beginning File", "Alt+B or Alt+Home", menuNavigateBeginningFile_Click);
menuNavigateBeginningTagged = menu_Helper("First Marked", "Control+PageUp", menuNavigateBeginningTagged_Click);
menuNavigateEndTagged = menu_Helper("Last Marked", "Control+PageDown", menuNavigateEndTagged_Click);
menuNavigateNextTagged = menu_Helper("Next Marked", "Control+DownArrow", menuNavigateNextTagged_Click);
menuNavigatePreviousTagged = menu_Helper("Previous Marked", "Control+UpArrow", menuNavigatePreviousTagged_Click);
menuNavigateInitialChange = menu_Helper("Initial Change", "", menuNavigateInitialChange_Click);
menuNavigateExtensionChange = menu_Helper("Extension Change", "", menuNavigateExtensionChange_Click);
menuNavigate.DropDownItems.AddRange(new ToolStripItem[] {menuNavigateJump, menuNavigateReverseJump, menuNavigateKeywords, menuNavigateKeywordsBack, menuNavigateSearchAgain, menuNavigateSearchBack, menuNavigateSetFilter, menuNavigateClearFilter, menuNavigateBeginningFile, menuNavigateBeginningTagged, menuNavigateEndTagged, menuNavigateNextTagged, menuNavigatePreviousTagged, menuNavigateInitialChange, menuNavigateExtensionChange, menuNavigateNextPart, menuNavigatePreviousPart, menuNavigateNextSiblingFolder, menuNavigatePreviousSiblingFolder, menuNavigateNextVisitedFolder, menuNavigatePreviousVisitedFolder});

menuQuery = menu_Helper("&Query");
menuQueryDate = menu_Helper("Say Date", "Shift+D", menuQueryDate_Click);
// SAY AND SHOW (15 November 2026, the keyboard audit's A11): the Query commands that speak take Say, and the one that
// opens a window takes Show, as in DbDo and EdSharp; their old names stay findable in the Alternate Menu. Say Yield takes
// Alt+Y, the suite's key, and Say Yield Files Control+Y, where Yield was: in every Homer app Alt+Y says the yield of
// everything in view and Shift+Y of what is marked.
// THE SAME L KEYS AS DBDO (21 November 2026, Jamal's ruling: the suite's two list apps have the same commands). L is
// lean, one column: here, the items' names. Alt reads from the first item, Control from the current one, and Shift
// keeps only the marked items; Read Lean Marked from Current keeps no key, as in DbDo, and Control+Shift+L stays Play
// List. Read Lean was Say List, and Read Lean Marked was Say List Marked. FileDir has no W
// keys, since its list has one column. Say List Files keeps no key: mark the files with Alt+Period, then press
// Alt+Shift+L.
menuQueryList = menu_Helper("Read Lean", "Alt+L or Alt+F8", menuQueryList_Click);
menuQueryListTagged = menu_Helper("Read Lean Marked", "Alt+Shift+L", menuQueryListTagged_Click);
menuQueryListCurrent = menu_Helper("Read Lean from Current", "Control+L", menuQueryListCurrent_Click);
menuQueryListCurrentTagged = menu_Helper("Read Lean Marked from Current", "", menuQueryListCurrentTagged_Click);
menuQuerySelected = menu_Helper("Say Selected", "Shift+Space", MenuQuerySelected_Click);
menuQueryListFiles = menu_Helper("Say List Files", "", menuQueryListFiles_Click);
menuQueryPath = menu_Helper("Say Path", "Alt+P", menuQueryPath_Click);
menuQuerySize = menu_Helper("Say Size", "Shift+S", menuQuerySize_Click);
menuQueryType = menu_Helper("Say Type", "Shift+T", menuQueryType_Click);
menuQueryTypeExtended = menu_Helper("Show Type Extended", "Control+Shift+T", menuQueryTypeExtended_Click);
menuQueryWindowsOpen = menu_Helper("Say Windows Open", "Shift+F4 or Alt+NumPad5", MenuQueryWindowsOpen_Click);
menuQueryYield = menu_Helper("Say Yield", "Alt+Y", menuQueryYield_Click);
// THE Y FAMILY (21 November 2026), as in DbDo: Alt+Y the yield of what is in view, Alt+Shift+Y of what is marked.
// Say Yield on Drive takes Shift+Y, since a Shift+letter only says.
menuQueryYieldTagged = menu_Helper("Say Yield Marked", "Alt+Shift+Y", menuQueryYieldTagged_Click);
// Control+Y counts from the current item on, as in DbDo; Say Yield Files keeps no key (Alt+Period marks the files,
// then Alt+Shift+Y), and Say Yield Marked from Current has none, since Control+Shift+Y is Yield with Regex.
menuQueryYieldCurrent = menu_Helper("Say Yield from Current", "Control+Y", menuQueryYieldCurrent_Click);
menuQueryYieldCurrentTagged = menu_Helper("Say Yield Marked from Current", "", menuQueryYieldCurrentTagged_Click);
menuQueryYieldFiles = menu_Helper("Say Yield Files", "", menuQueryYieldFiles_Click);
menuQueryYieldOnDrive = menu_Helper("Say Yield on Drive", "Shift+Y", menuQueryYieldOnDrive_Click);
menuQueryYieldWithRegex = menu_Helper("Yield with Regex ...", "Control+Shift+Y", MenuQueryYieldWithRegex_Click);
menuQueryYieldInOperatingSystem = menu_Helper("Say Yield in Operating System", "", MenuQueryYieldInOperatingSystem_Click);
// SAY TIMER ON SHIFT+Z (26 November 2026, Jamal: no Homer app needs to read its status bar whole; JAWS and NVDA have
// keys for that, and Homer gives each fact its own command). The status line's date, size, order and filter have
// Shift+D, Shift+S, Shift+O and Shift+F; only the timer had no other key, so Shift+Z, beside Timer Toggle on
// Alt+Shift+Z, says the timer, and Alt+Z is free.
menuQueryStatus = menu_Helper("Say Timer", "Shift+Z", menuQueryStatus_Click);
menuQueryCharacterEncoding = menu_Helper("Say Character Encoding", "Shift+2 or @", MenuQueryCharacterEncoding_Click);
menuQueryPercentThrough = menu_Helper("Say Position", "Alt+Delete", menuQueryPercentThrough_Click);
// SAY PERCENT (30 November 2026, Jamal): Shift+5, the key with the percent sign, by the kit's shared
// SuiteCommands.sayPercent, as DbDo does. Since kit 1.356.0 (1 December 2026, Jamal's pattern) it says "9 of 74",
// then "12%", and Say Position on Alt+Delete says the same through SuiteCommands.sayPosition, so a position has one
// wording across the suite; Alt+Delete stays as the suite's position key, as in EdSharp and JAWS.
menuQuerySayPercent = menu_Helper("Say Percent", "Shift+5", menuQuerySayPercent_Click);
// SHIFT+LETTER ONLY SAYS OR MOVES (16 November 2026, Jamal's phase). The Shift letters that actions gave up take
// the same say commands as in DbDo, where FileDir has the same information: Say Filter (Shift+F), Say Marked
// (Shift+M) and Say Order (Shift+O). Say Filter and Order (Shift+8) still says both.
menuQuerySayFilter = menu_Helper("Say Filter", "Shift+F", menuQuerySayFilter_Click);
menuQuerySayMarked = menu_Helper("Say Marked", "Shift+M", menuQuerySayMarked_Click);
menuQuerySayOrder = menu_Helper("Say Order", "Shift+O", menuQuerySayOrder_Click);
menuQueryFilter = menu_Helper("Say Filter and Order", "Shift+8", menuQueryFilter_Click);
menuQueryName = menu_Helper("Say Item Name", "'", menuQueryName_Click);
menuQueryFolderName = menu_Helper("Say Folder Name", "Shift+'", menuQueryFolderName_Click);
menuQueryClipboard = menu_Helper("Say Clipboard", "Alt+'", menuQueryClipboard_Click);
// SAY TIME IS GONE (17 November 2026): JAWS+F12 and NVDA+F12 say the time, and pressed twice the date, in every program, so a Homer key for it only took Alt+Semicolon and a menu line.
menuQueryNow = null;
menuQueryWhat = menu_Helper("Say What Content", "?", menuQueryWhat_Click);
// TIMER RETIRED (15 November 2026, the keyboard audit's A15): Say Status (Alt+Z) says the timer's state and time.
menuQuery.DropDownItems.AddRange(new ToolStripItem[] {menuQueryDate, menuQueryList, menuQueryListTagged, menuQueryListCurrent, menuQueryListCurrentTagged, menuQuerySelected, menuQueryListFiles, menuQueryPath, menuQuerySize, menuQueryType, menuQueryTypeExtended, menuQueryWindowsOpen, menuQueryYield, menuQueryYieldTagged, menuQueryYieldCurrent, menuQueryYieldCurrentTagged, menuQueryYieldFiles, menuQueryYieldOnDrive, menuQueryYieldWithRegex, menuQueryYieldInOperatingSystem, menuQueryStatus, menuQueryCharacterEncoding, menuQueryPercentThrough, menuQuerySayFilter, menuQuerySayMarked, menuQuerySayOrder, menuQueryFilter, menuQueryName, menuQueryFolderName, menuQueryClipboard, menuQueryWhat});

menuMisc = menu_Helper("&Misc");
menuMiscConfigurationOptions = menu_Helper("Edit Settings", "Alt+Shift+E", menuMiscOptions_Click);
// ONE SETTINGS ENTRY (15 November 2026, the keyboard audit's A4): Edit Settings File (Alt+Shift+F2) is retired. Its
// file is the Settings file button in Edit Settings, the kit's LbcAsk.settingsDialog, as in EdSharp.
menuMiscEnvironmentVariables = menu_Helper("&Environment Variables ...", "Control+E", menuMiscEnvironmentVariables_Click);
menuMiscRecycleToggle = menu_Helper("Recycle Toggle", "Alt+Shift+R", menuMiscRecycleToggle_Click);
menuMiscOpenRecycleBin = menu_Helper("Recycle Bin", "Control+B", menuMiscOpenRecycleBin_Click);
menuMiscAlphaOrder = menu_Helper("Alpha Order", "Alt+A", menuMiscAlphaOrder_Click);
menuMiscReverseAlphaOrder = menu_Helper("Reverse Alpha Order", "Alt+Shift+A", menuMiscReverseAlphaOrder_Click);
menuMiscDateOrder = menu_Helper("Date Order", "Alt+D", menuMiscDateOrder_Click);
menuMiscReverseDateOrder = menu_Helper("Reverse Date Order", "Alt+Shift+D", menuMiscReverseDateOrder_Click);
menuMiscSizeOrder = menu_Helper("Size Order", "Alt+S", menuMiscSizeOrder_Click);
menuMiscReverseSizeOrder = menu_Helper("Reverse Size Order", "Alt+Shift+S", menuMiscReverseSizeOrder_Click);
menuMiscTypeOrder = menu_Helper("Type Order", "Alt+T", menuMiscTypeOrder_Click);
menuMiscReverseTypeOrder = menu_Helper("Reverse Type Order", "Alt+Shift+T", menuMiscReverseTypeOrder_Click);
menuMiscSendToWordProcessor = menu_Helper("Send to Word Processor", "Control+W", MenuMiscSendToWordProcessor_Click);
menuMiscSendToTextEditor = menu_Helper("Send to Text Editor", "Control+T", MenuMiscSendToTextEditor_Click);
menuMiscOutputTagged = menu_Helper("Export Type", "Control+Shift+X", MenuMiscOutputTagged_Click);
menuMiscAppendTagged = menu_Helper("Append File Contents", "Alt+Shift+C", MenuMiscAppendTagged_Click);
menuMiscConvertEncodingTagged = menu_Helper("Convert Encoding", "Control+2", MenuMiscConvertEncodingTagged_Click);
menuMiscTranslateTagged = menu_Helper("Translate File", "Alt+Shift+F7", MenuMiscTranslateTagged_Click);
menuMiscDescribeImages = menu_Helper("Describe Images", "", MenuMiscDescribeImages_Click);
menuMiscCheckAccessibility = menu_Helper("Check Accessibility", "", menuMiscCheckAccessibility_Click);
menuMiscExtractTagged = menu_Helper("Extract with Regex", "Control+Shift+E", MenuMiscExtractTagged_Click);
menuMiscBurnTagged = menu_Helper("Burn to CD", "", menuMiscBurnTagged_Click);
// ONE MAIL COMMAND (21 November 2026): Mail Attachment already put a lone file's text in the body as well as attaching
// it, so Mail Body only repeated it. Mail, Control+M, does both jobs, as in EdSharp. Mail Body's handler is kept,
// unbound and off the menu.
// MAIL STAYS ON CONTROL+M (24 November 2026, Jamal): Control+M is Mail in every Homer app -- EdSharp, FileDir and DbDo's
// Mail Record -- and Semicolon and Slash are the marking keys.
menuMiscMailAttachTagged = menu_Helper("Mail File", "Control+M", menuMiscMailAttachTagged_Click);
// BATCH MAIL IS GONE (17 November 2026): it sent through SMTP with a stored user name and password, which Gmail,
// Outlook.com and most mail services no longer accept, and mail sent one by one to a list now reads as spam.
menuMiscBatchMail = null;
menuMiscZipTagged = menu_Helper("Zip Files ...", "Control+Z", menuMiscZipTagged_Click);
menuMiscZipTaggedThenDelete = menu_Helper("Zip then Delete ...", "Control+Shift+Z or Control+Shift+Delete", menuMiscZipTaggedThenDelete_Click);
// NO KEY (21 November 2026): Read Lean Marked took Alt+Shift+L. A zip made from a list file is rarely wanted.
menuMiscZipList = menu_Helper("Zip List ...", "", menuMiscZipList_Click);
menuMiscUnarchiveTagged = menu_Helper("Unarchive Files", "Control+U", menuMiscUnarchiveTagged_Click);
menuMiscUnarchiveTaggedWithoutSubfolders = menu_Helper("Unarchive without Subfolders", "Alt+U", menuMiscUnarchiveTaggedWithoutSubfolders_Click);
menuMiscUnarchiveTaggedToSameName = menu_Helper("Unarchive to Same Name", "Control+Shift+U", menuMiscUnarchiveTaggedToSameName_Click);
// SAY UNARCHIVE TEST ON SHIFT+U (17 November 2026, Jamal's ask for a useful Shift+letter): it changes nothing and
// says whether the archive unzips, so it belongs to the Say layer, U as in Unarchive (Control+U).
menuMiscUnarchiveTest = menu_Helper("Say Unarchive Test", "Shift+U", menuMiscUnarchiveTest_Click);
menuMiscUnarchivePassword = menu_Helper("Unarchive Password", "Alt+Shift+U", menuMiscUnarchivePassword_Click);
menuMiscCommandPrompt = menu_Helper("Open Command Prompt", "Control+Backslash", menuMiscCommandPrompt_Click);
menuMiscExplorerDir = menu_Helper("Open in Explorer", "Alt+Backslash", menuMiscExplorerDir_Click);
menuMiscOpenInDbDo = menu_Helper("Open in DbDo", "Control+Shift+Backslash", menuMiscOpenInDbDo_Click);
menuMiscWebDownload = menu_Helper("Web Download ...", "Alt+Shift+W", menuMiscWebDownload_Click);
// SAVE MAIN CONTENT (12 December 2026, from KeyLine's mainly and mainer). No key: the Context Menu (Shift+F10) offers it,
// as it does every command without one.
menuMiscSaveMainContent = menu_Helper("Save Main Content ...", "", menuMiscSaveMainContent_Click);
menuMiscComputerReport = menu_Helper("Computer Report", "", menuMiscComputerReport_Click);
menuMiscEvaluate = menu_Helper("Evaluate Expression ...", "Control+Equals", menuMiscEvaluate_Click);
menuMiscConvertUnits = menu_Helper("Convert Units ...", "Control+3", menuMiscConvertUnits_Click);
// THE TIMER KEYS (15 November 2026, the keyboard audit's A15, agreed by Claude and ChatGPT). Alt+Control is for Windows
// desktop shortcuts, so Alt+Control+T, S and Y go. Start Timer already started, paused and resumed, so it is named for
// what it does, Timer Toggle, on Alt+Shift+Z: Z keys are toggles. Stop Timer keeps a key of its own, Alt+F2, which no
// Homer app, Windows or screen reader claims; Control+Shift+F11, the audit's first candidate, is JAWS's system tray.
// Say Status (Alt+Z) now says the timer too, so Timer keeps its menu item, without a key, under its own name.
menuMiscStartTimer = menu_Helper("Timer Toggle ...", "Alt+Shift+Z", menuMiscStartTimer_Click);
menuMiscStopTimer = menu_Helper("Stop Timer", "Alt+F2", menuMiscStopTimer_Click);
menuMiscChatWithAI = menu_Helper("Chat with AI", "F12", MenuMiscChatWithAI_Click);
menuMiscChatAboutFile = menu_Helper("Chat about File", "Shift+F12", MenuMiscChatAboutFile_Click);
// menuMiscConfigureTimer = menu_Helper("Configure Timer", "Control+F12", menuMiscConfigureTimer_Click);
// NO KEY (21 November 2026, the AV group): Play Media plays in the Homer Player; Play List, which writes a play list and hands it to mpv's
// own window, stays here for "start it and walk away". Control+Shift+L went to Path List to Clipboard.
// PLAY LIST RETIRED (29 November 2026, the menu audit Jamal asked for: "commands with distinct functionality that could be
// consolidated well are done so"). It wrote a play list of the marked files and played it in mpv's own window: Play Media
// (Control+P) plays the marked files in the Homer Player, and Export Type (Control+Shift+X) writes the .m3u, as ruled on
// 22 November. Made, with no key and on no menu, for a rollback, as the 25 November retirements are.
menuMiscPlayList = menu_Helper("Play List", "", menuMiscPlayList_Click);
// CONTROL+P PLAYS (9 November 2026), as in Windows Media Player; it was Alt+Shift+L, not a letter of its name.
menuMiscPlayFolder = menu_Helper("Play Media", "Control+P", MenuMiscPlayFolder_Click);
// H FOR HOMER, beside Control+Shift+L for Play List. Q meant nothing here: in
// FileDir, Q is the Quick family -- Control+Q opens a quick folder, Shift+Q
// makes a quick shortcut, Alt+Shift+Q a quick URL -- so a playback command
// wearing Q was borrowing a letter that already means something else.
// RETIRED INTO PLAY MEDIA (21 November 2026, the AV group): Play Media now plays in the Homer Player, so Homer Player
// only repeated it. Its body is homerPlayer_Helper, which Play Media calls; it is off the menu, as Mail Body is, and
// Control+Shift+H is free.
menuMiscHomerPlayer = null;
menuMiscRecordPlayback = menu_Helper("Record Playback", "Control+Shift+P", menuMiscRecordPlayback_Click);
menuMiscIterateProcesses = menu_Helper("Iterate Processes ...", "Alt+I", MenuMiscIterateProcesses_Click);
menuMiscInquireDifferences = menu_Helper("Inquire Differences ...", "Alt+Shift+I", MenuMiscInquireDifferences_Click);
menuMiscNetworkConnections = menu_Helper("Network Connections ...", "", MenuMiscNetworkConnections_Click);
// NO KEY (21 November 2026): formatting a disk is rare and cannot be undone, so it is on the Misc menu only.
menuMiscVolumeFormat = menu_Helper("Volume Format ...", "", menuMiscVolumeFormat_Click);
menuMiscWindowsControlPanel = menu_Helper("Windows Control Panel ...", "Control+Shift+W", MenuMiscWindowsControlPanel_Click);
menuMisc.DropDownItems.AddRange(new ToolStripItem[] {menuMiscConfigurationOptions, menuMiscEnvironmentVariables, menuMiscRecycleToggle, menuMiscOpenRecycleBin, menuMiscDateOrder, menuMiscReverseDateOrder, menuMiscAlphaOrder, menuMiscReverseAlphaOrder, menuMiscSizeOrder, menuMiscReverseSizeOrder, menuMiscTypeOrder, menuMiscReverseTypeOrder, menuMiscSendToWordProcessor, menuMiscSendToTextEditor, menuMiscOutputTagged, menuMiscAppendTagged, menuMiscConvertEncodingTagged, menuMiscTranslateTagged, menuMiscDescribeImages, menuMiscCheckAccessibility, menuMiscExtractTagged, menuMiscMailAttachTagged, menuMiscZipTagged, menuMiscZipTaggedThenDelete, menuMiscZipList, menuMiscUnarchiveTagged, menuMiscUnarchiveTaggedWithoutSubfolders, menuMiscUnarchiveTaggedToSameName, menuMiscUnarchivePassword, menuMiscCommandPrompt, menuMiscExplorerDir, menuMiscOpenInDbDo, menuMiscWebDownload, menuMiscSaveMainContent, menuMiscEvaluate, menuMiscConvertUnits, menuMiscStartTimer, menuMiscStopTimer, menuMiscChatWithAI, menuMiscChatAboutFile, menuMiscPlayFolder, menuMiscRecordPlayback, menuMiscIterateProcesses, menuMiscInquireDifferences, menuMiscComputerReport, menuMiscNetworkConnections, menuMiscVolumeFormat, menuMiscWindowsControlPanel, menuFilePrintTagged});
// Say Unarchive Test is made with the Misc commands, beside its Unarchive family, and shown on the Say menu.
menuQuery.DropDownItems.Add(menuMiscUnarchiveTest);

// NO WINDOW MENU (21 November 2026, Jamal's ruling, as in DbDo and EdSharp): the layout commands join the window
// commands on the File menu, before Exit, and the drive keys join Open Drive and Go to Drive. A digit or function key
// takes no trigger letter.
// RETIRED (25 November 2026, the menu review Jamal asked for): Arrange Icons, Cascade, Tile Horizontal, Tile Vertical and
// Burn to CD. The four layouts arrange windows on the screen, which a screen reader user does not see, and every window
// opens maximized; they also held four F11 keys, the version family. Burning a CD is rare work now. They stay made, with
// no key and on no menu, so the code is there for a rollback; a command on no menu is not in the Alternate Menu either.
menuWindowArrangeIcons = menu_Helper("Arrange Icons", "", menuWindowArrangeIcons_Click);
menuWindowCascade = menu_Helper("Cascade Windows", "", menuWindowCascade_Click);
menuWindowTileHorizontal = menu_Helper("Tile Horizontal", "", menuWindowTileHorizontal_Click);
menuWindowTileVertical = menu_Helper("Tile Vertical", "", menuWindowTileVertical_Click);
menuWindowDriveA = menu_Helper("Drive A", "Alt+1", menuWindowDrive_Click);
menuWindowDriveB = menu_Helper("Drive B", "Alt+2", menuWindowDrive_Click);
menuWindowDriveC = menu_Helper("Drive C", "Alt+3", menuWindowDrive_Click);
menuWindowDriveD = menu_Helper("Drive D", "Alt+4", menuWindowDrive_Click);
menuWindowDriveE = menu_Helper("Drive E", "Alt+5", menuWindowDrive_Click);
menuWindowDriveF = menu_Helper("Drive F", "Alt+6", menuWindowDrive_Click);
menuWindowDriveG = menu_Helper("Drive G", "Alt+7", menuWindowDrive_Click);
menuWindowDriveH = menu_Helper("Drive H", "Alt+8", menuWindowDrive_Click);
menuWindowDriveI = menu_Helper("Drive I", "Alt+9", menuWindowDrive_Click);
int iAt = menuFile.DropDownItems.IndexOf(menuFileGoToDrive) + 1;
foreach (ToolStripItem menuDrive in new ToolStripItem[] {menuWindowDriveI, menuWindowDriveH, menuWindowDriveG, menuWindowDriveF, menuWindowDriveE, menuWindowDriveD, menuWindowDriveC, menuWindowDriveB, menuWindowDriveA}) menuFile.DropDownItems.Insert(iAt, menuDrive);

menuHelp = menu_Helper("&Help");
menuHelpAbout = menu_Helper("About", "Alt+F1", MenuHelpAbout_Click);
menuHelpDocumentation = menu_Helper("Documentation", "F1", MenuHelpDocumentation_Click);
// THE HELP KEYS OF EVERY HOMER WINDOW (7 November 2026, help\KeyDecisions.md in the kit): Shift+F1 says what the
// focused control does and Alt+Shift+Slash says where you are, as in every dialog; History of Changes takes
// Control+Shift+F1 (was Shift+F1), which the Hotkeys document gives up, since Alt+Shift+H lists every key.
menuHelpWhatThisDoes = menu_Helper("What This Does", "Shift+F1", menuHelpWhatThisDoes_Click);
menuHelpWhereAmI = menu_Helper("Where Am I", "Control+Slash", menuHelpWhereAmI_Click);
menuHelpChangeHistory = menu_Helper("History of Changes", "Control+Shift+F1", MenuHelpChangeHistory_Click);
menuHelpPlayTutorials = menu_Helper("Play Tutorials", "Alt+F12", menuHelpPlayTutorials_Click);
menuHelpReadMe = menu_Helper("ReadMe", "Alt+Shift+F1", menuHelpReadMe_Click);
menuHelpHotkeysPage = menu_Helper("Hotkeys", "", menuHelpHotkeysPage_Click);
menuHelpKeyDescriber = menu_Helper("Key Describer Toggle", "Control+F1", MenuHelpKeyDescriber_Click);
menuHelpHotKeys = menu_Helper("Hotkey Summary", "", MenuHelpHotKeys_Click);
// BOTH KEYS SHOWN (15 November 2026): the Applications key opens it too, as /exportkeys showed.
// THE HOMER CONTEXT MENU (3 December 2026, kit 1.376.0): Shift+F10 now offers the commands that have no key, each with
// a trigger letter, the same in DbDo and EdSharp; what it opened before, the Windows context menu of the current item,
// is Windows Context Menu, with no key of its own and W in the Context Menu.
menuHelpContextMenu = menu_Helper("Context Menu", "Shift+F10 or Applications", MenuHelpContextMenu_Click);
menuHelpWindowsContextMenu = menu_Helper("Windows Context Menu ...", "", MenuHelpWindowsContextMenu_Click);
//menuHelpExplorerMenu = menu_Helper("Explorer Menu ...", "Alt+Shift+F10", MenuHelpExplorerMenu_Click);
menuHelpSendToMenu = menu_Helper("SendTo Menu ...", "Control+F10", MenuHelpSendToMenu_Click);
menuHelpAlternateMenu = menu_Helper("Alternate Menu ...", "Alt+F10", MenuHelpAlternateMenu_Click);
menuHelpElevateVersion = menu_Helper("Elevate Version", "F11", menuHelpElevateVersion_Click);
menuHelpCopyLog = menu_Helper("Copy Log", "Control+F12", MenuHelpCopyLog_Click);
// EVERY DOCUMENT ON THE HELP MENU (10 November 2026): the documents FileDir ships, each an item, as in DbDo and EdSharp.
HomerToolStripMenuItem menuHelpFrequentlyAskedQuestions = menu_Helper("Frequently Asked Questions", "", delegate(object oSender, EventArgs oArgs) { Homer.SuiteCommands.openHelp("FAQ.htm"); });
HomerToolStripMenuItem menuHelpTutorialsTranscript = menu_Helper("Tutorials Transcript", "", delegate(object oSender, EventArgs oArgs) { Homer.SuiteCommands.openHelp("Tutorials.htm"); });
HomerToolStripMenuItem menuHelpAnnouncement = menu_Helper("Announcement", "", delegate(object oSender, EventArgs oArgs) { Homer.SuiteCommands.openHelp("Announce.htm"); });
HomerToolStripMenuItem menuHelpDeveloperGuide = menu_Helper("Developer Guide", "", delegate(object oSender, EventArgs oArgs) { Homer.SuiteCommands.openHelp("Developer.htm"); });
HomerToolStripMenuItem menuHelpLicense = menu_Helper("License", "", delegate(object oSender, EventArgs oArgs) { Homer.SuiteCommands.openHelp("License.htm"); });
menuHelp.DropDownItems.AddRange(new ToolStripItem[] {menuHelpAbout, menuHelpDocumentation, menuHelpWhatThisDoes, menuHelpWhereAmI, menuHelpChangeHistory, menuHelpPlayTutorials, menuHelpReadMe, menuHelpHotkeysPage, menuHelpFrequentlyAskedQuestions, menuHelpTutorialsTranscript, menuHelpAnnouncement, menuHelpDeveloperGuide, menuHelpLicense, menuHelpKeyDescriber, menuHelpHotKeys, menuHelpContextMenu, menuHelpWindowsContextMenu, menuHelpSendToMenu, menuHelpAlternateMenu, menuHelpElevateVersion, menuHelpCopyLog});
//menuHelp.DropDownItems.AddRange(new ToolStripItem[] {menuHelpAbout, menuHelpDocumentation, menuHelpChangeHistory, menuHelpHotKeys, menuHelpContextMenu, menuHelpExplorerMenu, menuHelpSendToMenu, menuHelpAlternateMenu, menuHelpElevateVersion});

menuMain.Items.AddRange(new ToolStripItem[] {menuFile, menuEdit, menuQuery, menuNavigate, menuMisc, menuHelp});
menuMain.Dock = DockStyle.Top;
// A description still pending when the menu closes is not spoken, and the next time the menu opens its first item is
// described again (3 December 2026).
menuMain.MenuDeactivate += delegate(object oSender, EventArgs evArgs) { Homer.MenuSpeech.cancel(); LastDescription = ""; };
// No MdiWindowListItem: with no Window menu, F4 (Current Windows) lists the open windows.

StatusStrip statusBar = new StatusStrip();
statusBar.SuspendLayout();
//ToolStripStatusLabel statusLabel = new ToolStripStatusLabel("Ready");
statusLabel = new ToolStripStatusLabel("Ready");
statusLabel.AutoSize = false;
statusLabel.Width = 400;
statusBar.Items.AddRange(new ToolStripItem[] {statusLabel});
statusBar.AutoSize = true;
statusBar.Dock = DockStyle.Bottom;
statusBar.ResumeLayout(false);

//this.Controls.AddRange(new Control[] { menuMain, statusBar});
this.Controls.AddRange(new Control[] { statusBar, menuMain});
//this.AutoSize = true;
this.IsMdiContainer = true;
string sDir = App.sDefaultDir;
string sFilter = App.sDefaultFilter;
string sOrder = App.sDefaultOrder;
//if (!Directory.Exists(sDir)) sDir = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
if (!App.itemExists(sDir)) sDir = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
string[] aArgs = Environment.GetCommandLineArgs();
if (aArgs != null && aArgs.Length > 1 && aArgs[1].Length > 0) sDir = aArgs[1];
// A PATH AS GIVEN (22 November 2026): quotes, a file: url, forward slashes and %variables% are taken as the kit's
// Util.localPath takes them in a typed box.
sDir = Homer.Util.localPath(sDir);
string sZip = "";
string[] aPaths = null;
if (!Directory.Exists(sDir) && File.Exists(sDir)) {
sZip = sDir;
sDir = "";
// if (Path.GetExtension(sZip).ToLower() != ".zip") aPaths = Homer.Util.file2String(sZip).Replace("\r\n", "\n").Trim().Split('\n');
if (!testZip(sZip)) aPaths = Homer.Util.file2String(sZip).Replace("\r\n", "\n").Trim().Split('\n');
}
this.KeyPreview = true;
//Homer.LbcAsk.show(sZip, "here");
//FolderWindow mdiChild = null;
//mdiChild = new FolderWindow(this, sDir, sOrder, sFilter, sZip);
//this.Load += delegate(object sender, EventArgs e) {FolderWindow form = new FolderWindow(this, sDir, sOrder, sFilter, sZip);};
this.Load += delegate(object sender, EventArgs e) {FolderWindow mdiChild = new FolderWindow(this, sDir, sOrder, sFilter, sZip, aPaths);};
this.MainMenuStrip = menuMain;
// SHIFT+F1 ON A MENU ITEM (11 December 2026): the item's description, through the kit's MenuSpeech, which watches the
// menu's own KeyDown, a supported Windows Forms event; the Context Menu (Shift+F10) is the kit's and watches itself.
Homer.MenuSpeech.fDescribeItem = delegate(ToolStripItem oItem) {
HomerToolStripMenuItem mi = oItem as HomerToolStripMenuItem;
if (mi == null || mi.HasDropDownItems || string.IsNullOrEmpty(mi.Name)) return "";
return mi.getKeySummary()[2];
};
Homer.MenuSpeech.watchHelp(menuMain);
//this.Size = new Size(440, 600);
this.Size = new Size(600, 600);
this.WindowState = FormWindowState.Maximized;
this.StartPosition = FormStartPosition.CenterScreen;
this.Text = "FileDir";
this.ResumeLayout();
// Attach Homer's UIA live region to the top-level MDI frame so speech
// announcements have a notification source. Done once; safe before Show.
Homer.Say.attach(this);
//this.Shown += delegate(object sender, EventArgs e) { App.say(Homer.Util.stringPlural("item", mdiChild.bs.Count)); };
this.Show();
} // Frame method

void hashOrder_Helper() {
hashOrder.Clear();
if (App.DirsBeforeFiles) {
hashOrder.Add("Type desc, Name", "Alpha");
hashOrder.Add("Type desc, Name desc", "Reverse Alpha");
hashOrder.Add("Type desc, Time", "Date");
hashOrder.Add("Type desc, Time desc", "Reverse Date");
hashOrder.Add("Type desc, Size", "Size");
hashOrder.Add("Type desc, Size desc", "Reverse Size");
hashOrder.Add("Type desc, Ext", "Type");
hashOrder.Add("Type desc, Ext desc", "Reverse Type");
}
else {
hashOrder.Add("Type asc, Name", "Alpha");
hashOrder.Add("Type asc, Name desc", "Reverse Alpha");
hashOrder.Add("Type asc, Time", "Date");
hashOrder.Add("Type asc, Time desc", "Reverse Date");
hashOrder.Add("Type asc, Size", "Size");
hashOrder.Add("Type asc, Size desc", "Reverse Size");
hashOrder.Add("Type asc, Ext", "Type");
hashOrder.Add("Type asc, Ext desc", "Reverse Type");
}
foreach (FolderWindow mdiChild in this.MdiChildren) {
if (App.DirsBeforeFiles) mdiChild.sOrderText = mdiChild.sOrderText.Replace("Type asc", "Type desc");
else mdiChild.sOrderText = mdiChild.sOrderText.Replace("Type desc", "Type asc");
BindingSource bs = mdiChild.bs;
bs.Sort = mdiChild.sOrderText;
// keep focused item
if (bs.Count > 0) bs.Position = 0;
}

if (App.DirsBeforeFiles) App.sOrderText = App.sOrderText.Replace("Type asc", "Type desc");
else App.sOrderText = App.sOrderText.Replace("Type desc", "Type asc");

} // hashOrder_Helper method

HomerToolStripMenuItem menu_Helper(string sText) {
return new HomerToolStripMenuItem(sText);
} // menu_Helper method

HomerToolStripMenuItem menu_Helper(string sText, string sKeys, EventHandler eh) {
// Microsoft.VisualBasic.FileIO.FileSystem.WriteAllText(@"c:\FileDir\Program.ini", sText + "=" + sKeys + "\r\n", true);
//sText += "\t" + sKeys;
//sText += "   " + sKeys;
HomerToolStripMenuItem menuItem = new HomerToolStripMenuItem(sText, null, eh);
// A command with no key -- the timer commands since 26 September 2026 -- is
// named by its caption alone, which the menu already speaks.
// NO ACCESSIBLE NAME (3 December 2026), as in DbDo since November: a name set to the caption and key hid the access
// letter from the screen reader, which then said each item's first letter instead. The reader takes the key from
// ShortcutKeyDisplayString and the letter from the caption.
if (!String.IsNullOrEmpty(sKeys)) menuItem.ShortcutKeyDisplayString = sKeys;

// THE STATUS LINE FOR THE SELECTED ITEM (19 October 2026). Every item's Paint
// handler used to scan every item of every menu on each repaint, so opening a
// menu of forty items did forty times the whole menu bar's work. An item now
// looks only at itself: when it is the selected one, it shows its own summary.
menuItem.Paint += delegate(object oSender, PaintEventArgs e) {
if (!menuItem.Selected) return;
string[] aSummary = menuItem.getKeySummary();
string sDescription = aSummary[2];
if (sDescription != App.frame.LastDescription) {
App.frame.statusLabel.Text = sDescription;
App.frame.LastDescription = sDescription;
// HEARD AS WELL AS SHOWN (3 December 2026): the kit's MenuSpeech says the description after a pause on the item,
// queued behind the screen reader's own words for it, as DbDo does.
Homer.MenuSpeech.focused(sDescription);
}
};

return menuItem;
} // menu_Helper method

public bool abortInZip() {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild.InZip) {
App.say("Command unavailable in archive view.");
return true;
}
else return false;
} // abortInZip method

void menuFileNewFolder_Click(object sender, EventArgs e) {
string sDir = Homer.LbcAsk.input("New Folder", "Folder", "", "NewFolder").Trim();
if (sDir == "") return;
if (Directory.Exists(sDir)) App.say(sDir + " already exists!");
else {
try {
Directory.CreateDirectory(sDir);
}
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
//App.say("Cannot create " + sDir);
return;
}
}
App.say("Done!", true);

sDir = Path.GetFullPath(sDir);
App.sGoToText = sDir;
App.sOpenText = sDir;
if (Homer.Util.stringEquiv(Directory.GetCurrentDirectory(), Path.GetDirectoryName(sDir))) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
mdiChild.sGoToText = sDir;
refresh_Helper(sDir);
goTo_Helper(sDir);
}
} // menuFileNewFolder_Click method

void refreshFolder_Helper(FolderWindow mdiChild) {
//Homer.LbcAsk.show(mdiChild.Text);
string[] aTagged = getTagged();
string sPath = Path_Helper();
FolderWindow form = new FolderWindow(App.frame, "", mdiChild.sOrderText, mdiChild.sFilterText);
mdiChild.Dispose();
applyTagged(aTagged);
goTo_Helper(sPath);
} // refreshFolder_Helper method

void MenuFileRefreshFolder_Click(object sender, EventArgs e) {
if (abortInZip()) return;
App.say("Refresh folder");
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
refreshFolder_Helper(mdiChild);
} // menuFileRefreshFolder_Click method

void MenuFileNewViewCopy_Click(object sender, EventArgs e) {
if (abortInZip()) return;
App.say("New view copy");
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
DataTable tbl = mdiChild.tbl.Copy();
int i = mdiChild.bs.Position;
FolderWindow form = new FolderWindow(App.frame, "", mdiChild.sOrderText, mdiChild.sFilterText);
form.tbl = tbl;
//if (form.bs == null) Homer.LbcAsk.show("null");
//form.bs.Position = i;
} // menuFileNewViewCopy_Click method

void MenuFileNewItemCopy_Click(object sender, EventArgs e) {
if (abortInZip()) return;
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;

string sSource = Path_Helper();
string sDir = Path.GetDirectoryName(sSource);
string sTarget = Homer.Util.getUniqueName(sSource);
string sName = Path.GetFileName(sTarget);
//string sNewName = Homer.LbcAsk.input("Input", "&Name", sName);
//if (sNewName == "") return;
//string sTarget = Path.Combine(sDir, sNewName);
if (Directory.Exists(sSource)) {
App.say("New folder copy");
App.copyDirectory(sSource, sTarget, App.Recycle);
}
else if (File.Exists(sSource)) {
App.say("New file copy");
App.copyFile(sSource, sTarget, App.Recycle);
}
else {
App.say(sName + " not found!");
return;
}

refresh_Helper(sTarget);
goTo_Helper(sTarget);
} // menuFileNewItemCopy_Click method

void menuFileOpenFolder_Click(object sender, EventArgs e) {
openFolder_Helper("Open folder");
} // menuFileOpenFolder_Click method

void menuFileOpenSpecialFolder_Click(object sender, EventArgs e) {
openSpecialFolder_Helper("Open special folder");
} // menuFileOpenSpecialFolder_Click method

void menuFileGoToSpecialFolder_Click(object sender, EventArgs e) {
openSpecialFolder_Helper("Go to special folder");
} // menuFileGoToSpecialFolder_Click method

void openSpecialFolder_Helper(string sLabel) {
App.say(sLabel);
bool bOpen = sLabel.StartsWith("Open") ? true : false;

string sDir = Homer.LbcAsk.pickSpecialFolder();
if (sDir.Length == 0) return;
if (!Directory.Exists(sDir)) {
App.say("Folder " + sDir + " not found!");
return;
}

if (bOpen) App.sOpenText = sDir;
else {
App.sGoToText = sDir;
FolderWindow mdiChild = (FolderWindow) App.frame.ActiveMdiChild;
if (mdiChild != null) mdiChild.Dispose();
}

activate_Helper(sDir);
} // openSpecialFolder_Helper method


void menuFileGoToFolder_Click(object sender, EventArgs e) {
openFolder_Helper("Go to folder");
} // menuFileGoToFolder_Click method

void openFolder_Helper(string sLabel) {
App.say(sLabel);
bool bOpen = sLabel.StartsWith("Open") ? true : false;
string sDefaultDir;
if (bOpen)sDefaultDir = App.sOpenText;
else sDefaultDir = App.sGoToText;

// ANY PATH AS PEOPLE HAVE IT (22 November 2026, Jamal's request). The kit's folder box now takes a file: url from a
// browser (file:///C:/Program%20Files/ScanMaster/help/), forward slashes, quotes and %variables%, and the path of a
// file: it returns the file's folder, and LbcAsk.sTypedFile names the file, so the cursor lands on it below.
string sDir = Homer.LbcAsk.directoryDialog(bOpen ? "Open Folder" : "Go to Folder", "Folder", sDefaultDir).Trim();
if (sDir.Length == 0) return;
string sLandOn = Homer.LbcAsk.sTypedFile;
if (!Directory.Exists(sDir)) {
App.say("Folder " + sDir + " not found!");
return;
}

if (bOpen) App.sOpenText = sDir;
else {
App.sGoToText = sDir;
FolderWindow mdiChild = (FolderWindow) App.frame.ActiveMdiChild;
if (mdiChild != null) mdiChild.Dispose();
}

activate_Helper(sDir);
if (sLandOn.Length > 0 && File.Exists(sLandOn)) goTo_Helper(sLandOn);
} // openFolder_Helper method

void menuFileOpenDrive_Click(object sender, EventArgs e) {
openDrive_Helper("Open drive");
} // menuFileOpenDrive_Click method

void menuFileGoToDrive_Click(object sender, EventArgs e) {
openDrive_Helper("Go to drive");
} // menuFileGoToDrive_Click method

// SHIFT+F1 HELPERS FOR PICK LISTS (10 December 2026, Jamal: "Shift+F1 ... gives information about that specific
// item"). The kit describes a path, a drive, a context menu's action and a Send To target by itself; this adds what
// only FileDir knows.

// folderHint_Helper: a list of folder names standing for whole paths: the path, then what the kit says of it.
Func<string, string> folderHint_Helper(string[] aNames, string[] aPaths) {
Func<string, string> fPath = Homer.LbcHints.valuesHint(aNames, aPaths);
return delegate(string sItem) {
int iAt = Array.IndexOf(aNames, sItem);
string sPath = iAt >= 0 && iAt < aPaths.Length ? aPaths[iAt] : "";
string sHint = fPath(sItem);
return sPath.Length == 0 ? sHint : sPath + (sHint.Length > 0 ? ". " + sHint : "");
};
}

void openDrive_Helper(string sLabel) {
App.say(sLabel);
bool bOpen = sLabel.StartsWith("Open") ? true : false;

string sName = "";
string sNameList = "";
//string[] aNames = Environment.GetLogicalDrives();
DriveInfo[] allDrives = DriveInfo.GetDrives();
foreach (DriveInfo d in allDrives){
sName = d.Name.Substring(0, 1);
sName += "\t" + d.DriveType;
if (d.IsReady && d.VolumeLabel != "") sName += "\t" + d.VolumeLabel;
sNameList += sName + "\n";
}
string[] aNames = sNameList.Trim().Split('\n');
sName = Homer.LbcAsk.listDialog("Pick", "", aNames, true, 0);
if (sName.Length == 0) return;

string sDir = sName.Substring(0, 1) + ":";
DriveInfo drive = new DriveInfo(sDir);
if (!drive.IsReady) {
App.say("Drive not ready.");
return;
}

App.SetDrive(sDir);
sDir = Directory.GetCurrentDirectory();

if (bOpen) App.sOpenText = sDir;
else {
App.sGoToText = sDir;
FolderWindow mdiChild = (FolderWindow) App.frame.ActiveMdiChild;
if (mdiChild != null) mdiChild.Dispose();
}

activate_Helper(sDir);
} // openDrive_Helper method

void menuFileOpenVirtualFolder_Click(object sender, EventArgs e) {
openVirtualFolder_Helper("Open virtual folder");
} // menuFileOpenVirtualFolder_Click method

void menuFileGoToVirtualFolder_Click(object sender, EventArgs e) {
openVirtualFolder_Helper("Go to virtual folder");
} // menuFileGoToVirtualFolder_Click method

void openVirtualFolder_Helper(string sLabel) {
App.say(sLabel);
bool bOpen = sLabel.StartsWith("Open") ? true : false;
string sDefaultDir;
if (bOpen)sDefaultDir = App.sOpenText;
else sDefaultDir = App.sGoToText;

string sFilter = "";
string sFile = Homer.LbcAsk.openFileDialog("", App.sVirtualFolder, sFilter, 0);
if (sFile.Length == 0) return;

App.sVirtualFolder = sFile;
string sPaths = Homer.Util.file2String(sFile);
string[] aPaths = sPaths.Replace("\r\n", "\n").Trim().Split('\n');

if (!bOpen) {
FolderWindow mdiChild = (FolderWindow) App.frame.ActiveMdiChild;
if (mdiChild != null) mdiChild.Dispose();
}

Frame frame = this;
string sDir = "";
string sOrder = "";
sFilter = "";
string sZip = sFile;
new FolderWindow(frame, sDir, sOrder, sFilter, sZip, aPaths);
} // openVirtualFolder_Helper method

void MenuFileParentFolder_Click(object sender, EventArgs e) {
if (abortInZip()) return;
App.say("Parent folder");
string sDefaultDir = Directory.GetCurrentDirectory();
string sDir = Path.GetDirectoryName(sDefaultDir);
//if (sDir.Length == 0) return;
if (Directory.Exists(sDir)) {
App.sGoToText = sDefaultDir;
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
if (mdiChild != null) mdiChild.Dispose();
FolderWindow form = new FolderWindow(App.frame, sDir, App.sOrderText, App.sFilterText);
}
else App.say("No parent folder.");
} // menuFileOpenParentFolder_Click method

void goTo_Helper(string sPath) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
DataView view = mdiChild.tbl.DefaultView;
for (int i = 0; i < view.Count; i++) {
//if ((string) view[i]["Path"] == sPath) {
if (Homer.Util.stringEquiv((string) view[i]["Path"], sPath)) {
mdiChild.bs.Position = i;
return;
}
}
} // goTo_Helper method

void parentFolder_Helper(string sLabel, bool bCloseWindow) {
App.say(sLabel);
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
DataView view = mdiChild.tbl.DefaultView;
int i = mdiChild.bs.Position;
string sPath = "";
if (i >= 0) {
sPath = (string) view[i]["Path"];
sPath = Path.GetDirectoryName(sPath);
}

string sDir = Directory.GetCurrentDirectory();
if (mdiChild.InZip) sPath = mdiChild.Text;
else {
sPath = sDir;
sDir = Path.GetDirectoryName(sDir);
}

if (Directory.Exists(sDir)) {
App.sGoToText = sDir;
if (mdiChild != null && bCloseWindow) {
//App.say("Closing");
mdiChild.Dispose();
}
//FolderWindow form = new FolderWindow(App.frame, sDir, App.sOrderText, App.sFilterText);
activate_Helper(sDir);
goTo_Helper(sPath);
}
else App.say("No parent folder.");
} // parentFolder_Helper method

void menuFileOpenParentFolder_Click(object sender, EventArgs e) {
parentFolder_Helper("Open parent folder", false);
} // menuFileOpenParentFolder_Click method

void menuFileGoToParentFolder_Click(object sender, EventArgs e) {
parentFolder_Helper("Go to parent folder", true);
} // menuFileGoToParentFolder_Click method

void menuFileComeUpLevel_Click(object sender, EventArgs e) {
parentFolder_Helper("Come up level", true);
} // menuFileComeUpLevel_Click method

void rootFolder_Helper(string sLabel, bool bCloseWindow) {
App.say(sLabel);
string sDefaultDir = Directory.GetCurrentDirectory();
string sDir = sDefaultDir.Substring(0, 3);
//string sDir = Path.GetRootName(sDefaultDir);
//if (sDir.Length == 0) return;
if (Directory.Exists(sDir)) {
App.sGoToText = sDir;
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild != null && bCloseWindow) {
//App.say("Closing");
mdiChild.Dispose();
}
//FolderWindow form = new FolderWindow(App.frame, sDir, App.sOrderText, App.sFilterText);
activate_Helper(sDir);
}
else App.say("No root folder.");
} // rootFolder_Helper method

void menuFileOpenRootFolder_Click(object sender, EventArgs e) {
rootFolder_Helper("Open root folder", false);
} // menuFileOpenRootFolder_Click method

void menuFileGoToRootFolder_Click(object sender, EventArgs e) {
rootFolder_Helper("Go to root folder", true);
} // menuFileGoToRootFolder_Click method

public void activateLink(string sLink) {
object o = Homer.Util.createObject("WScript.Shell");
o = Homer.Util.callMethod(o, "CreateShortcut", new string[] {sLink});
string sTarget = (string) Homer.Util.getProperty(o, "TargetPath");
if (Directory.Exists(sTarget)) { 
App.say("Open");
activate_Helper(sTarget);
}
else {
try {
//Process.Start(sLink);
//Homer.Util.run(Homer.Util.stringQuote(sLink));
App.say("Run");
Homer.Util.shellDefault(sLink);
}
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
}
}
} // activateLink method

// showFileInFolder: open a file's folder and select the file, or say why not.
public void showFileInFolder(string sPath) {
string sDir = Path.GetDirectoryName(Path.GetFullPath(sPath));
activate_Helper(sDir);
FolderWindow mdiChild = getActiveChild();
if (mdiChild == null) return;
DataView view = mdiChild.tbl.DefaultView;
for (int i = 0; i < view.Count; i++) {
if (Homer.Util.stringEquiv((string) view[i]["Path"], Path.GetFullPath(sPath))) { mdiChild.bs.Position = i; return; }
}
App.say(Path.GetFileName(sPath) + " is not shown in this folder's list.", true);
} // showFileInFolder method

public void activate_Helper(string sPath) {
string sDir = "";
string sZip = "";
sPath = sPath.Trim('"');
if (Directory.Exists(sPath)) sDir = sPath;
else if (File.Exists(sPath)) sZip = sPath;
else return;
activate_Helper(sDir, sZip);
} // activate_Helper method

public void activate_Helper(string sDir, string sZip) {
string[] aPaths = null;
string sExt = Path.GetExtension(sZip).ToLower();
string sTitle = "";
if (sZip == "") {
if (sDir.EndsWith(":")) sDir = App.GetDirectory(sDir);
else sDir = Path.GetFullPath(sDir);
sTitle = sDir;
}
// else if (sExt == ".zip") {
else if (testZip(sZip)) {
// else if (sExt != "txt") {
sZip = Path.GetFullPath(sZip);
sTitle = sZip;
}
else {
sZip = Path.GetFullPath(sZip);
sTitle = "Virtual " + sZip;
aPaths = Homer.Util.file2String(sZip).Replace("\r\n", "\n").Trim().Split('\n');
}

object[] mdiChildren = App.frame.MdiChildren;
foreach (FolderWindow mdiChild in mdiChildren) {
//if (mdiChild.Text == sTitle) {
if (Homer.Util.stringEquiv(mdiChild.Text, sTitle)) {
App.say("returning");
mdiChild.Activate();
refreshFolder_Helper(mdiChild);
// THE VISIT THAT WAS BEING LOST. Returning to a folder that already has a
// window never reached the FolderWindow constructor, so nothing was recorded --
// which is why the Quick folder, reached twice, appeared in the history once.
App.recordVisit(sZip == "" ? sDir : sZip);
return;
}
}
//FolderWindow form = new FolderWindow(App.frame, sDir, App.sOrderText, App.sFilterText, sZip);
string sFilter = "";
FolderWindow form = new FolderWindow(App.frame, sDir, App.sOrderText, sFilter, sZip, aPaths);
} // activate_Helper method

void openQuickFolder_Helper(string sLabel) {
App.say(sLabel);
bool bOpen = sLabel.StartsWith("Open") ? true : false;

string sDir = Path.Combine(App.sDataDir, "Quick");
if (!bOpen) {
FolderWindow mdiChild = (FolderWindow) App.frame.ActiveMdiChild;
if (mdiChild != null) mdiChild.Dispose();
}

activate_Helper(sDir);
} // openQuickFolder_Helper method

void menuFileOpenQuickFolder_Click(object sender, EventArgs e) {
openQuickFolder_Helper("Open quick folder");
} // menuFileOpenQuickFolder_Click method

void menuFileGoToQuickFolder_Click(object sender, EventArgs e) {
openQuickFolder_Helper("Go to quick folder");
} // menuFileGoToQuickFolder_Click method

string quickName_Helper(string sName, string sExtension, out string sError) {
// A name typed by a person turned into a file name Windows will accept.
//
// Neither Quick command checked this. A page called "Q: what now?" or a file
// called "report: final.docx" produced a path Windows refuses, and what the
// person got was a raw .NET exception about an illegal character. An empty name
// was worse: it made a file called ".lnk", which is invisible in the list and
// impossible to pick.
//
// The same punctuation rule as Rename to Identify Content: dashes, commas,
// periods, parentheses and apostrophes are kept because they occur in real
// titles, and every run of anything else becomes one space.
sError = "";
if (sName == null) sName = "";
StringBuilder sb = new StringBuilder(sName.Length);
bool bPendingSpace = false;
foreach (char c in sName) {
bool bKeep = Char.IsLetterOrDigit(c)
|| c == '-' || c == ',' || c == '.' || c == '(' || c == ')' || c == '\'' || c == '_';
if (bKeep) {
if (bPendingSpace && sb.Length > 0) sb.Append(' ');
bPendingSpace = false;
sb.Append(c);
}
else bPendingSpace = true;
}
// Windows keeps no name ending in a period or a space.
string sClean = sb.ToString().Trim().TrimEnd(new char[] {'.', ' '});
if (sClean.Length == 0) {
sError = "that name has nothing in it Windows can use";
return "";
}
// The old device names are still reserved, and a file called CON cannot be
// created however it is spelled.
string sStem = sClean.Split('.')[0].ToUpper();
foreach (string sDevice in new string[] {"CON", "PRN", "AUX", "NUL",
"COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
"LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9"}) {
if (sStem == sDevice) {
sError = sClean + " is a name Windows reserves for a device";
return "";
}
}
// Room for the folder, the extension and a number if one is needed.
if (sClean.Length > 100) sClean = sClean.Substring(0, 100).TrimEnd(new char[] {'.', ' ', '-', ','});
return sClean + sExtension;
} // quickName_Helper method

void menuFileQuickShortcut_Click(object sender, EventArgs e) {
if (abortInZip()) return;
App.say("Quick shortcut");
string sDir = Path.Combine(App.sDataDir, "Quick");
string sPath = Path_Helper();
string sName = Path.GetFileName(sPath);
//sName = Homer.LbcAsk.input("Input", "&Name", sName).Trim();
//if (sName == "") return;
string[] aFields = {"&Name", "&Path"};
string[] aValues = {sName, sPath};
ArrayList list = Homer.LbcAsk.fieldDialog("Fields", aFields, aValues);
if (list.Count == 0) return;

sName = ((string) list[0]).Trim();
sPath = ((string) list[1]).Trim();
if (!App.itemExists(sPath)) {
// A shortcut to something that is not there is a shortcut to nothing, and the
// mistake is far easier to see now than the next time the link is followed.
Homer.LbcAsk.show(sPath + "\r\n\r\nis not a file or folder, so there is nothing to make a shortcut to.", "Quick Shortcut");
return;
}
string sError;
string sLeaf = quickName_Helper(sName, ".lnk", out sError);
if (sLeaf.Length == 0) {
Homer.LbcAsk.show("The shortcut could not be named: " + sError + ".", "Quick Shortcut");
return;
}
if (!Directory.Exists(sDir)) Directory.CreateDirectory(sDir);
string sLink = Path.Combine(sDir, sLeaf);
if (File.Exists(sLink)) File.Delete(sLink);

try {
Homer.Util.path2Link(sPath, sLink);
}
catch (Exception ex) {
Homer.LbcAsk.show("The shortcut could not be created.\r\n\r\n" + ex.Message, "Quick Shortcut");
return;
}
if (File.Exists(sLink)) App.say(sLeaf + " added to the Quick folder.", true);
else Homer.LbcAsk.show("The shortcut could not be created.", "Quick Shortcut");
} // menuFileQuickShortcut_Click method

void menuFileQuickURL_Click(object sender, EventArgs e) {
// The address and title used to come from WebGet.exe, an external helper that
// scraped Internet Explorer's address bar.  Internet Explorer is gone, so the
// clipboard is the source: copy a link in any browser, then run this command.
// Both fields stay editable, so nothing is lost when the clipboard holds no URL.
string sAddress = Homer.Util.getUrl();
string sTitle = "";
if (sAddress.Length > 0) {
try {
Uri uri = new Uri(sAddress);
sTitle = uri.Host;
if (sTitle.StartsWith("www.", StringComparison.OrdinalIgnoreCase)) sTitle = sTitle.Substring(4);
}
catch { sTitle = ""; }
}
string sDir = Path.Combine(App.sDataDir, "Quick");
string sName = sTitle;
//sName = Homer.LbcAsk.input("Input", "&Name", sName).Trim();
//if (sName == "") return;
string[] aFields = {"&Name", "&Address"};
string[] aValues = {sName, sAddress};
ArrayList list = Homer.LbcAsk.fieldDialog("Fields", aFields, aValues);
if (list.Count == 0) return;

sName = ((string) list[0]).Trim();
sAddress = ((string) list[1]).Trim();
if (sAddress.Length == 0) {
// A .url file with no address in it opens nothing, and the file would sit in
// the Quick folder looking like a link for ever.
Homer.LbcAsk.show("No address was given, so there is nothing to link to.\r\n\r\n"
+ "Copy a link in your browser and run this command again, and the address fills itself in.", "Quick URL");
return;
}
// A bare host is what a person pastes half the time, and Windows will not
// follow it without a scheme.
if (sAddress.IndexOf("://", StringComparison.Ordinal) < 0)
sAddress = "https://" + sAddress;
string sError;
string sLeaf = quickName_Helper(sName, ".url", out sError);
if (sLeaf.Length == 0) {
Homer.LbcAsk.show("The link could not be named: " + sError + ".", "Quick URL");
return;
}
if (!Directory.Exists(sDir)) Directory.CreateDirectory(sDir);
string sURL = Path.Combine(sDir, sLeaf);
if (File.Exists(sURL)) File.Delete(sURL);
App.writeValue(sURL, "InternetShortcut", "URL", sAddress);
if (File.Exists(sURL)) App.say(sLeaf + " added to the Quick folder.", true);
else Homer.LbcAsk.show("The link could not be created in " + sDir + ".", "Quick URL");
} // menuFileQuickURL_Click method

void menuFileFind_Click(object sender, EventArgs e) {
if (abortInZip()) return;
App.say("File find");
string[] aNames = null;
string[] aPaths = null;
int iIndex = -1;
string sPath = "";
string sName = "";
string sPathList = "";
string sNameList = "";

string sDir = Directory.GetCurrentDirectory();
string sText = App.sFileFindText;
string sFilter = App.sFileFindFilterText;
string sFieldList = "&Text\t&Filter";
string sValueList = sText + "\t" + sFilter;
string[] aFields = sFieldList.Split('\t');
string[] aValues = sValueList.Split('\t');
ArrayList sResultList = Homer.LbcAsk.fieldDialog("Fields", aFields, aValues);
if (sResultList.Count == 0) return;

sText = (string) sResultList[0];
sFilter = (string) sResultList[1];
if (sDir == App.sFileFindDir && sText == App.sFileFindText && sFilter == App.sFileFindFilterText) {
App.say("Repeat search");
aNames = App.aFileFind;
iIndex = App.iFileFind + 1;
if (iIndex == -1) iIndex = 0;
}
else {
App.say("Please wait");
ReadOnlyCollection<string> oPaths = null;
if (sText == "") oPaths = App.getFiles(sDir, sFilter);
else oPaths = App.findInFiles(sDir, sText, sFilter);
if (oPaths.Count == 0) {
App.say("No files found.");
return;
}
foreach (string s in oPaths) {
sPathList += s + "\n";
sName = s.Substring(sDir.Length + 1);
sNameList += sName + "\n";
}
aPaths = sPathList.Trim().Split('\n');
aNames = sNameList.Trim().Split('\n');
iIndex = 0;
}

App.sFileFindText = sText;
App.sFileFindFilterText = sFilter;
//Homer.LbcAsk.show(App.sFileFindText, App.sFileFindFilterText);
// SHIFT+F1 ON A FOUND FILE (10 December 2026): its size and when it changed, from its path.
sName = Homer.LbcAsk.listDialog("Pick", "", aNames, true, iIndex, Homer.LbcHints.valuesHint(aNames, aPaths));
if (sName.Length == 0) return;

int iName = Array.IndexOf(aNames, sName);
App.sFileFindDir = sDir;
App.aFileFind = aNames;
App.iFileFind = iName;
sPath = aPaths[iName];
//sPath = Path.GetFullPath(sPath);
sDir = Path.GetDirectoryName(sPath);
if (sDir.Length == 0) return;
if (Directory.Exists(sDir)) {
App.sOpenText = sDir;
//FolderWindow form = new FolderWindow(App.frame, sDir, App.sOrderText, App.sFilterText);
activate_Helper(sDir);
//Homer.LbcAsk.show(App.iFileFind, sPath);
goTo_Helper(sPath);
}
else App.say("Folder " + sDir + " not found!");
} // menuFileFind_Click method

void menuFileProperties_Click(object sender, EventArgs e) {
if (abortInZip()) return;
App.say("Properties");
string sPath = Path_Helper();
Homer.Util.properties(sPath);
} // menuFileProperties_Click method

void item_Helper(string sLabel, bool bCloseWindow) {
bool bZip = false;
item_Helper(sLabel, bCloseWindow, bZip);
} // item_Helper method

void item_Helper(string sLabel, bool bCloseWindow, bool bZip) {
//App.say("Run");
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
// App.say(sLabel);
int i = mdiChild.bs.Position;
string sPath = (string) mdiChild.tbl.DefaultView[i]["Path"];
if (mdiChild.InZip) {
string sZip = mdiChild.Text;
string sDir = Path.GetTempFileName();
App.lsTempFile.Add(sDir);
sDir = Path.GetDirectoryName(sDir);
string sTarget = zipEntry2Dir(sZip, sPath, sDir);
// Clipboard.SetText(sTarget);
App.lsTempFile.Add(sTarget);
//Process.Start(sTarget);
App.say("Run");
App.say("With temp file");
Homer.Util.shellDefault(sTarget);
}
else if (Directory.Exists(sPath)) {
//mdiChild.Text = path;
//FolderWindow.fillTable(mdiChild.bs, mdiChild.tbl, path);
if (bCloseWindow) mdiChild.Dispose();
string sDir = sPath;
App.say(sLabel);
activate_Helper(sDir);
}
else if (File.Exists(sPath)) {
// if (App.bZipOpener && Homer.Util.stringEquiv(".zip", Path.GetExtension(sPath)) && App.frame.testZip(sPath)) {
// if (!bCloseWindow && App.bZipOpener && App.frame.testZip(sPath)) {
if (bZip && App.bZipOpener && !Homer.Util.stringEquiv(sLabel, "Run")) {
// Homer.LbcAsk.show("here");
// if (App.bZipOpener && !Homer.Util.stringEquiv(".txt", Path.GetExtension(sPath))){
string sDir = "";
string sZip = sPath;
App.say(sLabel);
activate_Helper(sDir, sZip);
}
else if (Homer.Util.stringEquiv(".lnk", Path.GetExtension(sPath))) {
activateLink(sPath);
}
//else Process.Start(sPath);
//else Lbc.Open(sPath);
//else Lbc.ShellExecute("Open", sPath);
else { 
App.say("Run");
Homer.Util.shellDefault(sPath);
//else Homer.LbcAsk.show(Homer.Util.shellDefault(sPath));
//else Homer.Util.run("cmd.exe /c " + Homer.Util.stringQuote(sPath));
}
}
else {
string sName = Path.GetFileName(sPath);
App.say(sName + " not found!");
}
} // item_Helper method

void MenuFileOpenItem_Click(object sender, EventArgs e) {
item_Helper("Open", false);
} // menuFileOpenItem_Click method

void MenuFileGoToItem_Click(object sender, EventArgs e) {
item_Helper("Go to", true);
} // menuFileGoToItem_Click method

void menuFilePrintTagged_Click(object sender, EventArgs e) {
if (abortInZip()) return;
App.say("Print");
string[] aDirs, aFiles;
string[] aPaths = list_Helper(out aDirs, out aFiles, 1);
if (aPaths.Length == 0) return; // nothing to act on, or Cancel in Marked or Current
if (Homer.LbcAsk.confirmDialog("Confirm", "Sure?", "Y") != "Y") return;
Process process = new Process();
process.StartInfo.Verb = "Print";
process.StartInfo.CreateNoWindow = true;

foreach (string sPath in aPaths) {
string sName = Path.GetFileName(sPath);
App.say(sName);
if (Directory.Exists(sPath)) {
App.say("Skipping folder " + sName);
continue;
}
else if (File.Exists(sPath)) {
process.StartInfo.FileName = sPath;
try {
process.Start();
//Lbc.ShellExecute("Print", sPath);
}
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
return;
}
}
else App.say(sName + " not found!");
}
App.say("Done!", true);
} // menuFilePrintTagged_Click method

// ------- THE F6 FAMILY (19 October 2026) -------
// The suite's levels of next and previous (help\HomerSuite.md): Control+Tab moves between
// windows; Control+F6 between the things inside a window in a fixed order -- here the folders
// beside this one, by name; Alt+F6 between them in the order last visited; F6 between the parts
// of the current thing -- here the folders and the files in the list. Each says where it landed.
void menuNavigateNextPart_Click(object sender, EventArgs e) { navigatePart_Helper(); }
void menuNavigatePreviousPart_Click(object sender, EventArgs e) { navigatePart_Helper(); }
void menuNavigateNextSiblingFolder_Click(object sender, EventArgs e) { siblingFolder_Helper(1); }
void menuNavigatePreviousSiblingFolder_Click(object sender, EventArgs e) { siblingFolder_Helper(-1); }
void menuNavigateNextVisitedFolder_Click(object sender, EventArgs e) { visitedFolder_Helper(1); }
void menuNavigatePreviousVisitedFolder_Click(object sender, EventArgs e) { visitedFolder_Helper(-1); }

// navigatePart_Helper: from a folder to the first file, or from a file to the first folder. With
// two parts, Next Part and Previous Part arrive at the same place.
void navigatePart_Helper() {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
DataView view = mdiChild.tbl.DefaultView;
if (view.Count == 0) return;
int iAt = mdiChild.bs.Position;
if (iAt < 0 || iAt >= view.Count) iAt = 0;
bool bFolderNow = (char) view[iAt]["Type"] == '\\';
for (int i = 0; i < view.Count; i++) {
if (((char) view[i]["Type"] == '\\') != bFolderNow) {
App.say(bFolderNow ? "Files" : "Folders");
mdiChild.bs.Position = i;
return;
}
}
App.say(bFolderNow ? "No files here" : "No folders here", true);
} // navigatePart_Helper method

// siblingFolder_Helper: the next or previous folder beside this one in its parent, by name,
// wrapping at the ends. A folder both hidden and system is passed over, as Explorer does.
void siblingFolder_Helper(int iStep) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
string sDir = mdiChild.Text.TrimEnd(Path.DirectorySeparatorChar);
string sParent = "";
try { sParent = Path.GetDirectoryName(sDir) ?? ""; } catch (Exception) { }
if (sParent.Length == 0 || !Directory.Exists(sParent)) { App.say("No folder beside this one.", true); return; }
List<string> lsDirs = new List<string>();
try {
foreach (string sOne in Directory.GetDirectories(sParent)) {
FileAttributes iAttr;
try { iAttr = File.GetAttributes(sOne); } catch (Exception) { continue; }
if ((iAttr & FileAttributes.Hidden) != 0 && (iAttr & FileAttributes.System) != 0) continue;
lsDirs.Add(sOne);
}
}
catch (Exception oError) { App.say("Its folder cannot be read: " + oError.Message, true); return; }
lsDirs.Sort(StringComparer.OrdinalIgnoreCase);
int iAt = -1;
for (int i = 0; i < lsDirs.Count; i++) if (Homer.Util.stringEquiv(lsDirs[i].TrimEnd(Path.DirectorySeparatorChar), sDir)) iAt = i;
if (iAt < 0 || lsDirs.Count < 2) { App.say("No folder beside this one.", true); return; }
string sWant = lsDirs[(iAt + iStep + lsDirs.Count) % lsDirs.Count];
App.say(Path.GetFileName(sWant));
activate_Helper(sWant);
} // siblingFolder_Helper method

// visitedFolder_Helper: the folders visited, newest first, walked one at a time and wrapping.
// The arrival is marked as a replay, as Go Back's is, so the order does not change under you and
// pressing again keeps moving through the same list.
void visitedFolder_Helper(int iStep) {
string[] aDirs = App.recentDistinct();
int iCount = aDirs.Length;
if (iCount < 2) { App.say("No other visited folder.", true); return; }
FolderWindow mdiChild = App.frame.getActiveChild();
string sNow = mdiChild == null ? "" : mdiChild.Text;
int iAt = -1;
for (int i = 0; i < iCount; i++) if (Homer.Util.stringEquiv(aDirs[i].TrimEnd(Path.DirectorySeparatorChar), sNow.TrimEnd(Path.DirectorySeparatorChar))) iAt = i;
int iWant = iAt < 0 ? (iStep > 0 ? 0 : iCount - 1) : iAt;
for (int iTry = 0; iTry < iCount; iTry++) {
if (iAt >= 0 || iTry > 0) iWant = ((iWant + iStep) % iCount + iCount) % iCount;
if (iWant != iAt && App.itemExists(aDirs[iWant])) break;
}
if (iWant == iAt || !App.itemExists(aDirs[iWant])) { App.say("No other visited folder that still exists.", true); return; }
string sPath = aDirs[iWant];
App.say(sPath.EndsWith(@":\") ? sPath : Path.GetFileName(sPath.TrimEnd(Path.DirectorySeparatorChar)));
App.bReplaying = true;
try { activate_Helper(sPath); }
finally { App.bReplaying = false; }
} // visitedFolder_Helper method

void MenuFileGoBack_Click(object sender, EventArgs e) {
// The folder visited before this one.
//
// Alt+LeftArrow and Alt+RightArrow used to be second keys for Previous and Next
// Window, which is not what those keys mean anywhere else and not what anyone
// reaches for them expecting. Window cycling keeps Control+Tab and
// Control+Shift+Tab, which is where it belongs.
goHistory_Helper(-1, "back");
} // MenuFileGoBack_Click method

void MenuFileGoForward_Click(object sender, EventArgs e) {
goHistory_Helper(1, "forward");
} // MenuFileGoForward_Click method

void goHistory_Helper(int iStep, string sWay) {
// Move one place along the history and go there, through the kit's WindowHistory: a folder closed since the visit is
// opened again, and one deleted, or on a drive unplugged, is stepped over.
Homer.WindowHistory.go(iStep,
delegate(string sPath) { return App.itemExists(sPath); },
delegate(string sPath) {
App.say(Path.GetFileName(sPath.TrimEnd(Path.DirectorySeparatorChar)));
activate_Helper(sPath);
return true;
},
"folder");
} // goHistory_Helper method

void menuFileRecentFolders_Click(object sender, EventArgs e) {
string sButton = Homer.LbcAsk.choose("Choose", "", new string[] {"&Folders", "&Shortcuts"}, 0);
if (sButton.Length == 0) return;

sButton = sButton.Replace("&", "");
string[] aNames, aDirs;
string sName, sResult = "";

if (sButton == "Folders") {
// App.say("Recent folders");
aDirs = App.recentDistinct();
Array.Reverse(aDirs);
aNames = new string[aDirs.Length];
for (int i = 0; i < aNames.Length; i++) aNames[i] = (aDirs[i].EndsWith(@":\") ? aDirs[i] : Path.GetFileName(aDirs[i]));
//Array.Sort(aDirs, aNames);
// Shift+F1 on a recent folder: its whole path, then what it holds and when it changed (10 December 2026).
sName = Homer.LbcAsk.listDialog("Pick", "", aNames, true, 0, folderHint_Helper(aNames, aDirs));
if (sName.Length == 0) return;

int iName = Array.IndexOf(aNames, sName);
sResult = aDirs[iName];
activate_Helper(sResult);
return;
} // if

// App.say("Recent shortcuts");
string sDir = Environment.GetFolderPath(Environment.SpecialFolder.Recent);
DirectoryInfo di = new DirectoryInfo(sDir);
//FileSystemInfo[] aPathInfos = di.GetFileSystemInfos();
FileSystemInfo[] aPathInfos = di.GetFiles();
CompareFileSystemInfo compare = new CompareFileSystemInfo();
Array.Sort(aPathInfos, compare);
Array.Reverse(aPathInfos);
string sPath = "";
sName = "";
string sPathList = "\n";
string sNameList = "\n";
//StringBuilder buildNameList = new StringBuilder();
//StringBuilder buildPathList = new StringBuilder();

string s = @" \(\d+\)\.lnk$";
Regex rx = new Regex(s, RegexOptions.Compiled | RegexOptions.IgnoreCase);
int j = 1;
foreach (FileSystemInfo fs in aPathInfos) {
sName = rx.Replace(fs.Name, ".lnk");
if (sNameList.Contains("\n" + sName + "\n")) continue;
sNameList += Path.GetFileNameWithoutExtension(sName) + "\n";
sPathList += fs.FullName + "\n";
// if (j == 100) break;
j++;
}
string[]aPaths = sPathList.Trim().Split('\n');
aNames = sNameList.Trim().Split('\n');
sName = Homer.LbcAsk.listDialog("Pick", "", aNames, false, 0, Homer.LbcHints.valuesHint(aNames, aPaths));
if (sName == "") return;

int iIndex = Array.IndexOf(aNames, sName);
sPath = aPaths[iIndex];
activateLink(sPath);
} // menuFileRecentFolders_Click method

void menuFileWindowToggle_Click(object sender, EventArgs e) {
FolderWindow mdiChild = (FolderWindow) App.frame.ActiveMdiChild;
string sDir = "";
string sPrevDir = "";
if (mdiChild != null) sDir = mdiChild.Text;
bool bFound = false;
for (int i = App.lsRecentDirs.Count - 1; i >=0; i--) {
sPrevDir = App.lsRecentDirs[i];
if (!Homer.Util.stringEquiv(sDir, sPrevDir)) {
bFound = true;
break;
}
}
if (!bFound) {
App.say("No previous window.");
return;
}

activate_Helper(sPrevDir);
} // menuFileWindowToggle_Click method

void menuFileCurrentWindows_Click(object sender, EventArgs e) {
object[] mdiChildren = App.frame.MdiChildren;
string sTitleList = "";
foreach (FolderWindow mdiChild in mdiChildren) {
sTitleList += mdiChild.Text + "\n";
}
string[] aTitles = sTitleList.Trim().Split('\n');
string[] aNames = new string[aTitles.Length];
for (int i = 0; i < aNames.Length; i++) aNames[i] = (aTitles[i].EndsWith(@":\") ? aTitles[i] : Path.GetFileName(aTitles[i]));
Array.Sort(aTitles, aNames);
// Shift+F1 on a window: the folder it shows, then what that folder holds (10 December 2026).
string sName = Homer.LbcAsk.listDialog("Pick", "", aNames, true, 0, folderHint_Helper(aNames, aTitles));
//string sName = Lbc.Pick("Pick", aNames, true, 0);
if (sName == "") return;
int iName = Array.IndexOf(aNames, sName);
string sTitle = aTitles[iName];
activate_Helper(sTitle);
} // menuFileCurrentWindows_Click method

void MenuFileNextWindow_Click(object sender, EventArgs e) {
// THE KIT'S WINDOW FAMILY (5 November 2026): Homer.MdiWindows, the same code for every Homer app's windows.
Homer.MdiWindows.step(App.frame, 1);
} // menuNextWindowOpen_Click method

void MenuFilePreviousWindow_Click(object sender, EventArgs e) {
// THE KIT'S WINDOW FAMILY (5 November 2026): Homer.MdiWindows, the same code for every Homer app's windows.
Homer.MdiWindows.step(App.frame, -1);
} // menuPreviousWindowOpen_Click method

void MenuFileClose_Click(object sender, EventArgs e) {
// THE KIT'S WINDOW FAMILY (5 November 2026): Homer.MdiWindows, the same code for every Homer app's windows.
Homer.MdiWindows.closeCurrent(App.frame);
} // menuFileClose method

void menuFileCloseAllButCurrent_Click(object sender, EventArgs e) {
// THE KIT'S WINDOW FAMILY (5 November 2026): Homer.MdiWindows, the same code for every Homer app's windows.
Homer.MdiWindows.closeOthers(App.frame);
} // menuFileCloseAllButCurrent_Click method

void MenuFileExit_Click(object sender, EventArgs e) {
this.Close();
} // MenuFileExit method

void MenuFileRestartWindows_Click(object sender, EventArgs e) {
if (Homer.LbcAsk.confirmDialog("Confirm", "Restart Windows?", "N") != "Y") return;
Homer.Util.run("shutdown.exe -r -f -t 1");
} // MenuFileRestartWindows_Clickmethod

void MenuEditTagAndNext_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
int i = mdiChild.bs.Position;
mdiChild.tbl.DefaultView[i]["Tagged"] = '>';
mdiChild.bs.Position++;
mdiChild.bs.EndEdit();
} // menuEditTagAndNext method

void MenuEditUntagAndNext_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
int i = mdiChild.bs.Position;
mdiChild.tbl.DefaultView[i]["Tagged"] = ' ';
mdiChild.bs.Position++;
mdiChild.bs.EndEdit();
} // menuEditUntagAndNext method

void MenuEditTagAndPrevious_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
int i = mdiChild.bs.Position;
mdiChild.tbl.DefaultView[i]["Tagged"] = '>';
mdiChild.bs.Position--;
mdiChild.bs.EndEdit();
} // menuEditTagAndPrevious method

void MenuEditUntagAndPrevious_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
int i = mdiChild.bs.Position;
mdiChild.tbl.DefaultView[i]["Tagged"] = ' ';
mdiChild.bs.Position--;
mdiChild.bs.EndEdit();
} // menuEditUntagAndPrevious method

void MenuEditTagToBottom_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
int iStart = mdiChild.bs.Position;
int iEnd = mdiChild.bs.Count - 1;
for (int i = iStart; i <= iEnd; i++) mdiChild.tbl.DefaultView[i]["Tagged"] = '>';
mdiChild.bs.EndEdit();
mdiChild.bs.Position = iEnd;
} // menuEditTagToBottom method

void MenuEditUntagToBottom_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
int iStart = mdiChild.bs.Position;
int iEnd = mdiChild.bs.Count - 1;
for (int i = iStart; i <= iEnd; i++) mdiChild.tbl.DefaultView[i]["Tagged"] = ' ';
mdiChild.bs.EndEdit();
mdiChild.bs.Position = iEnd;
} // menuEditUntagToBottom method

void MenuEditTagToTop_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
int iStart = mdiChild.bs.Position;
int iEnd = 0;
for (int i = iStart; i >= iEnd; i--) mdiChild.tbl.DefaultView[i]["Tagged"] = '>';
mdiChild.bs.EndEdit();
mdiChild.bs.Position = iEnd;
} // menuEditTagToTop method

void MenuEditUntagToTop_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
int iStart = mdiChild.bs.Position;
int iEnd = 0;
for (int i = iStart; i >= iEnd; i--) mdiChild.tbl.DefaultView[i]["Tagged"] = ' ';
mdiChild.bs.EndEdit();
mdiChild.bs.Position = iEnd;
} // menuEditUntagToTop method

void MenuEditTag_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
int i = mdiChild.bs.Position;
mdiChild.tbl.DefaultView[i]["Tagged"] = '>';
mdiChild.bs.EndEdit();
} // menuEditTag method

void MenuEditUntag_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
int i = mdiChild.bs.Position;
mdiChild.tbl.DefaultView[i]["Tagged"] = ' ';
mdiChild.bs.EndEdit();
} // menuEditUntag method

void MenuEditToggleTag_Click(object sender, EventArgs e) {
//App.say("Toggle tag");
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
int i = mdiChild.bs.Position;
if ((char) mdiChild.tbl.DefaultView[i]["Tagged"] == '>') mdiChild.tbl.DefaultView[i]["Tagged"] = ' ';
else mdiChild.tbl.DefaultView[i]["Tagged"] = '>';
mdiChild.bs.EndEdit();
} // menuEditToggleTag method

void MenuEditTagAll_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
//Homer.LbcAsk.show(mdiChild.tbl.DefaultView.Count);
foreach (DataRowView row in mdiChild.tbl.DefaultView) {
row["Tagged"] = '>';
}
mdiChild.bs.EndEdit();
} // menuEditTagAll method

void MenuEditUntagAll_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
foreach (DataRowView row in mdiChild.tbl.DefaultView) {
row["Tagged"] = ' ';
mdiChild.bs.EndEdit();
}
} // menuEditUntagAll method

void MenuEditTagAllFiles_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
foreach (DataRowView row in mdiChild.tbl.DefaultView) {
if (!Directory.Exists((string) row["Path"])) row["Tagged"] = '>';
}
mdiChild.bs.EndEdit();
} // menuEditTagAllFiles method

void MenuEditFindDuplicates_Click(object sender, EventArgs e) {
// Every duplicate in this folder AND everything under it, gathered into a
// virtual folder you can walk with the ordinary commands.
//
// WHY A VIRTUAL FOLDER RATHER THAN A DIALOG.
//
// KeyLine's delDupes puts its findings in a multiselect listbox with an All
// button. FileDir already has something better: a virtual folder is a window
// like any other, so every command works in it. You can hear a name, its size
// and its date, read what is inside a file with Question Mark, open one to
// check before deciding, tag a run with F8, invert the tagging, and then use
// Delete Tagged -- which asks before it deletes. Nothing new to learn, and
// nothing about it is a special case.
//
// ONLY THE DUPLICATES ARE LISTED, never the first copy of anything. So Tag All
// and Delete Tagged in this window leaves exactly one of each file on disk,
// which is what a person means by removing duplicates.
if (abortInZip()) return;
string sTitle = "Find Duplicates in Tree";
App.say(sTitle);
string sRoot = Directory.GetCurrentDirectory();
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild != null) {
string sHere = Path_Helper();
if (Directory.Exists(sHere)) sRoot = sHere;
else if (File.Exists(sHere)) sRoot = Path.GetDirectoryName(sHere);
}

App.say("Reading " + Path.GetFileName(sRoot) + " and everything under it");
List<string> lsAll = new List<string>();
gatherFiles_Helper(sRoot, lsAll);
if (lsAll.Count == 0) {
Homer.LbcAsk.show("No files were found under " + sRoot + ".", sTitle);
return;
}
App.say(Homer.Util.stringPlural("file", lsAll.Count) + " to examine");

// Size first: two files of different lengths cannot be the same, and grouping
// by size means most files are never read at all. On a large tree that is the
// difference between seconds and minutes.
Dictionary<long, List<string>> dBySize = new Dictionary<long, List<string>>();
foreach (string sPath in lsAll) {
long lSize = 0;
try { lSize = new FileInfo(sPath).Length; }
catch (Exception) { continue; }
// Empty files are all identical to each other, and calling them duplicates
// is technically true and never what anybody wants.
if (lSize == 0) continue;
if (!dBySize.ContainsKey(lSize)) dBySize[lSize] = new List<string>();
dBySize[lSize].Add(sPath);
}

List<string> lsDuplicates = new List<string>();
int iRead = 0;
int iGroups = 0;
foreach (KeyValuePair<long, List<string>> pair in dBySize) {
if (pair.Value.Count < 2) continue;
Dictionary<string, string> dByHash = new Dictionary<string, string>();
foreach (string sPath in pair.Value) {
iRead++;
// A count every so often, because a large tree takes a while and silence
// is indistinguishable from a hang.
if ((iRead % 50) == 0) App.say(iRead, true);
string sHash = fileHash_Helper(sPath);
if (sHash.Length == 0) continue;
if (!dByHash.ContainsKey(sHash)) {
dByHash[sHash] = sPath;
continue;
}
if (!sameBytes_Helper(dByHash[sHash], sPath)) continue;
lsDuplicates.Add(sPath);
}
iGroups++;
}

if (lsDuplicates.Count == 0) {
App.say("No duplicates.", true);
Homer.LbcAsk.show("No duplicate files were found under " + sRoot + ".\n\n"
+ Homer.Util.stringPlural("file", lsAll.Count) + " examined, of which "
+ iRead + " had to be read in full because another file was exactly the same size.", sTitle);
return;
}

// Written where Open Virtual Folder will offer it again, so the same set can
// be reopened later without scanning the tree a second time.
lsDuplicates.Sort(delegate(string sLeft, string sRight) {
return String.Compare(sLeft, sRight, StringComparison.OrdinalIgnoreCase);
});
string sListFile = Path.Combine(Path.GetTempPath(), "FileDir_duplicates.txt");
try {
File.WriteAllText(sListFile, String.Join("\r\n", lsDuplicates.ToArray()), new UTF8Encoding(true));
App.sVirtualFolder = sListFile;
}
catch (Exception ex) {
Homer.Log.info("Could not write the duplicate list: " + ex.Message);
}
Homer.Log.info("Duplicates under " + sRoot + ": " + lsDuplicates.Count + " of " + lsAll.Count + " files.");

App.say(Homer.Util.stringPlural("duplicate", lsDuplicates.Count) + " found. Opening them as a virtual folder.", true);
string sDir = "";
string sOrder = "";
string sFilter = "";
new FolderWindow(this, sDir, sOrder, sFilter, sListFile, lsDuplicates.ToArray());
} // MenuEditFindDuplicates_Click method

void gatherFiles_Helper(string sFolder, List<string> lsInto) {
// Every file under a folder, walked by hand rather than with the framework's
// recursive search.
//
// Directory.GetFiles with AllDirectories throws the moment it meets one folder
// it cannot open -- a system folder, a junction, someone else's profile -- and
// loses the entire result. Walking it a folder at a time means an unreadable
// one is skipped and noted, and everything else is still found.
try {
foreach (string sFile in Directory.GetFiles(sFolder)) lsInto.Add(sFile);
}
catch (Exception ex) {
Homer.Log.info("Could not read files in " + sFolder + ": " + ex.Message);
return;
}
string[] aSubFolders;
try {
aSubFolders = Directory.GetDirectories(sFolder);
}
catch (Exception ex) {
Homer.Log.info("Could not list folders in " + sFolder + ": " + ex.Message);
return;
}
foreach (string sSub in aSubFolders) {
// A junction or a symbolic link can point at a parent, and following one
// walks in a circle until the stack gives out.
try {
FileAttributes attributes = File.GetAttributes(sSub);
if ((attributes & FileAttributes.ReparsePoint) == FileAttributes.ReparsePoint) {
Homer.Log.info("Skipping the link " + sSub);
continue;
}
}
catch (Exception) {
continue;
}
gatherFiles_Helper(sSub, lsInto);
}
} // gatherFiles_Helper method

void MenuEditTagSimilarFiles_Click(object sender, EventArgs e) {
// Tag files that look like other versions of the same thing, keeping the
// largest of each group and tagging the rest.
//
// content.pdf, content-1.pdf, content_2.pdf, content(3).pdf and content[4].pdf
// are one group: the same name with a numeric suffix that a browser or a
// download added.  content.epub is NOT in it, because a different extension is
// a different file rather than another copy.
//
// The largest is kept, on KeyLine's reasoning: a partial download is smaller
// than the whole, so the biggest is the likeliest to be complete.  Nothing is
// deleted here; Delete Tagged does that, and asks first.
if (abortInZip()) return;
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
DataView view = mdiChild.tbl.DefaultView;
int iCount = view.Count;

// Grouped by stem and extension together.  The stem is the name with a
// trailing "-1", "_2", " (3)" or "[4]" taken off.
Dictionary<string, List<int>> dGroups = new Dictionary<string, List<int>>();
for (int i = 0; i < iCount; i++) {
string sPath = (string) view[i]["Path"];
if (Directory.Exists(sPath) || !File.Exists(sPath)) continue;
string sRoot = Path.GetFileNameWithoutExtension(sPath);
string sExt = Path.GetExtension(sPath).ToLower();
// The separator is REQUIRED, and this is the whole difficulty. "content-1"
// and "content (3)" are copies of content; "chapter1" and "part2" are not --
// they are the first chapter and the second part, and grouping them would tag
// one of a book's chapters for deletion. KeyLine's delSimilar makes the same
// distinction, and its comment says so in as many words.
string sStem = System.Text.RegularExpressions.Regex.Replace(sRoot,
@"(?:[\s_-]+\d+|\s*[\(\[]\d+[\)\]])$", "").Trim();
// A name that is nothing but digits has no stem to group by, and grouping
// 1.jpg with 2.jpg would be wrong: those are different pictures.
if (sStem.Length == 0) continue;
string sKey = sStem.ToLower() + "|" + sExt;
if (!dGroups.ContainsKey(sKey)) dGroups[sKey] = new List<int>();
dGroups[sKey].Add(i);
}

int iSimilar = 0;
foreach (KeyValuePair<string, List<int>> pair in dGroups) {
if (pair.Value.Count < 2) continue;
// Which to keep: the largest, and the earliest in the list to break a tie so
// the same file is kept every time the command is run.
int iKeep = pair.Value[0];
long lBiggest = (long) view[iKeep]["Size"];
foreach (int i in pair.Value) {
long lSize = (long) view[i]["Size"];
if (lSize > lBiggest) { lBiggest = lSize; iKeep = i; }
}
foreach (int i in pair.Value) {
if (i == iKeep) continue;
App.say(Path.GetFileName((string) view[i]["Path"]));
view[i]["Tagged"] = '>';
iSimilar++;
}
}
mdiChild.bs.EndEdit();
if (iSimilar == 0) App.say("No similar files.", true);
else App.say(Homer.Util.stringPlural("similar file", iSimilar) + " marked, keeping the largest of each. Nothing was deleted.", true);
} // MenuEditTagSimilarFiles_Click method

void MenuEditTagNamelessFiles_Click(object sender, EventArgs e) {
// Mark files whose root name holds no letter at all -- 2-.htm, 1.jpg, (3).pdf -- the leftovers a download of a whole
// page or a site tends to leave. This is KeyLine's delNameless brought inside FileDir, and like Mark Duplicate Files
// and Mark Similar Files it only marks: Delete Marked removes what is marked, and asks first. Any letter of any
// language counts as a name, so a file named in Greek or Chinese is not caught. Folders are left alone.
if (abortInZip()) return;
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
DataView view = mdiChild.tbl.DefaultView;
int iNameless = 0;
for (int i = 0; i < view.Count; i++) {
string sPath = (string) view[i]["Path"];
if (Directory.Exists(sPath) || !File.Exists(sPath)) continue;
string sRoot = Path.GetFileNameWithoutExtension(sPath);
bool bLetter = false;
foreach (char c in sRoot) {
if (Char.IsLetter(c)) { bLetter = true; break; }
}
if (bLetter) continue;
App.say(Path.GetFileName(sPath));
view[i]["Tagged"] = '>';
iNameless++;
}
mdiChild.bs.EndEdit();
if (iNameless == 0) App.say("No nameless files.", true);
else App.say(Homer.Util.stringPlural("nameless file", iNameless) + " marked. Nothing was deleted.", true);
} // MenuEditTagNamelessFiles_Click method

void MenuEditReorderNames_Click(object sender, EventArgs e) {
// Rename the tagged files, or all of them, so an alphabetical list reads in
// the order a person means.
//
// Three rules, from KeyLine's reorder:
//   A single leading digit is padded with a zero, so 2name comes before
//     11name instead of after it.
//   Front matter -- ReadMe, index, introduction, overview -- is prefixed so it
//     sorts to the top.
//   Back matter -- licence, contributing, change log, credits and the rest --
//     is prefixed with z- so it sorts to the bottom.
//
// Every rename is shown before anything happens, and nothing is overwritten:
// a name already taken gets another.
if (abortInZip()) return;
string sTitle = "Reorder Names";
App.say(sTitle);
string[] aDirs, aFiles;
string[] aPaths = list_Helper(out aDirs, out aFiles, 1);
if (aPaths.Length == 0) return;
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;

List<string[]> lsPlan = new List<string[]>();
foreach (string sPath in aPaths) {
string sRoot = Path.GetFileNameWithoutExtension(sPath);
string sExt = Path.GetExtension(sPath);
string sNew = reorderRoot_Helper(sRoot);
if (sNew == sRoot) continue;
lsPlan.Add(new string[] {sPath, Path.Combine(Path.GetDirectoryName(sPath), sNew + sExt)});
}
if (lsPlan.Count == 0) {
App.say("No names need reordering.", true);
return;
}

// Shown before it happens, the way Rename Tagged does, so a surprise costs
// nothing.
StringBuilder sbPlan = new StringBuilder();
foreach (string[] aPair in lsPlan)
sbPlan.Append(Path.GetFileName(aPair[0]) + "  becomes  " + Path.GetFileName(aPair[1]) + "\r\n");
string[] aButtons = {"&Rename", "Cancel"};
if (Homer.LbcAsk.choose(sTitle, Homer.Util.stringPlural("name", lsPlan.Count) + " will change:\r\n\r\n" + sbPlan.ToString(), aButtons, 0) != "&Rename") return;

int iDone = 0;
int iFailed = 0;
foreach (string[] aPair in lsPlan) {
string sTarget = Homer.Web.uniquePath(aPair[1]);
try {
if (Directory.Exists(aPair[0])) Directory.Move(aPair[0], sTarget);
else File.Move(aPair[0], sTarget);
iDone++;
}
catch (Exception ex) {
App.say(Path.GetFileName(aPair[0]) + ": " + ex.Message);
iFailed++;
}
}
string sMessage = Homer.Util.stringPlural("name", iDone) + " changed";
if (iFailed > 0) sMessage += ", " + iFailed + " failed";
App.say(sMessage + ".", true);
refreshFolder_Helper(mdiChild);
} // MenuEditReorderNames_Click method

string reorderRoot_Helper(string sRoot) {
// The three rules, tried in order, first match wins.
System.Text.RegularExpressions.RegexOptions oIgnore = System.Text.RegularExpressions.RegexOptions.IgnoreCase;
// A single leading digit, padded. Two digits already sort correctly.
if (System.Text.RegularExpressions.Regex.IsMatch(sRoot, @"^\d([^\d]|$)"))
return "0" + sRoot;
// Front matter to the top. ReadMe first of all, then the other openers.
if (System.Text.RegularExpressions.Regex.IsMatch(sRoot, @"^read\s*me", oIgnore))
return "0#" + sRoot;
if (System.Text.RegularExpressions.Regex.IsMatch(sRoot, @"^(index|introduction|intro|overview|about|start|getting.?started)", oIgnore))
return "0-" + sRoot;
// Back matter to the bottom.
if (System.Text.RegularExpressions.Regex.IsMatch(sRoot,
@"^(?!\d)(.*contributors|.*credits|.*bug.?report|bugs|.*code.?of.?conduct|.*contribut(e|ing)|copying|changes|.*change.?log|history|.*licen[cs]e|.*issue.?template|.*pull.?request|appendix.*|glossary|index.?of.*)$", oIgnore))
return "z-" + sRoot;
return sRoot;
} // reorderRoot_Helper method

void MenuEditTagDuplicateFiles_Click(object sender, EventArgs e) {
// Tag every file whose content is identical to one already seen, keeping the
// first and tagging the rest.  Delete Tagged then removes them, after the
// confirmation that command already asks for.
//
// TWO FAULTS FIXED HERE, BOTH SERIOUS.
//
// It used to call File.Delete on every duplicate it found.  A command called
// TAG Duplicate Files deleted files outright, with no confirmation and no way
// back, and a comment beside it said it had been done for one particular job
// and never taken out again.
//
// And it compared files by reading them as TEXT.  Two different pictures whose
// bytes happen to decode to the same string counted as identical, and one was
// deleted.  Files are the same when their BYTES are the same, which is what
// KeyLine's delDupes has always said.
if (abortInZip()) return;
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
DataView view = mdiChild.tbl.DefaultView;
int iCount = view.Count;

// Grouped by size first, because two files of different lengths cannot be the
// same and reading them would be wasted work.  Only a group with more than one
// member is hashed at all.
Dictionary<long, List<int>> dBySize = new Dictionary<long, List<int>>();
for (int i = 0; i < iCount; i++) {
string sPath = (string) view[i]["Path"];
if (Directory.Exists(sPath) || !File.Exists(sPath)) continue;
long lSize = (long) view[i]["Size"];
if (!dBySize.ContainsKey(lSize)) dBySize[lSize] = new List<int>();
dBySize[lSize].Add(i);
}

int iDuplicate = 0;
int iChecked = 0;
foreach (KeyValuePair<long, List<int>> pair in dBySize) {
if (pair.Value.Count < 2) continue;
Dictionary<string, int> dByHash = new Dictionary<string, int>();
foreach (int i in pair.Value) {
string sPath = (string) view[i]["Path"];
iChecked++;
if ((iChecked % 25) == 0) App.say(iChecked, true);
string sHash = fileHash_Helper(sPath);
if (sHash.Length == 0) continue;
if (!dByHash.ContainsKey(sHash)) {
dByHash[sHash] = i;
continue;
}
// A hash match is near certain, but "near" is not good enough before
// somebody deletes something.  The bytes are compared as well.
if (!sameBytes_Helper((string) view[dByHash[sHash]]["Path"], sPath)) continue;
App.say(Path.GetFileName(sPath));
view[i]["Tagged"] = '>';
iDuplicate++;
}
}
mdiChild.bs.EndEdit();
App.say(Homer.Util.stringPlural("duplicate", iDuplicate) + " marked. Nothing was deleted.", true);
} // menuEditTagDuplicateFiles method

string fileHash_Helper(string sPath) {
// SHA-256 of a file, read in a stream so a large file is not held in memory.
try {
using (SHA256 hasher = SHA256.Create())
using (FileStream stream = File.OpenRead(sPath))
return BitConverter.ToString(hasher.ComputeHash(stream));
}
catch (Exception ex) {
Homer.Log.info("Could not hash " + sPath + ": " + ex.Message);
return "";
}
} // fileHash_Helper method

bool sameBytes_Helper(string sLeft, string sRight) {
// Byte for byte, in blocks.  The last word before anything is tagged for
// deletion.
try {
using (FileStream streamLeft = File.OpenRead(sLeft))
using (FileStream streamRight = File.OpenRead(sRight)) {
if (streamLeft.Length != streamRight.Length) return false;
byte[] aLeft = new byte[65536];
byte[] aRight = new byte[65536];
while (true) {
int iLeft = streamLeft.Read(aLeft, 0, aLeft.Length);
int iRight = streamRight.Read(aRight, 0, aRight.Length);
if (iLeft != iRight) return false;
if (iLeft == 0) return true;
for (int i = 0; i < iLeft; i++) if (aLeft[i] != aRight[i]) return false;
}
}
}
catch (Exception ex) {
Homer.Log.info("Could not compare " + sLeft + " and " + sRight + ": " + ex.Message);
return false;
}
} // sameBytes_Helper method

void MenuEditTagWithRegularExpression_Click(object sender, EventArgs e) {
if (abortInZip()) return;
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;

string sText = Homer.LbcAsk.input("Mark with Regex", "Text", mdiChild.sTagWithRegExpText, "TagRegExp");
if (sText.Length == 0) return;

mdiChild.sTagWithRegExpText = sText;
Regex rx;
try {
rx = new Regex(sText, RegexOptions.Multiline);
}
catch (Exception ex) {
Homer.LbcAsk.show("Error", ex.Message);
return;
}

DataView view = mdiChild.tbl.DefaultView;
int iCount = view.Count;
int iMatch = 0;
for (int i = 0; i < iCount; i++) {
string sFile = (string) view[i]["Path"];
if (Directory.Exists(sFile) || !File.Exists(sFile)) continue;
// string sBody = Homer.Util.file2String(sFile);
string sBody = App.frame.convert2Text(sFile);
if (rx.IsMatch(sBody)) {
App.say(Path.GetFileName(sFile));
view[i]["Tagged"] = '>';
iMatch ++;
}
}
mdiChild.bs.EndEdit();
App.say(iMatch.ToString() + (iMatch == 1 ? " match" : " matches"));
} // menuEditTagWithRegularExpression method

void MenuEditUntagAllButCurrent_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
DataView view = mdiChild.tbl.DefaultView;
for (int i = 0; i < view.Count; i++) {
if (i == mdiChild.bs.Position) view[i]["Tagged"] = '>';
else view[i]["Tagged"] = ' ';
mdiChild.bs.EndEdit();
}
} // menuEditUnTagAllButCurrent method

void MenuEditStartTagOrUntag_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
DataView view = mdiChild.tbl.DefaultView;
mdiChild.StartTagOrUntag = mdiChild.bs.Position;
} // menuEditStartTagOrUntag method

void MenuEditCompleteTag_Click(object sender, EventArgs e) {
completeTag_Helper("Complete mark", true);
} // menuEditCompleteTag method

void MenuEditCompleteUntag_Click(object sender, EventArgs e) {
completeTag_Helper("Complete untag", false);
} // menuEditCompleteUntag method

void completeTag_Helper(string sLabel, bool bTag) {
App.say(sLabel);
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
DataView view = mdiChild.tbl.DefaultView;
int iStart = mdiChild.StartTagOrUntag;
if (iStart == -1) {
App.say("No start position is set.");
return;
}

int iEnd = mdiChild.bs.Position;
if (iEnd < iStart) {
iStart = mdiChild.bs.Position;
iEnd = mdiChild.StartTagOrUntag;
}

for (int i = iStart; i <= iEnd; i++) {
if (bTag) view[i]["Tagged"] = '>';
else view[i]["Tagged"] = ' ';
mdiChild.bs.EndEdit();
}
} // completeTag_Helper method

void MenuEditInvertTagged_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
foreach (DataRow row in mdiChild.tbl.Rows) {
if ((char) row["Tagged"] == '>') row["Tagged"] = ' ';
else row["Tagged"] = '>';
mdiChild.bs.EndEdit();
}
} // menuEditInvertTagged method

void MenuEditSaveTags_Click(object sender, EventArgs e) {
if (abortInZip()) return;
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
App.say("Save");
App.aTags = getTagged();
int iCount = App.aTags.Length;
App.say(Homer.Util.stringPlural("mark", iCount));
} // saveTags_Click method

void MenuEditRestoreTags_Click(object sender, EventArgs e) {
if (abortInZip()) return;
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
App.say("Restore");
int iCount = applyTagged(App.aTags);
App.say(Homer.Util.stringPlural("mark", iCount));
} // restoreTags_Click method

void menuEditCopyToClipboardTagged_Click(object sender, EventArgs e) {
if (abortInZip()) return;
App.say("Copy");
string[] aDirs, aFiles;
string[] aPaths = list_Helper(out aDirs, out aFiles, 1);
if (aPaths.Length == 0) return; // nothing to act on, or Cancel in Marked or Current
bool bCut = false;
Homer.Util.path2Clipboard(aPaths, bCut);
App.say("Done!", true);
} // menuEditCopyToClipboardTagged_Click method

void menuEditCopyAppendToClipboardTagged_Click(object sender, EventArgs e) {
if (abortInZip()) return;
App.say("Copy append");

string[] aDirs, aFiles;
bool bCut = false;
string[] aPaths = Homer.Util.clipboard2Path(out bCut);
string sPaths = String.Join("\n", aPaths).Trim() + "\n";
StringBuilder sb = new StringBuilder(sPaths);
aPaths = list_Helper(out aDirs, out aFiles, 1);
if (aPaths.Length == 0) return; // nothing to act on, or Cancel in Marked or Current
foreach (string sPath in aPaths) sb.Append(sPath + "\n");

sPaths = sb.ToString().Trim();
aPaths = sPaths.Split('\n');
if (aPaths.Length == 1 && aPaths[0].Length == 0) aPaths = new String[] {};

Homer.Util.path2Clipboard(aPaths, bCut);
App.say("Done!", true);
} // menuEditCopyAppendToClipboardTagged_Click method

void menuEditCutToClipboardTagged_Click(object sender, EventArgs e) {
if (abortInZip()) return;
App.say("Cut");
string[] aDirs, aFiles;
string[] aPaths = list_Helper(out aDirs, out aFiles, 1);
if (aPaths.Length == 0) return; // nothing to act on, or Cancel in Marked or Current
bool bCut = true;
Homer.Util.path2Clipboard(aPaths, bCut);
App.say("Done!", true);
} // menuEditCutToClipboardTagged_Click method

void menuEditCopyPathTagged_Click(object sender, EventArgs e) {
//if (abortInZip()) return;
string[] aDirs, aFiles;
string[] aPaths = list_Helper(out aDirs, out aFiles, 1);
if (aPaths.Length == 0) return; // nothing to act on, or Cancel in Marked or Current
string sPathList = String.Join("\r\n", aPaths);
if (sPathList.Length > 0) sPathList += "\r\n";
Clipboard.SetText(sPathList);
App.say("Done!", true);
} // menuEditCopyPathTagged_Click method

void menuEditCopyNameTagged_Click(object sender, EventArgs e) {
string[] aDirs, aFiles;
string[] aNames = list_Helper(out aDirs, out aFiles, 1);
if (aNames.Length == 0) return; // nothing to act on, or Cancel in Marked or Current
// NAMES ALONE, AS TEXT (22 November 2026): each item's name with its extension, one per line, joined by carriage return and
// line feed. Plain text only, never the file list Windows pastes as files -- that is Copy, Control+C.
List<string> lsNames = new List<string>();
foreach (string sName in aNames) {
string sTrim = sName.TrimEnd('\\', '/');
string sBase = sTrim.EndsWith(":") ? sTrim : Path.GetFileName(sTrim);
if (sBase.Length > 0) lsNames.Add(sBase);
}
if (lsNames.Count == 0) { App.say("0 names copied", true); return; }
Clipboard.SetText(String.Join("\r\n", lsNames.ToArray()));
App.say(Homer.Util.stringPlural("name", lsNames.Count) + " copied", true);
} // menuEditCopyNameTagged_Click method

void menuEditPathList_Click(object sender, EventArgs e) {
if (abortInZip()) return;
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;

string sDir = Path_Helper();
if (!Directory.Exists(sDir)) {
App.say("Command requires a folder item.");
return;
}

App.say("Path List to clipboard");
ReadOnlyCollection<string> pathList = App.getFiles(sDir, mdiChild.sFilterText);
string[] aFiles = new string[pathList.Count];
for (int i = 0; i < pathList.Count; i++) aFiles[i] = pathList[i];
string sExts = Homer.Util.getExtensions(aFiles);
string sResult = Homer.LbcAsk.input("Path List Extensions", "Extensions", sExts, "PathListExtensions").Trim();
if (sResult.Length == 0) return;

string[] aResults = Homer.Util.getFilesWithExtensions(aFiles, sResult);
if (aResults.Length == 0) {
App.say("No matching files.");
return;
}

string sText = String.Join("\r\n", aResults) + "\r\n";
Clipboard.SetText(sText);
App.say(Homer.Util.stringPlural("file", aResults.Length));

/*
StringBuilder sb = new StringBuilder();
foreach (string s in pathList) sb.Append(s + "\r\n");
Clipboard.SetText(sb.ToString());
App.say(Homer.Util.stringPlural("file", pathList.Count));
*/

//int iDirCount = 0;
//int iFileCount = 0;
//foreach (object o in pathList) {
//string s = o.ToString();
//if (Directory.Exists(s)) iDirCount++;
//else if (File.Exists(s)) iFileCount++;
//sb.Append(s + "\r\n");
//}
//App.say("Done!", true);
//App.say(Homer.Util.stringPlural("folder", iDirCount));
//App.say(Homer.Util.stringPlural("file", iFileCount));
} // menuEditPathList_Click method

public string compare_Helper(DateTime dSourceDate, long lSourceSize, DateTime dTargetDate, long lTargetSize) {
string sResult = "";
if (dSourceDate > dTargetDate) sResult += "Older";
else if (dSourceDate < dTargetDate) sResult += "Newer";
else sResult += "Current";
if (lSourceSize > lTargetSize) sResult += ", smaller ";
else if (lSourceSize < lTargetSize) sResult += ", larger ";
else sResult += ", equal ";
return sResult;
} // compare_Helper method

void menuEditCopyTagged_Click(object sender, EventArgs e) {
if (abortInZip()) return;
int iDirCount = 0;
int iFileCount = 0;
App.say("Copy");
DateTime dSourceDate = DateTime.Now;
DateTime dTargetDate = DateTime.Now;
long lSourceSize = -1;
long lTargetSize = -1;
string sChoice = "";
string sCompare = "";
string[] aDirs, aFiles;
string[] aPaths = list_Helper(out aDirs, out aFiles, 1);
if (aPaths.Length == 0) return;
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
if (mdiChild.sCopyText == null) mdiChild.sCopyText = App.sCopyText;
string sDir = Homer.LbcAsk.directoryDialog("Copy To", "Folder", mdiChild.sCopyText).Trim();
if (sDir.Length == 0) return;
mdiChild.sCopyText = sDir;
App.sCopyText = sDir;
App.sGoToText = sDir;
App.sOpenText = sDir;

for (int i = 0; i < aPaths.Length; i++) {
string sSource = aPaths[i];
string sName = Path.GetFileName(sSource);
App.say(sName);
if (Directory.Exists(sSource)) {
DirectoryInfo diSource = new DirectoryInfo(sSource);
lSourceSize = App.DirSize(diSource);
dSourceDate = File.GetLastWriteTime(sSource);
}
else if (File.Exists(sSource)) {
FileInfo fiSource = new FileInfo(sSource);
lSourceSize = fiSource.Length;
dSourceDate = File.GetLastWriteTime(sSource);
}
else {
App.say(sName + " not found!");
continue;
}

string sTarget = Path.Combine(sDir, sName);
lTargetSize = -1;
if (Directory.Exists(sTarget)) {
DirectoryInfo diTarget = new DirectoryInfo(sTarget);
lTargetSize = App.DirSize(diTarget);
dTargetDate = File.GetLastWriteTime(sTarget);
}
else if (File.Exists(sTarget)) {
FileInfo fiTarget = new FileInfo(sTarget);
lTargetSize = fiTarget.Length;
dTargetDate = File.GetLastWriteTime(sTarget);
}

if (lTargetSize >=0) {
sCompare = compare_Helper(dSourceDate, lSourceSize, dTargetDate, lTargetSize);
if (!sChoice.Contains("All")) sChoice = Homer.LbcAsk.buttonDialog("Confirm", sCompare + "\n" + sName + "\nalready exists.  Sure?", new string[] {"&No", "&Yes", "&Keep All", "&Replace All", "&Update All", "&Increment All"}, 0);
switch (sChoice) {
case "Cancel" :
return;
case "&No" :
case "&Keep All" :
App.say("Skipping");
continue;
}
if (sChoice == "&Update All" && !sCompare.Contains("Older")) {
App.say("Skipping");
continue;
}
else if (sChoice == "&Increment All") sTarget = Homer.Util.getUniqueName(sTarget);
}

if (Directory.Exists(sSource)) {
try {
App.copyDirectory(sSource, sTarget, App.Recycle);
}
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
return;
}
iDirCount++;
}
else if (File.Exists(sSource) ){
try {
App.copyFile(sSource, sTarget, App.Recycle);
}
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
return;
}
iFileCount++;
}
}
App.say("Done!", true);
//if (iDirCount > 0) App.say(Homer.Util.stringPlural("folder", iDirCount));
//if (iFileCount > 0) App.say(Homer.Util.stringPlural("file", iFileCount));
//if (iDirCount ==0 && iFileCount == 0) App.say("No items.");
} // menuEditCopyTagged_Click method

void menuEditMoveTagged_Click(object sender, EventArgs e) {
if (abortInZip()) return;
App.say("Move");
int iDirCount = 0;
int iFileCount = 0;
DateTime dSourceDate = DateTime.Now;
DateTime dTargetDate = DateTime.Now;
long lSourceSize = -1;
long lTargetSize = -1;
string sChoice = "";
string sCompare = "";
string[] aDirs, aFiles;
string[] aPaths = list_Helper(out aDirs, out aFiles, 1);
if (aPaths.Length == 0) return;
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
if (mdiChild.sMoveText == null) mdiChild.sMoveText = App.sMoveText;
string sDir = Homer.LbcAsk.directoryDialog("Move To", "Folder", mdiChild.sMoveText).Trim();
if (sDir.Length == 0) return;
mdiChild.sMoveText = sDir;
App.sMoveText = sDir;
App.sGoToText = sDir;
App.sOpenText = sDir;

for (int i = 0; i < aPaths.Length; i++) {
string sSource = aPaths[i];
string sName = Path.GetFileName(sSource);
App.say(sName);
if (Directory.Exists(sSource)) {
DirectoryInfo diSource = new DirectoryInfo(sSource);
lSourceSize = App.DirSize(diSource);
dSourceDate = File.GetLastWriteTime(sSource);
}
else if (File.Exists(sSource)) {
FileInfo fiSource = new FileInfo(sSource);
lSourceSize = fiSource.Length;
dSourceDate = File.GetLastWriteTime(sSource);
}
else {
App.say(sName + " not found!");
continue;
}

string sTarget = Path.Combine(sDir, sName);
lTargetSize = -1;
if (Directory.Exists(sTarget)) {
DirectoryInfo diTarget = new DirectoryInfo(sTarget);
lTargetSize = App.DirSize(diTarget);
dTargetDate = File.GetLastWriteTime(sTarget);
}
else if (File.Exists(sTarget)) {
FileInfo fiTarget = new FileInfo(sTarget);
lTargetSize = fiTarget.Length;
dTargetDate = File.GetLastWriteTime(sTarget);
}

if (lTargetSize >=0) {
sCompare = compare_Helper(dSourceDate, lSourceSize, dTargetDate, lTargetSize);
if (!sChoice.Contains("All")) sChoice = Homer.LbcAsk.buttonDialog("Confirm", sCompare + "\n" + sName + "\nalready exists.  Sure?", new string[] {"&No", "&Yes", "&Keep All", "&Replace All", "&Update All", "&Increment All"}, 0);
switch (sChoice) {
case "Cancel" :
return;
case "&No" :
case "&Keep All" :
App.say("Skipping");
continue;
}
if (sChoice == "&Update All" && !sCompare.Contains("Older")) {
App.say("Skipping");
continue;
}
else if (sChoice == "&Increment All") sTarget = Homer.Util.getUniqueName(sTarget);
}

if (Directory.Exists(sSource)) {
try {
App.moveDirectory(sSource, sTarget, App.Recycle);
}
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
return;
}
iDirCount++;
delete_Helper(sSource);
}
else if (File.Exists(sSource) ){
try {
App.moveFile(sSource, sTarget, App.Recycle);
}
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
return;
}
iFileCount++;
delete_Helper(sSource);
}
}
App.say("Done!", true);
//if (iDirCount > 0) App.say(Homer.Util.stringPlural("folder", iDirCount));
//if (iFileCount > 0) App.say(Homer.Util.stringPlural("file", iFileCount));
//if (iDirCount ==0 && iFileCount == 0) App.say("No items.");
} // menuEditMoveTagged_Click method

void delete_Helper(string sPath) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
DataView view = mdiChild.tbl.DefaultView;
//foreach (DataRowView row in view) {
foreach (DataRow row in mdiChild.tbl.Rows) {
//if ((string) row["Path"] == sPath) {
if (Homer.Util.stringEquiv((string) row["Path"], sPath)) {
row.Delete();
mdiChild.bs.EndEdit();
return;
}
}
} // delete_Helper method

void MenuEditDeleteFileNow_Click(object sender, EventArgs e) {
deleteFileNow_Helper(true);
} // deleteFileNow_Click method

void MenuEditDeleteFileNowWithoutRecycle_Click(object sender, EventArgs e) {
deleteFileNow_Helper(false);
} // deleteFileNowWithoutRecycle_Click method

public void deleteFileNow_Helper(bool bRecycle) {
if (abortInZip()) return;
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;

string sPath = Path_Helper();
if (Directory.Exists(sPath)) {
App.say("Command unavailable on folder item.");
return;
}
else if (File.Exists(sPath)) {
if (bRecycle) App.say("Delete recycle now");
else App.say("Delete now");
App.deleteFile(sPath, bRecycle);
App.say("Done!", true);
delete_Helper(sPath);
}
else {
string sName = Path.GetFileName(sPath);
App.say(sName + " not found!");
return;
}
} // deleteFileNow_Helper method

public void Delete_Recycle(string sLabel) {
App.say(sLabel);
string[] aDirs, aFiles;
string[] aPaths = list_Helper(out aDirs, out aFiles, 1);
if (aPaths.Length == 0) return; // nothing to act on, or Cancel in Marked or Current
//aPaths = aFiles;
if (aPaths.Length == 0) return;
string[] aNames = new string[aPaths.Length];
for (int i = 0; i < aNames.Length; i++) aNames[i] = (aPaths[i].EndsWith(@":\") ? aPaths[i] : Path.GetFileName(aPaths[i]));

string sNames = String.Join("\n", aNames);
//if (Homer.LbcAsk.confirmDialog("Confirm", "Sure?", "N") != "Y") return;
if (Homer.LbcAsk.confirmDialog("Confirm", "Sure?\n" + sNames, "N") != "Y") return;

FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
ZipFile z = null;
if (mdiChild.InZip) {
z = new ZipFile(mdiChild.Text);
if (App.sUnarchivePassword.Trim().Length > 0) {
App.say("With password");
z.Password = App.sUnarchivePassword;
}
z.BeginUpdate();
}
 
for (int i = 0; i < aPaths.Length; i++) {
string sPath = aPaths[i];
//sName = Path.GetFileName(sName);
string sName = getName(sPath);
App.say(sName);
if (mdiChild.InZip) {
try {
z.Delete(sPath);
}
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
z.Close();
return;
}
delete_Helper(sPath);
}
else if (Directory.Exists(sPath)) {
DirectoryInfo di = new DirectoryInfo(sPath);
try {
App.deleteDirectory(sPath, App.Recycle);
}
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
return;
}
delete_Helper(sPath);
}
else if (File.Exists(sPath) ){
try {
App.deleteFile(sPath, App.Recycle);
}
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
return;
}
delete_Helper(sPath);
}
else App.say(sName + " not found!");
}
if (mdiChild.InZip) {
z.CommitUpdate();
z.Close();
}
App.say("Done!", true);
} // menuEditDelete_Recycle method

void menuEditDeleteTaggedWithoutRecycle_Click(object sender, EventArgs e) {
bool bOldRecycle = App.Recycle;
App.Recycle = false;
//Delete_Recycle("Delete without recycle");
Delete_Recycle("Delete");
App.Recycle = bOldRecycle;
} // menuEditDeleteTaggedWithoutRecycle_Click method

void menuEditDeleteTagged_Click(object sender, EventArgs e) {
//Delete_Recycle("Delete");
string sLabel = "Delete";
if (App.Recycle) sLabel = "Delete recycle";
Delete_Recycle(sLabel);
} // menuEditDeleteTagged_Click method

void menuEditRename_Click(object sender, EventArgs e) {
if (abortInZip()) return;
App.say("Rename");
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
int i = mdiChild.bs.Position;
string sSource = (string) mdiChild.tbl.DefaultView[i]["Path"];
string sName = Path.GetFileName(sSource);
string sDir = Path.GetDirectoryName(sSource);
string sNewName = Homer.LbcAsk.input("Rename", "Name", sName, "Rename").Trim();
if (sNewName.Length == 0) return;
string sTarget = Path.Combine(sDir, sNewName);
try {
if (Directory.Exists(sSource)) {
FileSystem.RenameDirectory(sSource, sNewName);
}
else if (File.Exists(sSource)) {
FileSystem.RenameFile(sSource, sNewName);
}
else {
App.say(sName + " not found!");
return;
}
}
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
return;
}

mdiChild.tbl.DefaultView[i]["Path"] = sTarget;
mdiChild.tbl.DefaultView[i]["Name"] = sNewName;
mdiChild.tbl.DefaultView[i]["Ext"] = Path.GetExtension(sNewName);
mdiChild.bs.EndEdit();
App.say("Done!", true);
} // menuEditRename_Click method

void menuEditRenameWithWildcards_Click(object sender, EventArgs e) {
if (abortInZip()) return;
App.say("Rename with wildcards");
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
if (Homer.LbcAsk.confirmDialog("Confirm", "This may affect all items in the current directory, not just marked ones.  Sure?", "Y") != "Y") return;
string[] aFields = {"&Source", "&Target"};
string[] aValues = {"*.*", "*.*"};
ArrayList sResultList = Homer.LbcAsk.fieldDialog("Fields", aFields, aValues);
if (sResultList.Count == 0) return;
//string sCommand = "ren " + sResultList[0] + " " + sResultList[1];
string sCommand = "cmd.exe /c ren " + sResultList[0] + " " + sResultList[1];
try {
Homer.Util.runHideWait(sCommand);
}
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
return;
}
App.say("Done!", true);
refreshFolder_Helper(mdiChild);
} // menuEditRenameWithWildcards_Click method

void menuEditRenameWithRegex_Click(object sender, EventArgs e) {
if (abortInZip()) return;
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
string[] aDirs, aFiles;
string[] aPaths = list_Helper(out aDirs, out aFiles, 1);
if (aPaths.Length == 0) return; // nothing to act on, or Cancel in Marked or Current

string[] aFields = {"&Source", "&Target"};
string[] aValues = {"", ""};
// Titled with the command's name, which the screen reader announces as the dialog opens (20 October 2026).
ArrayList sResultList = Homer.LbcAsk.fieldDialog("Rename with Regex", aFields, aValues);
if (sResultList.Count == 0) return;
string sSource = (string) sResultList[0];
string sTarget = (string) sResultList[1];
Regex rx = new Regex(sSource, RegexOptions.Compiled | RegexOptions.IgnoreCase);

foreach (string sPath in aPaths) {
string sName = Path.GetFileName(sPath);
string sDir = Path.GetDirectoryName(sPath);
App.say(sName);
string sNewName = rx.Replace(sName, sTarget);
if (sNewName == sName) continue;
try {
if (Directory.Exists(sPath)) FileSystem.RenameDirectory(sPath, sNewName);
else if (File.Exists(sPath)) FileSystem.RenameFile(sPath, sNewName);
else App.say(sName + " not found!");
 }
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
return;
}
delete_Helper(sPath);
refresh_Helper(Path.Combine(sDir, sNewName));
}
App.say("Done!", true);
//refreshFolder_Helper(mdiChild);
} // menuEditRenameWithRegex_Click method

void MenuEditRenameToTitle_Click(object sender, EventArgs e) {
// Rename the tagged files to what identifies their content: the title, caption
// or name recorded INSIDE the file.
//
// This is renTitle, the command-line utility, brought inside FileDir. That one
// asked ExifTool for one named tag and let ExifTool do the renaming, which
// meant it worked when the tag happened to be called Title and did nothing
// otherwise. This asks for EVERY field, keeps the ones whose name is about a
// title, and takes the longest -- because a photograph carrying both IMG_4021
// and "Sunset over the Cascades" should be named the second.
//
// Every rename is shown before anything happens, and nothing is overwritten.
if (abortInZip()) return;
string sTitle = "Rename to Identify Content";
App.say(sTitle);
if (Homer.Media.exifToolProgram().Length == 0) {
// Not fatal: the first line of the text still gives a name. Said once, so
// nobody wonders why a photograph kept its camera name.
App.say("ExifTool was not found, so only the text of each file can be used.");
Homer.Log.info("Rename to Title without ExifTool. " + Homer.Media.exifToolLog());
}
string[] aDirs, aFiles;
string[] aPaths = list_Helper(out aDirs, out aFiles, 1);
if (aPaths.Length == 0) return;
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;

List<string[]> lsPlan = new List<string[]>();
List<string> lsSkipped = new List<string>();
for (int i = 0; i < aPaths.Length; i++) {
string sPath = aPaths[i];
string sName = Path.GetFileName(sPath);
if (Directory.Exists(sPath)) continue;
if (!File.Exists(sPath)) {
lsSkipped.Add(sName + ": not found");
continue;
}
App.say(sName + ", " + (i + 1) + " of " + aPaths.Length);
string sField, sError;
string sFound = Homer.Media.bestTitle(sPath, out sField, out sError);
if (sFound.Length == 0 && Homer.Conversion.readableAsText(sPath)) {
// A LAST RESORT, and only for a file FileDir can read as text.
//
// The metadata is the better answer and is always tried first. A first line is
// often not a title at all: a date, a header, a byline, "Chapter One", or the
// opening words of a sentence that runs on. For a binary file it is not even
// text, which is why this is not attempted unless the format is one the
// extraction chain understands.
//
// So this catches the case metadata cannot: a note or a Markdown page that
// carries its title on the first line and nowhere else.
sFound = firstLineTitle_Helper(sPath);
if (sFound.Length > 0) sField = "first line of the text";
}
if (sFound.Length == 0) {
lsSkipped.Add(sName + ": " + (sError.Length > 0 ? sError : "nothing inside it identifies its content"));
continue;
}
string sRoot = titleToRoot_Helper(sFound);
if (sRoot.Length == 0) {
lsSkipped.Add(sName + ": the title had nothing usable in it");
continue;
}
string sExt = Path.GetExtension(sPath);
if (Homer.Util.stringEquiv(sRoot, Path.GetFileNameWithoutExtension(sPath))) continue;
lsPlan.Add(new string[] {sPath, Path.Combine(Path.GetDirectoryName(sPath), sRoot + sExt), sField});
}

if (lsPlan.Count == 0) {
// One file, one sentence, spoken. Several, a window to read: the reasons
// differ per file and a single spoken line could not carry them.
foreach (string sLine in lsSkipped) Homer.Log.info("Not renamed, " + sLine);
if (lsSkipped.Count == 1) {
App.say("Not renamed. " + lsSkipped[0], true);
return;
}
StringBuilder sbNone = new StringBuilder("No file could be renamed.\r\n\r\n");
foreach (string sLine in lsSkipped) sbNone.Append("  " + sLine + "\r\n");
Homer.LbcAsk.answerDialog(sTitle, "&Why not", sbNone.ToString());
return;
}

// NO CONFIRMATION. Renaming is not deleting: the file is still there, still
// tagged, and a name that turns out wrong can be changed again. A dialog before
// every rename made the quick thing slow, and the plan it showed was a wall of
// text to read before doing what had already been asked for.
//
// Each rename is spoken as it happens, so the reader hears what became what,
// and every detail goes to the session log for afterwards.
int iDone = 0;
int iFailed = 0;
string sLast = "";
foreach (string[] aPair in lsPlan) {
// A number is added only when the name is taken, and it is added to the ROOT
// so the extension still says what the file is: "Sunset-01.jpg", never
// "Sunset.jpg-01".
string sTarget = uniqueTitleName_Helper(aPair[1]);
try {
File.Move(aPair[0], sTarget);
Homer.Log.info("Renamed " + aPair[0] + " to " + Path.GetFileName(sTarget)
+ " from the " + aPair[2] + " field.");
App.say(Path.GetFileName(sTarget));
sLast = sTarget;
iDone++;
}
catch (Exception ex) {
App.say(Path.GetFileName(aPair[0]) + ": " + ex.Message);
Homer.Log.info("Could not rename " + aPair[0] + ": " + ex.Message);
iFailed++;
}
}
foreach (string sLine in lsSkipped) Homer.Log.info("Not renamed, " + sLine);
string sMessage = Homer.Util.stringPlural("file", iDone) + " renamed";
if (iFailed > 0) sMessage += ", " + iFailed + " failed";
if (lsSkipped.Count > 0) sMessage += ", " + lsSkipped.Count + " skipped";
App.say(sMessage + ".", true);
refreshFolder_Helper(mdiChild);
// Land on the renamed file rather than wherever the list happened to move to.
// goTo_Helper finds it only if it survived the filter in effect; when a filter
// hides it, the cursor stays where the refresh left it, which is the honest
// outcome rather than a jump to nothing.
if (sLast.Length > 0) goTo_Helper(sLast);
} // MenuEditRenameToTitle_Click method

string firstLineTitle_Helper(string sPath) {
// The first line of a file's text that has anything in it.
//
// The text comes from the one extraction chain, so this works on a Word
// document or a PDF as readily as on a text file -- which is more than the old
// Rename to Initial Line managed, since it read only what 2htm knew.
//
// A first line that is merely long is prose rather than a title, so the same
// bounds apply as to a metadata field: too short is not a name, too long is a
// paragraph.
string sError;
string sBody = Homer.Conversion.toPlainText(sPath, out sError);
if (sBody.Length == 0) return "";
foreach (string sLine in sBody.Replace("\r\n", "\n").Split('\n')) {
string sTrimmed = sLine.Trim();
// Markdown heading marks and the like are decoration, not part of the title.
sTrimmed = sTrimmed.TrimStart(new char[] {'#', '*', '=', '-', ' ', '\t'}).Trim();
if (sTrimmed.Length < 4) continue;
if (sTrimmed.Length > 120) return sTrimmed.Substring(0, 120);
return sTrimmed;
}
return "";
} // firstLineTitle_Helper method

string titleToRoot_Helper(string sTitle) {
// A title turned into a file name, keeping the punctuation that carries
// meaning and dropping the rest.
//
// KEPT: dashes, commas, periods, parentheses and apostrophes, because they
// occur naturally in a sentence or a descriptive phrase and a name reads
// wrongly without them. Capitalization is left exactly as written -- somebody
// chose it, and lowercasing a title loses proper nouns.
//
// DROPPED: everything Windows forbids, and everything else that is punctuation
// rather than language. Each run of dropped characters becomes ONE space, and
// underscores go the same way, so "Sunset_over__the:Cascades" reads as
// "Sunset over the Cascades" rather than running together.
if (sTitle == null) return "";
StringBuilder sb = new StringBuilder(sTitle.Length);
bool bPendingSpace = false;
foreach (char c in sTitle) {
bool bKeep = Char.IsLetterOrDigit(c)
|| c == '-' || c == ',' || c == '.' || c == '(' || c == ')' || c == '\'';
if (bKeep) {
if (bPendingSpace && sb.Length > 0) sb.Append(' ');
bPendingSpace = false;
sb.Append(c);
}
else {
// Whitespace, underscores and every dropped character alike: one space.
bPendingSpace = true;
}
}
string sRoot = sb.ToString().Trim();
// Windows will not keep a name ending in a period or a space, and a leading
// dash makes a name that command-line tools mistake for an option.
sRoot = sRoot.Trim(new char[] {' ', '.', '-'});
// Room for the folder, a separating backslash, the extension, and a -99
// sequence if one is needed. Cut at a word rather than mid-word.
if (sRoot.Length > 120) {
sRoot = sRoot.Substring(0, 120);
int iSpace = sRoot.LastIndexOf(' ');
if (iSpace > 40) sRoot = sRoot.Substring(0, iSpace);
sRoot = sRoot.Trim(new char[] {' ', '.', '-', ','});
}
return sRoot;
} // titleToRoot_Helper method

string uniqueTitleName_Helper(string sTarget) {
// The name if it is free, otherwise the same name with -01, -02 and so on
// until one is. Two digits because a folder with a hundred files sharing one
// title is a different problem.
if (!File.Exists(sTarget) && !Directory.Exists(sTarget)) return sTarget;
string sDir = Path.GetDirectoryName(sTarget);
string sRoot = Path.GetFileNameWithoutExtension(sTarget);
string sExt = Path.GetExtension(sTarget);
for (int i = 1; i < 1000; i++) {
string sTry = Path.Combine(sDir, sRoot + "-" + i.ToString("00") + sExt);
if (!File.Exists(sTry) && !Directory.Exists(sTry)) return sTry;
}
return Homer.Web.uniquePath(sTarget);
} // uniqueTitleName_Helper method

// YIELD WITH REGEX, CONTROL+SHIFT+Y (17 November 2026): the suite's pattern family -- Control+F3 finds, Control+Shift+E
// extracts, Control+Shift+R replaces (renames, in FileDir), Control+Shift+Y yields -- as in EdSharp and HomerView. It
// counts what Extract with Regex would copy: the matches in the marked files, or the current one, and the files that
// hold them, and copies nothing.
void MenuQueryYieldWithRegex_Click(object sender, EventArgs e) {
regex_Helper(false);
} // MenuQueryYieldWithRegex_Click method

void MenuMiscExtractTagged_Click(object sender, EventArgs e) {
regex_Helper(true);
} // MenuMiscExtractTagged_Click method

void regex_Helper(bool bCopy) {
if (abortInZip()) return;
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;

// Its own title, not Mark with Regex's, which the screen reader announces as it opens (20 October 2026).
string sText = Homer.LbcAsk.input(bCopy ? "Extract with Regex" : "Yield with Regex", "Text", mdiChild.sTagWithRegExpText, "TagRegExp");
if (sText.Length == 0) return;

mdiChild.sTagWithRegExpText = sText;
Regex rx;
try {
rx = new Regex(sText, RegexOptions.Multiline | RegexOptions.IgnoreCase);
}
catch (Exception ex) {
Homer.LbcAsk.show("Error", ex.Message);
return;
}

// DataView view = mdiChild.tbl.DefaultView;
// int iCount = view.Count;
int iMatch = 0;
List<string> l = new List<string>();
string[] aFiles, aDirs;
string[] aPaths = list_Helper(out aDirs, out aFiles, 1);
if (aPaths.Length == 0) return; // nothing to act on, or Cancel in Marked or Current
int iCount = aFiles.Length;
int iFilesMatching = 0;
for (int i = 0; i < iCount; i++) {
// string sFile = (string) view[i]["Path"];
string sFile = aFiles[i];
if (Directory.Exists(sFile) || !File.Exists(sFile)) continue;
// string sBody = Homer.Util.file2String(sFile);
string sBody = App.frame.convert2Text(sFile);
if (rx.IsMatch(sBody)) {
MatchCollection matches = rx.Matches(sBody);
int iMatchCount = matches.Count;
iFilesMatching++;
if (bCopy) {
App.say(Path.GetFileName(sFile));
if (iMatchCount == 1) App.say("1 match");
else App.say(iMatchCount + " matches");
}
iMatch += iMatchCount;

for (int j = 0; j < iMatchCount; j++) l.Add(matches[j].Value);
}
}
if (!bCopy) {
Homer.KeyMap.answer("Yield with Regex", (iMatch == 1 ? "1 match" : iMatch + " matches") + " in " + (iFilesMatching == 1 ? "1 file" : iFilesMatching + " files"));
return;
}
sText = String.Join(Homer.Util.sSectionBreak, l.ToArray());
sText += Homer.Util.sEndOfDocument;
Clipboard.SetText(sText);
// App.say("Total of " + iMatch.ToString() + (iMatch == 1 ? " match" : " matches"));
Homer.LbcAsk.show(iMatch.ToString() + (iMatch == 1 ? " match" : " matches") + " copied to the clipboard", "Result");
} // regex_Helper method

void MenuEditDeleteAndRecycleTagged_Click(object sender, EventArgs e) {
if (abortInZip()) return;
bool bOldRecycle = App.Recycle;
App.Recycle = true;
Delete_Recycle("Delete recycle");
App.Recycle = bOldRecycle;
} // menuEditDeleteAndRecycleTagged method

void pasteCopy_Helper(string[] aPaths) {
if (abortInZip()) return;
App.say("Paste copy");
int iDirCount = 0;
int iFileCount = 0;
DateTime dSourceDate = DateTime.Now;
DateTime dTargetDate = DateTime.Now;
long lSourceSize = -1;
long lTargetSize = -1;
string sChoice = "";
string sCompare = "";

if (aPaths.Length == 0) {
App.say("No items.");
return;
}

FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
if (mdiChild.sCopyText == null) mdiChild.sCopyText = App.sCopyText;
string sDir = Directory.GetCurrentDirectory();
if (sDir.Length == 0) return;
mdiChild.sCopyText = sDir;
App.sCopyText = sDir;
App.sGoToText = sDir;
App.sOpenText = sDir;

for (int i = 0; i < aPaths.Length; i++) {
string sSource = aPaths[i];
string sName = Path.GetFileName(sSource);
App.say(sName);
if (Directory.Exists(sSource)) {
DirectoryInfo diSource = new DirectoryInfo(sSource);
lSourceSize = App.DirSize(diSource);
dSourceDate = File.GetLastWriteTime(sSource);
}
else if (File.Exists(sSource)) {
FileInfo fiSource = new FileInfo(sSource);
lSourceSize = fiSource.Length;
dSourceDate = File.GetLastWriteTime(sSource);
}
else {
App.say(sName + " not found!");
continue;
}

string sTarget = Path.Combine(sDir, sName);
lTargetSize = -1;
if (Directory.Exists(sTarget)) {
DirectoryInfo diTarget = new DirectoryInfo(sTarget);
lTargetSize = App.DirSize(diTarget);
dTargetDate = File.GetLastWriteTime(sTarget);
}
else if (File.Exists(sTarget)) {
FileInfo fiTarget = new FileInfo(sTarget);
lTargetSize = fiTarget.Length;
dTargetDate = File.GetLastWriteTime(sTarget);
}

if (lTargetSize >=0) {
sCompare = compare_Helper(dSourceDate, lSourceSize, dTargetDate, lTargetSize);
if (!sChoice.Contains("All")) sChoice = Homer.LbcAsk.buttonDialog("Confirm", sCompare + "\n" + sName + "\nalready exists.  Sure?", new string[] {"&No", "&Yes", "&Keep All", "&Replace All", "&Update All", "&Increment All"}, 0);
switch (sChoice) {
case "Cancel" :
return;
case "&No" :
case "&Keep All" :
App.say("Skipping");
continue;
}
if (sChoice == "&Update All" && !sCompare.Contains("Older")) {
App.say("Skipping");
continue;
}
else if (sChoice == "&Increment All") sTarget = Homer.Util.getUniqueName(sTarget);
}

if (Directory.Exists(sSource)) {
try {
App.copyDirectory(sSource, sTarget, App.Recycle);
}
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
return;
}
iDirCount++;
refresh_Helper(sTarget);
}
else if (File.Exists(sSource) ){
try {
App.copyFile(sSource, sTarget, App.Recycle);
}
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
return;
}
iFileCount++;
refresh_Helper(sTarget);
}
}
App.say("Done!", true);
//if (iDirCount > 0) App.say(Homer.Util.stringPlural("folder", iDirCount));
//if (iFileCount > 0) App.say(Homer.Util.stringPlural("file", iFileCount));
//if (iDirCount ==0 && iFileCount == 0) App.say("No items.");
} // pasteCopy_Helper method

void menuEditPasteFromClipboard_Click(object sender, EventArgs e) {
bool bCut = false;
string[] aPaths = Homer.Util.clipboard2Path(out bCut);
if (aPaths.Length == 0) aPaths = Clipboard.GetText().Replace("\r\n", "\n").Trim().Split('\n');
if (aPaths.Length == 1 && aPaths[0].Length == 0) aPaths = new string[] {};

if (bCut) pasteMove_Helper(aPaths);
else pasteCopy_Helper(aPaths);
} // menuEditPasteFromClipboard_Click method

void menuEditPasteCopy_Click(object sender, EventArgs e) {
/*
string sPathList = Clipboard.GetText();
sPathList = sPathList.Replace("\r\n", "\n").Trim();
string[] aPaths = sPathList.Split('\n');
*/

bool bCut = false;
string[] aPaths = Homer.Util.clipboard2Path(out bCut);
if (aPaths.Length == 0) aPaths = Clipboard.GetText().Replace("\r\n", "\n").Trim().Split('\n');
if (aPaths.Length == 1 && aPaths[0].Length == 0) aPaths = new string[] {};

pasteCopy_Helper(aPaths);
} // menuEditPasteCopy_Click method

void pasteMove_Helper(string[] aPaths) {
if (abortInZip()) return;
App.say("Paste move");
int iDirCount = 0;
int iFileCount = 0;
DateTime dSourceDate = DateTime.Now;
DateTime dTargetDate = DateTime.Now;
long lSourceSize = -1;
long lTargetSize = -1;
string sChoice = "";
string sCompare = "";

if (aPaths.Length == 0) {
App.say("No items.");
return;
}

FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
if (mdiChild.sMoveText == null) mdiChild.sMoveText = App.sMoveText;
string sDir = Directory.GetCurrentDirectory();
if (sDir.Length == 0) return;
mdiChild.sMoveText = sDir;
App.sMoveText = sDir;
App.sGoToText = sDir;
App.sOpenText = sDir;

for (int i = 0; i < aPaths.Length; i++) {
string sSource = aPaths[i];
string sName = Path.GetFileName(sSource);
App.say(sName);
if (Directory.Exists(sSource)) {
DirectoryInfo diSource = new DirectoryInfo(sSource);
lSourceSize = App.DirSize(diSource);
dSourceDate = File.GetLastWriteTime(sSource);
}
else if (File.Exists(sSource)) {
FileInfo fiSource = new FileInfo(sSource);
lSourceSize = fiSource.Length;
dSourceDate = File.GetLastWriteTime(sSource);
}
else {
App.say(sName + " not found!");
continue;
}

string sTarget = Path.Combine(sDir, sName);
lTargetSize = -1;
if (Directory.Exists(sTarget)) {
DirectoryInfo diTarget = new DirectoryInfo(sTarget);
lTargetSize = App.DirSize(diTarget);
dTargetDate = File.GetLastWriteTime(sTarget);
}
else if (File.Exists(sTarget)) {
FileInfo fiTarget = new FileInfo(sTarget);
lTargetSize = fiTarget.Length;
dTargetDate = File.GetLastWriteTime(sTarget);
}

if (lTargetSize >=0) {
sCompare = compare_Helper(dSourceDate, lSourceSize, dTargetDate, lTargetSize);
if (!sChoice.Contains("All")) sChoice = Homer.LbcAsk.buttonDialog("Confirm", sCompare + "\n" + sName + "\nalready exists.  Sure?", new string[] {"&No", "&Yes", "&Keep All", "&Replace All", "&Update All", "&Increment All"}, 0);
switch (sChoice) {
case "Cancel" :
return;
case "&No" :
case "&Keep All" :
App.say("Skipping");
continue;
}
if (sChoice == "&Update All" && !sCompare.Contains("Older")) {
App.say("Skipping");
continue;
}
else if (sChoice == "&Increment All") sTarget = Homer.Util.getUniqueName(sTarget);
}

if (Directory.Exists(sSource)) {
try {
App.moveDirectory(sSource, sTarget, App.Recycle);
}
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
return;
}
iDirCount++;
refresh_Helper(sTarget);
}
else if (File.Exists(sSource) ){
try {
App.moveFile(sSource, sTarget, App.Recycle);
}
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
return;
}
iFileCount++;
refresh_Helper(sTarget);
}
}
Clipboard.Clear();
App.say("Done!", true);
//if (iDirCount > 0) App.say(Homer.Util.stringPlural("folder", iDirCount));
//if (iFileCount > 0) App.say(Homer.Util.stringPlural("file", iFileCount));
//if (iDirCount ==0 && iFileCount == 0) App.say("No items.");
} // pasteMove_Helper method

void menuEditPasteMove_Click(object sender, EventArgs e) {
/*
string sPathList = Clipboard.GetText();
sPathList = sPathList.Replace("\r\n", "\n").Trim();
string[] aPaths = sPathList.Split('\n');
*/

bool bCut = false;
string[] aPaths = Homer.Util.clipboard2Path(out bCut);
if (aPaths.Length == 0) aPaths = Clipboard.GetText().Replace("\r\n", "\n").Trim().Split('\n');
if (aPaths.Length == 1 && aPaths[0].Length == 0) aPaths = new string[] {};

pasteMove_Helper(aPaths);
} // menuEditPasteMove_Click method

public void addTableRow(DataTable tbl, string path) {
char type, hidden, readOnly, system, tagged;
DateTime time;
FileAttributes attr;
long size;
string name, ext;

if (Directory.Exists(path)) {
DirectoryInfo fi = new DirectoryInfo(path);
type = '\\';
size = -1;
}
else {
FileInfo fi = new FileInfo(path);
type = ' ';
size = fi.Length;
}

name = Path.GetFileName(path);
ext = Path.GetExtension(path);
time = File.GetLastWriteTime(path);
attr = File.GetAttributes(path);
hidden = ((attr & FileAttributes.Hidden) == FileAttributes.Hidden) ? ')' : ' ';
readOnly = ((attr & FileAttributes.ReadOnly) == FileAttributes.ReadOnly) ? ']' : ' ';
system = ((attr & FileAttributes.System) == FileAttributes.System) ? '}' : ' ';
tagged = ' ';
tbl.Rows.Add(path, name.PadRight(50), ext, size, time, attr, type, hidden, readOnly, system, tagged);
} // addTableRow method

void refresh_Helper(string sPath) {
bool bFound = false;
char hidden, readOnly, system;
DateTime time;
FileAttributes attr;
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
DataView view = mdiChild.tbl.DefaultView;

//foreach (DataRowView row in view) {
foreach (DataRow row in mdiChild.tbl.Rows) {
string file = (string) row["Path"];
//if ((string) row["Path"] == sPath) {
if (Homer.Util.stringEquiv((string) row["Path"], sPath)) {
bFound = true;
time = File.GetLastWriteTime(file);
attr = File.GetAttributes(file);
hidden = ((attr & FileAttributes.Hidden) == FileAttributes.Hidden) ? ')' : ' ';
readOnly = ((attr & FileAttributes.ReadOnly) == FileAttributes.ReadOnly) ? ']' : ' ';
system = ((attr & FileAttributes.System) == FileAttributes.System) ? '}' : ' ';
row["Time"] = time;
row["Attr"] = attr;
row["Hidden"] = hidden;
row["ReadOnly"] = readOnly;
row["System"] = system;
break;
}
}

if (!bFound) {
addTableRow(mdiChild.tbl, sPath);
}
mdiChild.bs.EndEdit();
} // refresh_Helper method

void menuEditStampTagged_Click(object sender, EventArgs e) {
if (abortInZip()) return;
App.say("Stamp Date and Time");
string[] aDirs, aFiles;
string[] aPaths = list_Helper(out aDirs, out aFiles, 1);
if (aPaths.Length == 0) return;

DateTime dDate = (DateTime) Field_Helper("Time");
string sYear = dDate.Year.ToString();
string sMonth = dDate.Month.ToString();
string sDay = dDate.Day.ToString();
string sHour = dDate.Hour.ToString();
string sMinute = dDate.Minute.ToString();
string sSecond = dDate.Second.ToString();
string[] aFields = {"Year", "Month", "Day", "Hour", "Minute", "Second"};
string[] aValues = {sYear, sMonth, sDay, sHour, sMinute, sSecond};
ArrayList list = Homer.LbcAsk.fieldDialog("Fields", aFields, aValues);
if (list.Count == 0) return;

try {
int iYear = Int32.Parse((string) list[0]);
int iMonth = Int32.Parse((string) list[1]);
int iDay = Int32.Parse((string) list[2]);
int iHour = Int32.Parse((string) list[3]);
int iMinute = Int32.Parse((string) list[4]);
int iSecond = Int32.Parse((string) list[5]);
dDate = new DateTime(iYear, iMonth, iDay, iHour, iMinute, iSecond);
}
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
return;
}

for (int i = 0; i < aPaths.Length; i++) {
string sPath = aPaths[i];
string sName = Path.GetFileName(sPath);
App.say(sName);
if (Directory.Exists(sPath)) {
try {
File.SetLastWriteTime(sPath, dDate);
}
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
return;
}
refresh_Helper(sPath);
}
else if (File.Exists(sPath) ){
try {
File.SetLastWriteTime(sPath, dDate);
}
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
return;
}
refresh_Helper(sPath);
}
else App.say(sName + " not found!");
}
App.say("Done!", true);
} // menuEditStampTagged_Click method

public void attribute_Helper(FileAttributes flag, bool on) {
string[] aDirs, aFiles;
string[] aPaths = list_Helper(out aDirs, out aFiles, 1);
if (aPaths.Length == 0) return;

for (int i = 0; i < aPaths.Length; i++) {
string sPath = aPaths[i];
string sName = Path.GetFileName(sPath);
FileAttributes attr = File.GetAttributes(sPath);
App.say(sName);
if (Directory.Exists(sPath)) {
try {
if (on) File.SetAttributes(sPath, attr | flag);
else File.SetAttributes(sPath, (attr | flag) ^ flag);
}
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
return;
}
refresh_Helper(sPath);
}
else if (File.Exists(sPath) ){
try {
if (on) File.SetAttributes(sPath, attr | flag);
else File.SetAttributes(sPath, (attr | flag) ^ flag);
}
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
return;
}
refresh_Helper(sPath);
}
else App.say(sName + " not found!");
}
App.say("Done!", true);
} // attribute_Helper method

void menuEditHideTagged_Click(object sender, EventArgs e) {
if (abortInZip()) return;
App.say("Hide");
attribute_Helper(FileAttributes.Hidden, true);
} // menuEditHideTagged_Click method

void menuEditShowTagged_Click(object sender, EventArgs e) {
if (abortInZip()) return;
App.say("Show");
attribute_Helper(FileAttributes.Hidden, false);
} // menuEditShowTagged_Click method

void menuEditReadOnlyTagged_Click(object sender, EventArgs e) {
if (abortInZip()) return;
App.say("ReadOnly");
attribute_Helper(FileAttributes.ReadOnly, true);
} // menuEditReadOnlyTagged_Click method

void menuEditReadWriteTagged_Click(object sender, EventArgs e) {
if (abortInZip()) return;
App.say("ReadWrite");
attribute_Helper(FileAttributes.ReadOnly, false);
} // menuEditReadWriteTagged_Click method

void menuEditSystemTagged_Click(object sender, EventArgs e) {
if (abortInZip()) return;
App.say("System");
attribute_Helper(FileAttributes.System, true);
} // menuEditSystemTagged_Click method

void menuEditGeneralTagged_Click(object sender, EventArgs e) {
if (abortInZip()) return;
App.say("General");
attribute_Helper(FileAttributes.System, false);
} // menuEditGeneralTagged_Click method

void menuEditPathToClipboard_Click(object sender, EventArgs e) {
if (abortInZip()) return;
App.say("Path to Clipboard");
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
int i = mdiChild.bs.Position;
string path = (string) mdiChild.tbl.DefaultView[i]["Path"];
Clipboard.SetText(path);
path = Clipboard.GetText();
App.say(path);
} // menuEditPathToClipboard_Click method

void menuEditShortPathToClipboard_Click(object sender, EventArgs e) {
if (abortInZip()) return;
App.say("Short path to Clipboard");
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
int i = mdiChild.bs.Position;
string Path = (string) mdiChild.tbl.DefaultView[i]["Path"];
Path = Homer.Util.getShortPath(Path);
Clipboard.SetText(Path);
Path = Clipboard.GetText();
App.say(Path);
} // menuEditShortPathToClipboard_Click method

void menuEditFullFolderToClipboard_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
string sDir = mdiChild.Text;
Clipboard.SetText(sDir);
sDir = Clipboard.GetText();
App.say(sDir);
} // menuEditFullFolderToClipboard_Click method

void menuEditClearClipboard_Click(object sender, EventArgs e) {
Homer.SuiteCommands.clearClipboard();
} // menuEditClearClipboard_Click method

// Save Clipboard: the kit's one copy, as in DbDo and EdSharp (19 October 2026).
void menuEditExportClipboardToFile_Click(object sender, EventArgs e) {
Homer.SuiteCommands.saveClipboard(this);
} // menuEditExportClipboardToFile_Click method

// jumpMatch: whether a row answers the Jump text. A lone > < ) ( ] [ } or { asks
// for a mark or an attribute, as it always has; anything else is the Homer search
// syntax read against the name (31 October 2026, kit 1.95.0): a plain word is
// found anywhere in it, *.md is a name ending in .md, red & blue holds both.
bool jumpMatch(DataRowView row, string s) {
char tagged = (char) row["Tagged"];
char hidden = (char) row["Hidden"];
char readOnly = (char) row["ReadOnly"];
char system = (char) row["System"];
if (s == ">") return tagged == '>';
if (s == "<") return tagged == ' ';
if (s == ")") return hidden == ')';
if (s == "(") return hidden == ' ';
if (s == "]") return readOnly == ']';
if (s == "[") return readOnly == ' ';
if (s == "}") return system == '}';
if (s == "{") return system == ' ';
return Homer.Search.isMatch(((string) row["Name"]).Trim(), s, true);
} // jumpMatch method

void jump_Helper(int iStart) {
// Forward from iStart to the last item. NO WRAPPING (20 December 2026, kit 1.470.0,
// Jamal: separate forward and backward searches are meant to mean something, so
// past the last item is "No match", the cursor stays put, and Jump Back is how to
// look above). F3 and Shift+F3 are the same search in two directions, so they
// find the same things and say the same thing when there is nothing.
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
DataView view = mdiChild.tbl.DefaultView;
int iCount = view.Count;
if (iCount == 0) { App.say("No items!", true); return; }
for (int i = Math.Max(iStart, 0); i < iCount; i++) {
if (jumpMatch(view[i], App.sJumpText)) { mdiChild.bs.Position = i; return; }
}
Homer.Log.info("Jump: no match for " + App.sJumpText + " below item " + iStart);
App.say(Homer.Search.NoMatch, true);
} // jump_Helper method

void jumpBack_Helper(FolderWindow mdiChild) {
// The same match as jump_Helper, looked for upwards -- marks and attributes
// included now, so Shift+F3 repeats exactly what Control+J asked for.
DataView view = mdiChild.tbl.DefaultView;
int iCount = view.Count;
if (iCount == 0) { App.say("No items!", true); return; }
// From the item above the cursor up to the first, never going round (kit 1.470.0).
int iFrom = Math.Min(mdiChild.bs.Position - 1, iCount - 1);
for (int i = iFrom; i >= 0; i--) {
if (jumpMatch(view[i], App.sJumpText)) { mdiChild.bs.Position = i; return; }
}
Homer.Log.info("Jump back: no match for " + App.sJumpText + " above item " + mdiChild.bs.Position);
App.say(Homer.Search.NoMatch, true);
} // jumpBack_Helper method

void menuNavigateJump_Click(object sender, EventArgs e) {
bLastSearchWasKeywords = false;
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
if (mdiChild.sJumpText == null) mdiChild.sJumpText = App.sJumpText;
string sText = Homer.LbcAsk.input("Jump", "Text", mdiChild.sJumpText, "Jump");
if (sText.Length == 0) return;
// From just below the cursor, a new term as much as a repeated one: starting a new
// term at the top went round to items above the cursor (kit 1.470.0).
int iStart = mdiChild.bs.Position + 1;
mdiChild.sJumpText = sText;
App.sJumpText = sText;
jump_Helper(iStart);
} // menuNavigateJump_Click method

void menuNavigateReverseJump_Click(object sender, EventArgs e) {
bLastSearchWasKeywords = false;
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
if (mdiChild.sJumpText == null) mdiChild.sJumpText = App.sJumpText;
string sText = Homer.LbcAsk.input("Reverse Jump", "Text", mdiChild.sJumpText, "Reverse Jump");
if (sText.Length == 0) return;
mdiChild.sJumpText = sText;
App.sJumpText = sText;
jumpBack_Helper(mdiChild);
} // menuNavigateReverseJump_Click method

void menuNavigateJumpAgain_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
int iStart = mdiChild.bs.Position + 1;
jump_Helper(iStart);
} // menuNavigateJumpAgain_Click method

void keywords_Helper(int iStart) {
keywords_Helper(iStart, true);
} // keywords_Helper method

void keywords_Helper(int iStart, bool bForward) {
// Go to the next item whose CONTENT matches the keywords.
//
// TWO THINGS WERE WRONG HERE, and both are worth naming.
//
// It read every file with file2String, which hands back the bytes as they are.
// For a .txt that is the text; for a Word document, a PDF or a spreadsheet it
// is compressed rubbish, and a keyword could never match however plainly the
// words appeared on the page. Anything not readable as text now goes through
// the same extractor the rest of FileDir uses, so the search sees what a reader
// would see.
//
// And it matched with a plain Contains, so the star in a keyword was matched
// as a star. The syntax is now the one the command has always claimed: & for
// all of them, | for any of them, and * for anything in the middle.
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
DataView view = mdiChild.tbl.DefaultView;
int iCount = view.Count;
if (iCount == 0) { App.say("No items!", true); return; }
string sPattern = App.sKeywordsText.ToLower();
App.say("Searching");

// Each file is read once per search, however many keywords there are.
Dictionary<string, string> dRead = new Dictionary<string, string>();
int iChecked = 0;
// Down to the last item, or up to the first, never going round (kit 1.470.0).
int iStep = bForward ? 1 : -1;
for (int i = bForward ? Math.Max(iStart, 0) : Math.Min(iStart, iCount - 1); i >= 0 && i < iCount; i += iStep) {
DataRowView row = view[i];
string sPath = (string) row["Path"];
string sBody;
if (!dRead.TryGetValue(sPath, out sBody)) {
sBody = keywordText_Helper(sPath);
dRead[sPath] = sBody;
}
iChecked++;
if (!Homer.LbcDialog.keywordsMatch(sBody, sPattern)) continue;
mdiChild.bs.Position = i;
Homer.Log.info("Keywords: " + sPattern + " found in " + sPath + " after " + iChecked + " files");
return;
}
Homer.Log.info("Keywords: " + sPattern + " not found in " + iChecked + " files " + (bForward ? "below" : "above") + " the cursor");
App.say(Homer.Search.NoMatch, true);
} // keywords_Helper method

string keywordText_Helper(string sPath) {
// The words in a file, whatever the file is.
//
// A plain text file is read as it stands. Anything else -- a Word document, a
// PDF, a spreadsheet, a web page -- goes through the converter, which is what
// makes the difference between searching a document and searching its
// compression.
try {
if (Homer.Conversion.readableAsText(sPath)) return Homer.Util.file2String(sPath).ToLower();
string sError;
string sText = Homer.Conversion.toPlainText(sPath, out sError);
if (sText.Length > 0) return sText.ToLower();
// The converter had nothing to offer, so the bytes are all there is. A match
// in them is still a match.
return Homer.Util.file2String(sPath).ToLower();
}
catch (Exception ex) {
Homer.Log.info("Keywords: could not read " + sPath + ": " + ex.Message);
return "";
}
} // keywordText_Helper method

void menuNavigateKeywords_Click(object sender, EventArgs e) {
if (abortInZip()) return;
App.say("Keywords");
bLastSearchWasKeywords = true;
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
if (mdiChild.sKeywordsText == null) mdiChild.sKeywordsText = App.sKeywordsText;
string sText = Homer.LbcAsk.input("Keywords", "Text", mdiChild.sKeywordsText, "Keywords");
if (sText.Length == 0) return;
// From just below the cursor, a new term as much as a repeated one (kit 1.470.0).
int iStart = mdiChild.bs.Position + 1;
mdiChild.sKeywordsText = sText;
App.sKeywordsText = sText;
keywords_Helper(iStart);
} // menuNavigateKeywords_Click method

// WHICH SEARCH DOES F3 REPEAT? Whichever was used last. One key for "again"
// is the Homer pattern, and a person who has just searched knows what they
// searched for.
bool bLastSearchWasKeywords = false;

void menuNavigateKeywordsBack_Click(object sender, EventArgs e) {
if (abortInZip()) return;
App.say("Reverse keywords");
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
if (mdiChild.sKeywordsText == null) mdiChild.sKeywordsText = App.sKeywordsText;
string sText = Homer.LbcAsk.input("Keywords back", "Text", mdiChild.sKeywordsText, "Keywords");
if (sText.Length == 0) return;
mdiChild.sKeywordsText = sText;
App.sKeywordsText = sText;
bLastSearchWasKeywords = true;
keywords_Helper(mdiChild.bs.Position - 1, false);
} // menuNavigateKeywordsBack_Click method

void menuNavigateSearchAgain_Click(object sender, EventArgs e) {
if (abortInZip()) return;
if (bLastSearchWasKeywords) menuNavigateKeywordsAgain_Click(sender, e);
else menuNavigateJumpAgain_Click(sender, e);
} // menuNavigateSearchAgain_Click method

void menuNavigateSearchBack_Click(object sender, EventArgs e) {
if (abortInZip()) return;
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
if (bLastSearchWasKeywords) {
App.say("Keywords back");
keywords_Helper(mdiChild.bs.Position - 1, false);
return;
}
App.say("Jump back");
jumpBack_Helper(mdiChild);
} // menuNavigateSearchBack_Click method

void menuNavigateKeywordsAgain_Click(object sender, EventArgs e) {
if (abortInZip()) return;
App.say("Keywords again");
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
int iStart = mdiChild.bs.Position + 1;
keywords_Helper(iStart);
} // menuNavigateKeywordsAgain_Click method

public void filter_Helper(Frame frame, FolderWindow mdiChild, string sText) {
// THE HOMER SEARCH SYNTAX (31 October 2026, kit 1.95.0). The filter was a
// DataView LIKE expression built from the pattern: it took * and | but not &, ?
// or !, and an apostrophe or a bracket in the pattern made it say "Invalid
// expression". Each name is now tested by Homer.Search, read as a name, and the
// view shows the rows marked Shown. *.doc|*.rtf, report, !*.bak and chap?? all
// mean what the help says; * alone, or nothing, shows every item.
string sOldText = sText;
string sOldFilter = mdiChild.bs.Filter;
int iOldPosition = mdiChild.bs.Position;
int iOldCount = mdiChild.bs.Count;
sText = (sText ?? "").Trim();
if (sText == "*" || sText.Length == 0) mdiChild.bs.Filter = "";
else {
DataTable tbl = mdiChild.tbl;
if (!tbl.Columns.Contains("Shown")) {
DataColumn colShown = tbl.Columns.Add("Shown", typeof(bool));
colShown.DefaultValue = true;
}
List<List<Homer.Search.Term>> llPattern = Homer.Search.parse(sText);
foreach (DataRow row in tbl.Rows) {
string sName = (row["Name"] as string ?? "").Trim();
row["Shown"] = Homer.Search.isMatch(sName, llPattern, true, false);
}
mdiChild.bs.Filter = "Shown = true";
}
mdiChild.bs.EndEdit();
if (sText != "*" && sText != "" && mdiChild.bs.Count == 0) {
//App.say("No items.");
string sChoice = Homer.LbcAsk.confirmDialog("Confirm", "No items match the filter.  Clear it?", "Y");
if (sChoice == "Y") {
// The view now shows every item: the Shown marks hold this filter's answer,
// which is none, so the earlier filter cannot simply be restored by its
// expression.
sText = "*";
mdiChild.bs.Filter = "";
mdiChild.bs.Position = iOldPosition;
mdiChild.sFilterText = sText;
App.sFilterText = sText;
App.sDefaultFilter = sText;
return;
}
}
mdiChild.bs.Position = 0;
mdiChild.sFilterText = sText;
App.sFilterText = sText;
} // filter_Helper method

void menuNavigateSetFilter_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
if (mdiChild.sFilterText == null) mdiChild.sFilterText = App.sFilterText;
string sText = Homer.LbcAsk.input("Filter", "Expression", mdiChild.sFilterText, "Filter");
if (sText.Length == 0) return;

filter_Helper(App.frame, mdiChild, sText);
status_Helper(App.frame, (FolderWindow) App.frame.ActiveMdiChild);
} // menuNavigateSetFilter_Click method

void menuNavigateClearFilter_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
if (mdiChild.sFilterText == null) mdiChild.sFilterText = App.sFilterText;
string sText = "*";
mdiChild.sFilterText = sText;
App.sFilterText = sText;
if (sText.Length == 0) return;
filter_Helper(App.frame, mdiChild, sText);
status_Helper(App.frame, (FolderWindow) App.frame.ActiveMdiChild);
} // menuNavigateClearFilter_Click method

void menuNavigateBeginningFile_Click(object sender, EventArgs e) {
if (App.DirsBeforeFiles) App.say("Beginning file");
else App.say("Beginning subfolder");
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
DataView view = mdiChild.tbl.DefaultView;
bool bFound = false;
for (int i = 0; i < view.Count; i++) {
//if (File.Exists((string) view[i]["Path"])) {
if (((char) view[i]["Type"]) == (App.DirsBeforeFiles ? ' ' : '\\')) {
mdiChild.bs.Position = i;
bFound = true;
break;
}
}
if (!bFound) App.say("Not found.");
} // menuNavigateBeginningFile_Click method

void menuNavigateBeginningTagged_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
DataView view = mdiChild.tbl.DefaultView;
bool bFound = false;
for (int i = 0; i < view.Count; i++) {
if ((char) view[i]["Tagged"] == '>') {
mdiChild.bs.Position = i;
bFound = true;
break;
}
}
if (!bFound) App.say("Not found.");
} // menuNavigateBeginningTagged_Click method

void menuNavigateEndTagged_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
DataView view = mdiChild.tbl.DefaultView;
bool bFound = false;
for (int i = view.Count - 1; i >= 0; i--) {
if ((char) view[i]["Tagged"] == '>') {
mdiChild.bs.Position = i;
bFound = true;
break;
}
}
if (!bFound) App.say("Not found.");
} // menuNavigateEndTagged_Click method

void menuNavigateNextTagged_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
DataView view = mdiChild.tbl.DefaultView;
bool bFound = false;
for (int i = mdiChild.bs.Position + 1; i < view.Count; i++) {
if ((char) view[i]["Tagged"] == '>') {
mdiChild.bs.Position = i;
bFound = true;
break;
}
}
if (!bFound) App.say("Not found.");
} // menuNavigateNextTagged_Click method

void menuNavigatePreviousTagged_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
DataView view = mdiChild.tbl.DefaultView;
bool bFound = false;
for (int i = mdiChild.bs.Position - 1; i >= 0; i--) {
if ((char) view[i]["Tagged"] == '>') {
mdiChild.bs.Position = i;
bFound = true;
break;
}
}
if (!bFound) App.say("Not found.");
} // menuNavigatePreviousTagged_Click method

void menuNavigateInitialChange_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
DataView view = mdiChild.tbl.DefaultView;
bool bFound = false;
string s1 = (string) view[mdiChild.bs.Position]["Name"];
s1 = s1.Substring(0, 1).ToLower();
//Homer.LbcAsk.show(s1);
for (int i = mdiChild.bs.Position + 1; i < view.Count; i++) {
string s2 = (string) view[i]["Name"];
s2 = s2.Substring(0, 1).ToLower();
if (s1 != s2) {
mdiChild.bs.Position = i;
bFound = true;
break;
}
}
if (!bFound) App.say("Not found.");
} // menuNavigateInitialChange_Click method

void menuNavigateExtensionChange_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
DataView view = mdiChild.tbl.DefaultView;
bool bFound = false;
string s1 = (string) view[mdiChild.bs.Position]["Ext"];
s1 = s1.ToLower();
for (int i = mdiChild.bs.Position + 1; i < view.Count; i++) {
string s2 = (string) view[i]["Ext"];
s2 = s2.ToLower();
if (s1 != s2) {
mdiChild.bs.Position = i;
bFound = true;
break;
}
}
if (!bFound) App.say("Not found.");
} // menuNavigateExtensionChange_Click method

// TWICE SPELLS OR SHOWS (17 November 2026): testSay heard this command say the same thing on its second press. The
// suite's rule, KeyMap.answer, spells a short value on a second press and shows a longer one in a window.
void menuQueryDate_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
int i = mdiChild.bs.Position;
DateTime dt = (DateTime) mdiChild.tbl.DefaultView[i]["Time"];
Homer.KeyMap.answerPrecise("Date", dt.ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture), "date:", dt.ToLongDateString() + " at " + dt.ToLongTimeString());
status_Helper(App.frame, (FolderWindow) App.frame.ActiveMdiChild);
} // menuQueryDate_Click method

public string convert2Text(string sFile) {
bool bBlankDefault = false;
return convert2Text(sFile, bBlankDefault);
} // convert2Text method

public string convert2Text(string sFile, bool bBlankDefault) {
// The text of a file, for Say Contents, Append to Clipboard, Translate File
// and Chat about File alike.  One chain for all of them, in Homer.Conversion.
//
// It used to send five extensions straight to 2htm and read the raw bytes of
// anything else.  Two things were wrong with that.  2htm reaches Office through
// COM for the legacy formats, so on a computer without Office it returned
// success and produced nothing, and Say Contents said nothing at all -- which
// is exactly what happened in testing.  And reading raw bytes put the innards
// of a zip on the clipboard.
//
// Now Pandoc goes first, the Open XML formats are read here, and 2htm is the
// last resort for PDF and the 1997 Office formats.  A failure says which tool
// was tried and why, out loud and in the log, rather than leaving a silence.
string sName = Path.GetFileName(sFile);
if (!File.Exists(sFile)) {
App.say(sName + " not found!");
return "";
}
string sError;
string sText = Homer.Conversion.toPlainText(sFile, out sError);
if (sText.Length > 0) return sText;
Homer.Log.info("No text from " + sName + ": " + sError);
if (bBlankDefault) return "";
// Said rather than shown: this is called from commands that speak, and a box
// in the middle of a batch of twenty files would stop the batch.
App.say(sName + ": " + (sError.Length > 0 ? sError : "no text could be read"));
return "";
} // convert2Text method

public string[] getTagged() {
FolderWindow mdiChild = (FolderWindow) App.frame.ActiveMdiChild;
if (mdiChild == null) return new string[] {};
StringBuilder sb = new StringBuilder();
foreach (DataRow row in mdiChild.tbl.Rows) if ((Char) row["Tagged"] == '>') sb.Append((string) row["Path"] + "\n");
string[] aPaths = sb.ToString().Trim().Split('\n');
if (aPaths.Length == 1 && aPaths[0] == "") aPaths = new string[] {};
return aPaths;
} // getTagged method

public int applyTagged(string[] aPaths) {
FolderWindow mdiChild = (FolderWindow) App.frame.ActiveMdiChild;
if (mdiChild == null) return 0;
int iCount = 0;
foreach (DataRow row in mdiChild.tbl.Rows) if (Array.IndexOf(aPaths, (string) row["Path"]) >= 0) {
iCount ++;
row["Tagged"] = '>';
}
return iCount;
} // applyTagged method

public string getName(string sPath) {
string sName = sPath;
if (sName.EndsWith("/")) sName = sName.Substring(0, sName.Length - 1);
return Path.GetFileName(sName);
} // getName method

public string[] list_Helper(out string[] aDirs, out string[] aFiles, int iTagged) {
return list_Helper(out aDirs, out aFiles, iTagged, iTagged == 1);
} // list_Helper method

// MARKED OR CURRENT (17 November 2026). With iTagged 1 a command acts on the marked items in view, or on the current
// one when none is marked. Jamal marks files for a batch copy, move or zip, meets one he wants to treat on its own, and
// the command took every marked one. Now, when marked items are in view (unless the one marked item is the current
// one), the kit's Marked or Current dialog asks, titled with the command's name: Marked items (with their count) is the default, so
// Enter does what it always did; Current item, or C, takes the one under the cursor. Cancel gives an empty list, which
// every caller takes as nothing to do. bAsk false is for a Say command, such as Say Selected, which must never ask.
public string[] list_Helper(out string[] aDirs, out string[] aFiles, int iTagged, bool bAsk) {
string sPathList = "";
string sDirList = "";
string sFileList = "";
FolderWindow mdiChild = App.frame.getActiveChild();
DataView view = mdiChild.tbl.DefaultView;
if (iTagged == 1 && bAsk) {
int iMarkedInView = 0;
foreach (DataRowView rowCount in view) if ((char) rowCount["Tagged"] == '>') iMarkedInView++;
int iAt = mdiChild.bs.Position;
bool bCurrentMarked = iAt >= 0 && iAt < view.Count && (char) view[iAt]["Tagged"] == '>';
// ASKED WHENEVER ANY ARE MARKED (17 November 2026, evening): Control+Z with folders marked and the cursor on one of
// them asked nothing, nor did it after Mark All. Only when the one marked item is the current one is there no question.
if (iMarkedInView > 0 && !(iMarkedInView == 1 && bCurrentMarked) && iAt >= 0 && iAt < view.Count) {
string sAnswer = Homer.LbcAsk.markedOrCurrent(Homer.KeyMap.sRunningName, iMarkedInView, "item", "items", bCurrentMarked);
if (sAnswer == "") {
aDirs = new string[0];
aFiles = new string[0];
return new string[0];
}
if (sAnswer == "current") iTagged = 2;   // 2: the current item alone, as when nothing is marked
}
}
foreach (DataRowView row in view) {
char c = (char) row["Tagged"];
if (iTagged == 2) continue;
if ((iTagged == 1 && c == ' ') || (iTagged == -1 && c == '>')) continue;
string sPath = (string) row["Path"];
sPathList += sPath + "\n";
//if (Directory.Exists(sPath)) sDirList += sPath + "\n";
if (((char) row["Type"]) == '\\') sDirList += sPath + "\n";
else sFileList += sPath + "\n";
}
aDirs = sDirList.Trim().Split('\n');
aFiles = sFileList.Trim().Split('\n');
int iDirCount = aDirs.Length;
if (sDirList.Length == 0) iDirCount = 0;
int iFileCount = aFiles.Length;
if (sFileList.Length == 0) iFileCount = 0;
string sYield = iDirCount.ToString() + " marked folder";
if (iTagged == -1) sYield = sYield.Replace("marked", "unmarked");
if (iTagged == 0) sYield = sYield.Replace("marked", "");
if (iDirCount != 1) sYield += "s";
if (iDirCount > 0) App.say(sYield);

//revert
if (iDirCount >=0 ) sYield = iFileCount.ToString() + " marked file";
else sYield = "and " + iFileCount.ToString() + " file";
if (iTagged == -1) sYield = sYield.Replace("marked", "unmarked");
if (iTagged == 0) sYield = sYield.Replace("marked", "");
if (iFileCount != 1) sYield += "s";
if (iFileCount > 0) App.say(sYield);

if (iDirCount + iFileCount == 0) {
int i = mdiChild.bs.Position;
if (i < 0) App.say("No folder or file.");
else {
sPathList = (string) view[i]["Path"];
//if (Directory.Exists(sPathList)) {
if (((char) view[i]["Type"]) == '\\') {
App.say("Current folder");
aDirs = sPathList.Trim().Split('\n');
}
else App.say("Current file");
aFiles = sPathList.Trim().Split('\n');
}
}
return sPathList.Trim().Split('\n');
} // list_Helper method

// THE READ LEAN FAMILY (21 November 2026), as in DbDo: the items' names, each its own utterance through the kit's
// ReadAloud, so any key stops the reading; a second press shows them in a window instead.
void menuQueryList_Click(object sender, EventArgs e) { readLean_Helper(false, false); }
void menuQueryListCurrent_Click(object sender, EventArgs e) { readLean_Helper(false, true); }
void menuQueryListCurrentTagged_Click(object sender, EventArgs e) { readLean_Helper(true, true); }

bool readLean_Helper(bool bMarkedOnly, bool bFromCurrent) {
bool bShow = Homer.KeyMap.iPressCount == 2;
int i, iStart;
List<string> lsNames = new List<string>();
string sCommand = "Read Lean" + (bMarkedOnly ? " Marked" : "") + (bFromCurrent ? " from Current" : "");
if (bShow) Homer.ReadAloud.stop(true);
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return false;
DataView view = mdiChild.tbl.DefaultView;
iStart = bFromCurrent ? mdiChild.bs.Position : 0;
if (iStart < 0) iStart = 0;
for (i = iStart; i < view.Count; i++) {
if (bMarkedOnly && (char) view[i]["Tagged"] != '>') continue;
lsNames.Add(view[i]["DisplayFields"].ToString());
}
if (lsNames.Count == 0) {
App.say(bMarkedOnly ? "No marked items." : "No items.");
return false;
}
if (bShow) {
Homer.LbcAsk.infoDialog(sCommand, string.Join(Environment.NewLine, lsNames.ToArray()), false);
return true;
}
Homer.ReadAloud.start(sCommand, lsNames, null);
return true;
} // readLean_Helper method

void MenuQuerySelected_Click(object sender, EventArgs e) {
string[] aDirs, aFiles;
string[] aPaths = list_Helper(out aDirs, out aFiles, 1, false);
//foreach (string aPath in aPaths) App.say(Path.GetFileName(aPath));
foreach (string sPath in aPaths) App.say(getName(sPath));
}
// querySelected_Click method

void menuQueryListTagged_Click(object sender, EventArgs e) { readLean_Helper(true, false); }

void menuQueryListFiles_Click(object sender, EventArgs e) {
App.say("List files");
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
int iItemCount = 0;
foreach (DataRowView row in mdiChild.tbl.DefaultView) {
if ((char) row["Type"] == ' ') {
App.say(row["DisplayFields"]);
iItemCount++;
}
}
if (iItemCount == 0) App.say("No items.");
} // menuQueryListFiles_Click method

// TWICE SPELLS OR SHOWS (17 November 2026): testSay heard this command say the same thing on its second press. The
// suite's rule, KeyMap.answer, spells a short value on a second press and shows a longer one in a window.
void menuQuerySize_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
int i = mdiChild.bs.Position;
long lSize = (long) mdiChild.tbl.DefaultView[i]["Size"];
if (lSize == -1) {
// A folder's size is not known until it is added up, which can take a moment
// on a large tree.
App.say("Adding up");
string sDir = (string) mdiChild.tbl.DefaultView[i]["Path"];
DirectoryInfo di = new DirectoryInfo(sDir);
lSize = App.DirSize(di);
mdiChild.tbl.DefaultView[i]["Size"] = lSize;
}
// The friendly form, because this command is answering "how big is it" and a
// nine-digit number is not an answer anybody keeps in their head. The exact
// count is still in the list itself and in the status line for when it matters.
// THE EXACT SIZE ON A SECOND PRESS (26 November 2026, Jamal: a more precise reading is what a double press is for):
// the first press says "1 KB", the second spells the size in bytes.
Homer.KeyMap.answerPrecise("Size", lSize.ToString(System.Globalization.CultureInfo.InvariantCulture) + " bytes", "size: " + App.sizeFriendly(lSize));
status_Helper(App.frame, (FolderWindow) App.frame.ActiveMdiChild);
} // menuQuerySize_Click method

public string Path_Helper() {
FolderWindow mdiChild = App.frame.getActiveChild();
int i = mdiChild.bs.Position;
if (i >=0 ) return (string) mdiChild.tbl.DefaultView[i]["Path"];
else return "";
} // Path_Helper Method

public object Field_Helper(string sField) {
FolderWindow mdiChild = App.frame.getActiveChild();
int i = mdiChild.bs.Position;
if (i >=0) return mdiChild.tbl.DefaultView[i][sField];
else return null;
} // Field_Helper Method

public static void status_Helper(Frame frame, FolderWindow mdiChild) {
int i = mdiChild.bs.Position;
if (i < 0) return;
//Homer.LbcAsk.show(i, "position");
DataView view = mdiChild.tbl.DefaultView;
DateTime dDate = (DateTime) view[i]["Time"];
long lSize = (long) view[i]["Size"];
if (mdiChild.sFilterText == null || mdiChild.sFilterText == "" || mdiChild.sFilterText == "*") {
//frame.statusLabel.Text = String.Format("Date: {0}\tSize: {1}\tOrder:
frame.statusLabel.Text = String.Format("Date: {0}   Size: {1}   Order: {2}", (dDate.ToShortDateString() + " " + dDate.ToShortTimeString()), Homer.Util.formatBytes(lSize), frame.hashOrder[mdiChild.sOrderText]);
}
//else frame.statusLabel.Text = String.Format("Date: {0}\tSize: {1
else frame.statusLabel.Text = String.Format("Date: {0}   Size: {1}   Order: {2}   Filter: {3}", (dDate.ToShortDateString() + " " + dDate.ToLongTimeString()), Homer.Util.formatBytes(lSize), frame.hashOrder[mdiChild.sOrderText], mdiChild.sFilterText);
} // status_Helper method

void menuQueryPath_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
Homer.KeyMap.answer("Path", mdiChild.InZip ? "path in archive:" : "path:", Path_Helper());
} // menuQueryPath_Click method

// TWICE SPELLS OR SHOWS (17 November 2026): testSay heard this command say the same thing on its second press. The
// suite's rule, KeyMap.answer, spells a short value on a second press and shows a longer one in a window.
void menuQueryName_Click(object sender, EventArgs e) {
Homer.KeyMap.answer("Item Name", Path.GetFileName(Path_Helper()));
if (Homer.KeyMap.iPressCount == 1 && (char) Field_Helper("Tagged") == '>') App.say("Marked");
} // menuQueryName_Click method

// FOLDER NAME SAYS THE PATH TOO (19 October 2026, key decision for FileDir). The
// Folder command (Control+Apostrophe) said the full path; the suite's Save Clipboard
// takes that key, and no word-initial key was free for it. So Folder Name says the
// folder's name, then its full path, as DbDo's Say Database gives a name and where
// it is: one press speaks both, two spell them, three show them in a window to copy.
void menuQueryFolderName_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
string sDir = mdiChild.Text;
Homer.KeyMap.answer("Folder", Path.GetFileName(sDir.TrimEnd('\\')), sDir);
} // menuQueryFolderName_Click method

// The suite's shared commands, each the kit's one copy (19 October 2026).
void menuEditAppendClipboard_Click(object sender, EventArgs e) { Homer.SuiteCommands.appendClipboard(this); }
void menuHelpReadMe_Click(object sender, EventArgs e) { Homer.SuiteCommands.openReadMe(); }

// PLAY TUTORIALS (19 October 2026), Alt+F12 as in every Homer app: the ten walks in the Homer
// Player, paused on the first, so Enter plays it and Down Arrow moves to the next. The installed
// help folder first, then the one beside a development build -- the same code DbDo uses.
void menuHelpPlayTutorials_Click(object sender, EventArgs e) {
foreach (string sHelp in new string[] { Homer.Paths.shippedHelp(), Path.Combine(Path.GetDirectoryName(Application.StartupPath) ?? "", "help") }) {
if (Homer.MediaPlayer.playTutorials(this, "FileDir", sHelp)) return;
}
Homer.LbcMessage.show(this, "The tutorials are not here.\r\n\r\nThey ship with FileDir in the help folder of the installation. In a source folder, the build speaks them.", "Play Tutorials", MessageBoxButtons.OK, MessageBoxIcon.Information);
} // menuHelpPlayTutorials_Click method
void menuHelpHotkeysPage_Click(object sender, EventArgs e) { Homer.SuiteCommands.openHotkeys(this); }

// TWICE SHOWS (17 November 2026): the parts go to the suite's KeyMap.answer, so a second press shows them in a window
// rather than saying them again, as testSay heard.
void menuQueryType_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
int i = mdiChild.bs.Position;
string ext = (string) mdiChild.tbl.DefaultView[i]["Ext"];
string sPath = (string) mdiChild.tbl.DefaultView[i]["Path"];
List<string> lsParts = new List<string>();
lsParts.Add("type: " + ext);
char type = (char) mdiChild.tbl.DefaultView[i]["Type"];
lsParts.Add(type == '\\' ? "Folder" : Homer.Util.getPathType(sPath));
if ((char) mdiChild.tbl.DefaultView[i]["Hidden"] == ')') lsParts.Add("Hidden");
if ((char) mdiChild.tbl.DefaultView[i]["ReadOnly"] == ']') lsParts.Add("ReadOnly");
if ((char) mdiChild.tbl.DefaultView[i]["System"] == '}') lsParts.Add("System");
Homer.KeyMap.answer("Type", lsParts.ToArray());
status_Helper(App.frame, (FolderWindow) App.frame.ActiveMdiChild);
} // menuQueryType_Click method

void menuQueryTypeExtended_Click(object sender, EventArgs e) {
// Everything known about this file, from three sources, as one plain list of
// field names and values sorted by name without regard to capitalization.
//
// One sorted list rather than three sections on purpose.  Somebody looking for
// "Artist" should not have to know whether Windows, the file association, or
// ExifTool is the one that knows it, nor read three lists to find out.  With a
// screen reader, first-letter navigation through one alphabetical list beats
// arrowing through three groupings every time.
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
string sPath = Path_Helper();
System.Collections.Generic.List<string[]> lsPairs = new System.Collections.Generic.List<string[]>();

// 1. The Windows shell properties, which is what this command showed before.
foreach (string sLine in App.getShellProperties(sPath).Replace("\r\n", "\n").Split('\n')) {
int iEquals = sLine.IndexOf(" = ");
if (iEquals < 1) continue;
lsPairs.Add(new string[] {sLine.Substring(0, iEquals).Trim(), sLine.Substring(iEquals + 3).Trim()});
}

// 2. What the file association says.
try {
string sExt = Path.GetExtension(sPath);
FileAssociationInfo fa = new FileAssociationInfo(sExt);
ProgramAssociationInfo pa = new ProgramAssociationInfo(fa.ProgID);
if (pa.Exists) {
lsPairs.Add(new string[] {"ContentType", fa.ContentType});
if (fa.OpenWithList.Length > 0) lsPairs.Add(new string[] {"OpenWithList", String.Join(" ", fa.OpenWithList)});
if (fa.PerceivedType.ToString() != "None") lsPairs.Add(new string[] {"PerceivedType", fa.PerceivedType.ToString()});
lsPairs.Add(new string[] {"ProgID", fa.ProgID});
lsPairs.Add(new string[] {"AlwaysShowExtension", pa.AlwaysShowExtension.ToString()});
if (pa.DefaultIcon.Path.Length > 0) lsPairs.Add(new string[] {"DefaultIcon", pa.DefaultIcon.ToString()});
foreach (ProgramVerb verb in pa.Verbs) lsPairs.Add(new string[] {verb.Name, verb.Command});
}
}
catch (Exception) {
// An unregistered extension is ordinary, not a fault worth a message.
}

// 3. ExifTool, which knows thousands of tags across hundreds of formats: the
// camera and exposure of a photograph, the artist and album of a song, the
// duration and codecs of a video, the author and producer of a PDF.
string sExifError;
foreach (string[] aPair in Homer.Media.readProperties(sPath, out sExifError)) lsPairs.Add(aPair);

// Alphabetical by name, ignoring capitalization, and a stable tie-break on the
// value so two tags of one name keep a predictable order between runs.
lsPairs.Sort(delegate(string[] aLeft, string[] aRight) {
int iCompare = String.Compare(aLeft[0], aRight[0], StringComparison.OrdinalIgnoreCase);
if (iCompare != 0) return iCompare;
return String.Compare(aLeft[1], aRight[1], StringComparison.OrdinalIgnoreCase);
});

StringBuilder sbResult = new StringBuilder();
foreach (string[] aPair in lsPairs) sbResult.Append(aPair[0] + " = " + aPair[1] + "\r\n");
if (sExifError.Length > 0) {
// Said at the end rather than instead of the list: the Windows properties are
// still worth reading when ExifTool is absent.
sbResult.Append("\r\n" + sExifError + "\r\n");
if (Homer.Media.exifToolProgram().Length == 0) sbResult.Append(Homer.Media.exifToolLog());
}
// Match the noun to the count, and say it, because a list this long gives no
// other clue how much there is to read.
string sFieldNoun = lsPairs.Count == 1 ? "field" : "fields";
App.say(lsPairs.Count + " " + sFieldNoun);
Homer.LbcAsk.infoDialog("Type Extended", sbResult.ToString(), true);
status_Helper(App.frame, (FolderWindow) App.frame.ActiveMdiChild);
} // menuQueryTypeExtended_Click method

void MenuQueryWindowsOpen_Click(object sender, EventArgs e) {
// THE KIT'S WINDOW FAMILY (5 November 2026): Homer.MdiWindows, the same code for every Homer app's windows.
Homer.MdiWindows.sayOpen(App.frame);
} // menuQueryWindowsOpen_Click method

// THE Y FAMILY SHARES ONE COUNT (21 November 2026): Say Yield, Say Yield Marked, Say Yield Files and the two from
// Current differ only in which items they count, so one helper counts and speaks for all five, as each did before.
void menuQueryYield_Click(object sender, EventArgs e) { sayYield_Helper("Yield", false, false, false); }
void menuQueryYieldCurrent_Click(object sender, EventArgs e) { sayYield_Helper("Yield from current", false, false, true); }
void menuQueryYieldCurrentTagged_Click(object sender, EventArgs e) { sayYield_Helper("Yield marked from current", true, false, true); }

bool sayYield_Helper(string sLabel, bool bMarkedOnly, bool bFilesOnly, bool bFromCurrent) {
int i, iDirs = 0, iFiles = 0, iStart;
long lDirSize = 0, lFileSize = 0, lSize;
string s;
App.say(sLabel);
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return false;
DataView view = mdiChild.tbl.DefaultView;
iStart = bFromCurrent ? mdiChild.bs.Position : 0;
if (iStart < 0) iStart = 0;
for (i = iStart; i < view.Count; i++) {
DataRowView row = view[i];
if (bMarkedOnly && (char) row["Tagged"] != '>') continue;
if (bFilesOnly && (char) row["Type"] != ' ') continue;
lSize = (long) row["Size"];
if (lSize == -1) {
DirectoryInfo di = new DirectoryInfo((string) row["Path"]);
lSize = App.DirSize(di);
row["Size"] = lSize;
}
if ((char) row["Type"] == '\\') {
iDirs++;
lDirSize += lSize;
}
else {
iFiles++;
lFileSize += lSize;
}
}
s = iDirs.ToString() + " folder";
if (iDirs != 1) s += "s";
if (iDirs > 0) App.say(s);
if (iDirs > 0) App.say(App.sizeFriendly(lDirSize));
s = iFiles.ToString() + " file";
if (iFiles != 1) s += "s";
if (iFiles > 0) App.say(s);
if (iFiles > 0) App.say(App.sizeFriendly(lFileSize));
if (iDirs == 0 && iFiles == 0) App.say("No items.");
return true;
} // sayYield_Helper method

void menuQueryYieldTagged_Click(object sender, EventArgs e) { sayYield_Helper("Yield marked", true, false, false); }

void menuQueryYieldFiles_Click(object sender, EventArgs e) { sayYield_Helper("Yield files", false, true, false); }

void menuQueryYieldOnDrive_Click(object sender, EventArgs e) {
DriveInfo d = new DriveInfo(Directory.GetCurrentDirectory());
if (!d.IsReady) {
App.say("Drive not ready.");
return;
}

App.say("Yield on drive " + d.Name.Substring(0, 1) + "\t" + d.DriveType);
App.say(d.VolumeLabel);
//App.say(String.Format("  File system: {0}", d.DriveFormat));
//App.say(d.TotalSize.ToString() + " bytes");
App.say(Homer.Util.formatBytes(d.TotalSize) + " total");
//App.say(d.TotalFreeSpace.ToString() + " free");
App.say(Homer.Util.formatBytes(d.AvailableFreeSpace) + " free");
} // menuQueryYieldOnDrive_Click method

void MenuQueryYieldInOperatingSystem_Click(object sender, EventArgs e) {
String sText = App.yieldInOperatingSystem();
//Homer.LbcAsk.show(sText, "Yield in Operating System");
Homer.LbcAsk.infoDialog("Yield in Operating System", sText, true);
} // yieldInOperatingSystem method

void menuQueryStatus_Click(object sender, EventArgs e) {
// Say Timer (26 November 2026): its word, then whether a timer runs or is paused and the time it has run, not
// counting pauses; "none" when no timer is set.
if (App.timer == null) { Homer.KeyMap.answer("Timer", "none"); return; }
App.say("Timer");
TimeSpan tsRun = App.timer.Enabled ? App.tsElapsed + (DateTime.Now - App.dtTimerStart) : App.tsElapsed;
App.say(App.timer.Enabled ? "Timer running" : "Timer paused");
timer_Helper(tsRun);
} // menuQueryStatus_Click method

void MenuQueryCharacterEncoding_Click(object sender, EventArgs e) {
if (abortInZip()) return;
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;

string sFile = Path_Helper();
if (!File.Exists(sFile)) {
App.say("The current item is not a file.");
return;
}

/*
Encoding en = Homer.Util.getFileEncoding(sFile);
App.say("Encoding " + en.EncodingName);
App.say("Code Page " + en.CodePage);
*/

// Report the file's encoding.  This used to run Encoding.exe; Homer.Util now
// detects it with the Ude library and reports it the same way, including the
// utf-8b / utf-8n distinction that says whether a byte-order mark is present.
if (!File.Exists(sFile)) {
App.say(Directory.Exists(sFile) ? "A folder has no encoding." : "Not found.");
return;
}
if (!Homer.Util.looksLikeText(sFile)) {
// Reporting an encoding for a picture or a program is a made-up answer, and
// the detector would spend a moment inventing it.
App.say("Not a text file, so it has no character encoding.");
return;
}
// TWICE SPELLS (17 November 2026), by the suite's KeyMap.answer, as testSay showed it repeating instead.
Homer.KeyMap.answer("Character Encoding", "encoding: " + Homer.Util.getFileEncodingName(sFile).ToUpper());
} // menuQueryCharacterEncoding method

// menuQuerySayPercent_Click: Shift+5. "9 of 74", then "12%", through the kit.
void menuQuerySayPercent_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
int iCount = mdiChild.bs.Count;
Homer.SuiteCommands.sayPercent(iCount == 0 ? 0 : mdiChild.bs.Position + 1, iCount, "item", "items");
} // menuQuerySayPercent_Click method

void menuQueryPercentThrough_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;

// ONE POSITION, ONE WORDING (kit 1.356.0): the same answer as Say Percent, from the kit.
int iCount = mdiChild.bs.Count;
Homer.SuiteCommands.sayPosition(iCount == 0 ? 0 : mdiChild.bs.Position + 1, iCount, "item", "items");
} // menuQueryPercentThrough_Click method

// SAY FILTER AND ORDER (17 November 2026): the filter, then the order, each named, as DbDo's Shift+8 says them.
// A second press spells the answer, through the kit's KeyMap.answer.
void menuQueryFilter_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
string sFilter = mdiChild.sFilterText ?? App.sFilterText ?? "";
if (sFilter.Trim() == "" || sFilter.Trim() == "*") sFilter = "none";
string sOrder = "";
if (mdiChild.sOrderText != null && App.frame.hashOrder.ContainsKey(mdiChild.sOrderText)) sOrder = App.frame.hashOrder[mdiChild.sOrderText];
Homer.KeyMap.answer("Filter and Order", "filter: " + sFilter + "; order: " + (sOrder == "" ? "as listed" : sOrder));
} // menuQueryFilter_Click method

// SAY FILTER, SAY MARKED, SAY ORDER (16 November 2026): DbDo's Shift+F, Shift+M and Shift+O, with FileDir's
// answers. Each goes through the kit's KeyMap.answer, so a second press spells a short answer, as in DbDo. A
// filter of "*" shows every item, so it is no filter. A two-state answer says the state alone, as DbDo does.
void menuQuerySayFilter_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
string sFilter = mdiChild.sFilterText ?? App.sFilterText ?? "";
if (sFilter.Trim() == "" || sFilter.Trim() == "*") Homer.KeyMap.answer("Filter", "filter: none");
else Homer.KeyMap.answer("Filter", "filter: " + sFilter);
} // menuQuerySayFilter_Click method

void menuQuerySayMarked_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
int i = mdiChild.bs.Position;
if (i < 0 || i >= mdiChild.tbl.DefaultView.Count) {
App.say("No item");
return;
}
bool bMarked = (char) mdiChild.tbl.DefaultView[i]["Tagged"] == '>';
Homer.KeyMap.answer("Marked", bMarked ? "Marked" : "Unmarked");
} // menuQuerySayMarked_Click method

void menuQuerySayOrder_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
string sOrder = "";
if (mdiChild.sOrderText != null && App.frame.hashOrder.ContainsKey(mdiChild.sOrderText)) sOrder = App.frame.hashOrder[mdiChild.sOrderText];
Homer.KeyMap.answer("Order", "order: " + (sOrder == "" ? "as listed" : sOrder));
} // menuQuerySayOrder_Click method

void menuQueryClipboard_Click(object sender, EventArgs e) {
// THE SUITE'S SHARED COMMANDS (kit 1.74.0): Say Clipboard, Say Time, Clear
// Clipboard, Copy Log, History of Changes and Hotkeys run the kit's
// Homer.SuiteCommands, the same code as in every Homer app.
Homer.SuiteCommands.sayClipboard();
} // menuQueryClipboard_Click method

void menuQueryNow_Click(object sender, EventArgs e) {
Homer.SuiteCommands.sayTime();
} // menuQueryNow_Click method

void menuQueryWhat_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
int i = mdiChild.bs.Position;
string sPath = (string) mdiChild.tbl.DefaultView[i]["Path"];
if (mdiChild.InZip) {
string sZip = mdiChild.Text;
string sDir = Path.GetTempFileName();
App.lsTempFile.Add(sDir);
sDir = Path.GetDirectoryName(sDir);
string sTarget = zipEntry2Dir(sZip, sPath, sDir);
App.lsTempFile.Add(sTarget);
// PLAIN TEXT, NOT EVEN MARKDOWN (24 November 2026), as for a file on disk below.
string sEntryWhy;
string sEntry = Homer.Conversion.toSpeech(sTarget, out sEntryWhy);
if (sEntry.Length > 0) App.say(Homer.Util.stringConvertQuotes(sEntry));
else if (sEntryWhy.Length > 0) App.say(sEntryWhy);
}
else if (Directory.Exists(sPath)) {
// App.say("Folder items");
// foreach (string s in Directory.GetDirectories(sPath)) App.say(Path.GetFileName(s) + @"\");
// foreach (string s in Directory.GetFiles(sPath)) App.say(Path.GetFileName(s));
List<string> lItems = new List<string>(Directory.GetDirectories(sPath));
lItems.AddRange(Directory.GetFiles(sPath));
App.say(Homer.Util.stringPlural("Folder item", lItems.Count));
foreach (string sItem in lItems) {
string s = Path.GetFileName(sItem);
if (Directory.Exists(sItem)) s += @"\";
App.say(s);
}
}
else if (File.Exists(sPath)) {
if (Homer.Util.stringEquiv(".zip", Path.GetExtension(sPath)) || testZip(sPath)) {
// App.say("Archive items");
// foreach (ZipEntry entry in getZipEntries(sPath)) App.say(entry.Name);
List<string> lEntries = GetZ7Entries(sPath);
int iCount = lEntries.Count;
App.say(Homer.Util.stringPlural("Archive item", iCount));
foreach (string s in lEntries) App.say(s);
}
else {
// STRAIGHT TO THE CONTENT (6 December 2026, Jamal's ruling). Since kit 1.74.0 this
// first said what the file is and how large, as its own utterance; that preface
// came before every reading and was dropped. Question Mark now reads the content at
// once. The description is said only when there is nothing to read, so a file
// that cannot be read still says what it is. You asked, so it speaks even with
// Extra Speech off.
// PLAIN TEXT, NOT EVEN MARKDOWN (24 November 2026, Jamal's rule): the kit's toSpeech clears
// pound signs, bullets, table bars, emphasis and link addresses from a document, so the
// screen reader hears words; source code, settings and data are still spoken as written.
string sWhy;
string sContent = Homer.Conversion.toSpeech(sPath, out sWhy);
if (sContent.Length > 0) Homer.Say.sayForced(Homer.Util.stringConvertQuotes(sContent));
else {
Homer.Say.sayForced(Homer.Conversion.describe(sPath));
if (sWhy.Length > 0) Homer.Say.sayForced(sWhy);
}
}
}
} // menuQueryWhat_Click method

void menuQueryTimer_Click(object sender, EventArgs e) {
if (App.timer == null) {
App.say("No timer.");
return;
}

TimeSpan elapsed;
if (App.timer == null || (!App.timer.Enabled && App.tsElapsed.Ticks == 0)) {
elapsed = DateTime.Now - App.dtTimerStart;
timer_Helper(elapsed);
}
else if (App.timer.Enabled) {
elapsed = App.tsElapsed + (DateTime.Now - App.dtTimerStart);
timer_Helper(elapsed);
}
else timer_Helper(App.tsElapsed);
} // menuQueryTimer_Click method

void menuMiscOptions_Click(object sender, EventArgs e) {
//App.readIni();
string[] aFields = {"&Text Editor", "&Word Processor", "&LogInUserName", "&Password", "&SenderAddress", "&OutgoingServer", "&UnarchivePassword", "&RecycleWithDelete", "&DirsBeforeFiles", "&ZipOpener"};
string[] aValues = {App.sTextEditor, App.sWordProcessor, App.sUserName, App.sPassword, App.sSenderAddress, App.sOutgoingServer, App.sUnarchivePassword, (App.Recycle ? "y" : "n"), (App.DirsBeforeFiles ? "y" : "n"), (App.bZipOpener ? "y" : "n")};
string sFileButton;
// CONTROL+F2 PICKS A VALUE (12 December 2026, kit 1.456.0), as in every Homer app's Edit Settings: the two programs
// in the Windows Open dialog, the three yes-or-no settings from Yes and No; the sign-in fields stay typed.
Homer.LbcAsk.SettingPicker pickProgram = Homer.LbcAsk.filePicker();
Homer.LbcAsk.SettingPicker pickYesNo = Homer.LbcAsk.yesNoPicker();
Homer.LbcAsk.SettingPicker[] aPickers = {pickProgram, pickProgram, null, null, null, null, null, pickYesNo, pickYesNo, pickYesNo};
string[] sResultList = Homer.LbcAsk.settingsDialog("Edit Settings", aFields, aValues, new string[] {"Settings &file"}, aPickers, out sFileButton);
if (sFileButton != "") {
menuMiscManualOptions_Click(sender, e);
return;
}
if (sResultList.Length == 0) return;

App.sTextEditor = (string) sResultList[0];
App.sWordProcessor = (string) sResultList[1];
App.sUserName = (string) sResultList[2];
App.sPassword = (string) sResultList[3];
App.sSenderAddress = (string) sResultList[4];
App.sOutgoingServer = (string) sResultList[5];
App.sUnarchivePassword = (string) sResultList[6];
App.Recycle = ((string) sResultList[7]).Trim().ToUpper() == "N" ? false : true;
bool bDirsBeforeFiles = App.DirsBeforeFiles;
App.DirsBeforeFiles = ((string) sResultList[8]).Trim().ToUpper() == "N" ? false : true;
App.bZipOpener = ((string) sResultList[9]).Trim().ToUpper() == "N" ? false : true;
App.writeIni();
if (App.DirsBeforeFiles != bDirsBeforeFiles) hashOrder_Helper();
} // menuMiscOptions_Click method

void menuMiscManualOptions_Click(object sender, EventArgs e) {
App.writeIni();
Process.Start(App.sTextEditor, Homer.Util.stringQuote(App.getInixPath()));   // FileDir.inix, where the settings are (10 November 2026)
// readIni();
} // menuMiscManualOptions_Click method



void menuMiscEnvironmentVariables_Click(object sender, EventArgs e) {
string sChoice = Homer.LbcAsk.buttonDialog("Target", "", new string[] {"&Process", "&User", "&Machine"}, 0);
if (sChoice.Length == 0) return;

EnvironmentVariableTarget target = EnvironmentVariableTarget.Process;
if (sChoice == "&User") target = EnvironmentVariableTarget.User;
else if (sChoice == "&Machine") target = EnvironmentVariableTarget.Machine;

IDictionary dic = Environment.GetEnvironmentVariables(target);
int iCount = dic.Count;
string[] aLabels = new string[iCount];
string[] aValues = new string[iCount];
string[] aKeys = new string[iCount];

int iKey = 0;
foreach (DictionaryEntry de in dic) {
aKeys[iKey] = ((string) de.Key).ToLower();
aLabels[iKey] = "&" + (string) de.Key;
iKey++;
}
Array.Sort(aKeys, aLabels);

iKey = 0;
foreach (DictionaryEntry de in dic) {
aKeys[iKey] = ((string) de.Key).ToLower();
aValues[iKey] = (string) de.Value;
iKey++;
}
Array.Sort(aKeys, aValues);

string sTitle = "Variables for ";
if (sChoice == "&Process") sTitle += "Process " + Process.GetCurrentProcess().ProcessName;
else if (sChoice == "&User") sTitle += "User " + Environment.UserName;
else if (sChoice == "&Machine") sTitle += "Machine " + Environment.MachineName;
ArrayList listResults = Homer.LbcAsk.fieldDialog(sTitle, aLabels, aValues);
if (listResults.Count == 0) return;

string[] aResults = new string[listResults.Count];
for (int i = 0; i < aResults.Length; i++) aResults[i] = listResults[i].ToString();

try {
for (int i = 0; i < iCount; i++) {
if (aResults[i] == aValues[i]) continue;
if (Homer.LbcAsk.confirmDialog("Confirm", "Change " + aKeys[i] + "?", "Y") != "Y") continue;
Environment.SetEnvironmentVariable(aKeys[i], aResults[i], target);
}
}
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
return;
}
App.say("Done!", true);
} // menuMiscEnvironmentVariables_Click method

void menuMiscOpenRecycleBin_Click(object sender, EventArgs e) {
string sExe = "Explorer.exe";
string sParam = "/root,::{645FF040-5081-101B-9F08-00AA002F954E}";
Process.Start(sExe, sParam);
} // menuMiscOpenRecycleBin_Click method

void menuMiscRecycleToggle_Click(object sender, EventArgs e) {
if (App.Recycle) {
App.say("No recycle");
App.Recycle = false;
}
else {
App.say("Recycle with delete");
App.Recycle = true;
}
} // menuMiscRecycleToggle_Click method

void menuMiscAlphaOrder_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
mdiChild.sOrderText = "Type desc, Name";
if (!App.DirsBeforeFiles) mdiChild.sOrderText = mdiChild.sOrderText.Replace("Type desc", "Type asc");
mdiChild.bs.Sort = mdiChild.sOrderText;
mdiChild.bs.Position = 0;
App.sOrderText = mdiChild.sOrderText;
status_Helper(App.frame, (FolderWindow) App.frame.ActiveMdiChild);
} // menuMiscAlphaOrder_Click method

void menuMiscReverseAlphaOrder_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
mdiChild.sOrderText = "Type desc, Name desc";
if (!App.DirsBeforeFiles) mdiChild.sOrderText = mdiChild.sOrderText.Replace("Type desc", "Type asc");
mdiChild.bs.Sort = mdiChild.sOrderText;
mdiChild.bs.Position = 0;
App.sOrderText = mdiChild.sOrderText;
status_Helper(App.frame, (FolderWindow) App.frame.ActiveMdiChild);
} // menuMiscReverseAlphaOrder_Click method

void menuMiscDateOrder_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
mdiChild.sOrderText = "Type desc, Time";
if (!App.DirsBeforeFiles) mdiChild.sOrderText = mdiChild.sOrderText.Replace("Type desc", "Type asc");
mdiChild.bs.Sort = mdiChild.sOrderText;
mdiChild.bs.Position = 0;
App.sOrderText = mdiChild.sOrderText;
status_Helper(App.frame, (FolderWindow) App.frame.ActiveMdiChild);
} // menuMiscDateOrder_Click method

void menuMiscReverseDateOrder_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
mdiChild.sOrderText = "Type desc, Time desc";
if (!App.DirsBeforeFiles) mdiChild.sOrderText = mdiChild.sOrderText.Replace("Type desc", "Type asc");
mdiChild.bs.Sort = mdiChild.sOrderText;
mdiChild.bs.Position = 0;
App.sOrderText = mdiChild.sOrderText;
status_Helper(App.frame, (FolderWindow) App.frame.ActiveMdiChild);
} // menuMiscReverseDateOrder_Click method

void menuMiscSizeOrder_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
mdiChild.sOrderText = "Type desc, Size";
if (!App.DirsBeforeFiles) mdiChild.sOrderText = mdiChild.sOrderText.Replace("Type desc", "Type asc");
mdiChild.bs.Sort = mdiChild.sOrderText;
mdiChild.bs.Position = 0;
App.sOrderText = mdiChild.sOrderText;
status_Helper(App.frame, (FolderWindow) App.frame.ActiveMdiChild);
} // menuMiscSizeOrder_Click method

void menuMiscReverseSizeOrder_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
mdiChild.sOrderText = "Type desc, Size desc";
if (!App.DirsBeforeFiles) mdiChild.sOrderText = mdiChild.sOrderText.Replace("Type desc", "Type asc");
mdiChild.bs.Sort = mdiChild.sOrderText;
mdiChild.bs.Position = 0;
App.sOrderText = mdiChild.sOrderText;
status_Helper(App.frame, (FolderWindow) App.frame.ActiveMdiChild);
} // menuMiscReverseSizeOrder_Click method

void menuMiscTypeOrder_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
mdiChild.sOrderText = "Type desc, Ext";
if (!App.DirsBeforeFiles) mdiChild.sOrderText = mdiChild.sOrderText.Replace("Type desc", "Type asc");
mdiChild.bs.Sort = mdiChild.sOrderText;
mdiChild.bs.Position = 0;
App.sOrderText = mdiChild.sOrderText;
status_Helper(App.frame, (FolderWindow) App.frame.ActiveMdiChild);
} // menuMiscTypeOrder_Click method

void menuMiscReverseTypeOrder_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
mdiChild.sOrderText = "Type desc, Ext desc";
if (!App.DirsBeforeFiles) mdiChild.sOrderText = mdiChild.sOrderText.Replace("Type desc", "Type asc");
mdiChild.bs.Sort = mdiChild.sOrderText;
mdiChild.bs.Position = 0;
App.sOrderText = mdiChild.sOrderText;
status_Helper(App.frame, (FolderWindow) App.frame.ActiveMdiChild);
} // menuMiscReverseTypeOrder_Click method

void MenuMiscSendToWordProcessor_Click(object sender, EventArgs e) {
if (App.sWordProcessor .Trim().Length == 0) App.sWordProcessor = "WinWord.exe";
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
int i = mdiChild.bs.Position;
string sPath = (string) mdiChild.tbl.DefaultView[i]["Path"];
string sName = Path.GetFileName(sPath);
if (mdiChild.InZip) {
App.say("With temp file");
string sZip = mdiChild.Text;
string sDir = Path.GetTempFileName();
App.lsTempFile.Add(sDir);
sDir = Path.GetDirectoryName(sDir);
string sTarget = zipEntry2Dir(sZip, sPath, sDir);
App.lsTempFile.Add(sTarget);
Process.Start(App.sWordProcessor, Homer.Util.stringQuote(sTarget));
}
else if (File.Exists(sPath)) {
Process.Start(App.sWordProcessor, Homer.Util.stringQuote(sPath));
}
else {
App.say(sName + " not found!");
}
} // menuMiscSendToWordProcessor_Click method

void MenuMiscSendToTextEditor_Click(object sender, EventArgs e) {
if (App.sTextEditor.Trim().Length == 0) App.sTextEditor = "EdSharp.exe";
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
int i = mdiChild.bs.Position;
string sPath = (string) mdiChild.tbl.DefaultView[i]["Path"];
string sName = Path.GetFileName(sPath);
if (mdiChild.InZip) {
App.say("With temp file");
string sZip = mdiChild.Text;
string sDir = Path.GetTempFileName();
App.lsTempFile.Add(sDir);
sDir = Path.GetDirectoryName(sDir);
string sTarget = zipEntry2Dir(sZip, sPath, sDir);
App.lsTempFile.Add(sTarget);
Process.Start(App.sTextEditor, Homer.Util.stringQuote(sTarget));
}
else if (File.Exists(sPath)) Process.Start(App.sTextEditor, Homer.Util.stringQuote(sPath));
else {
App.say(sName + " not found!");
}
} // menuMiscSendToTextEditor_Click method

// THE HOMER CONTEXT MENU (3 December 2026, kit 1.376.0). Jamal found Initial Change and Extension Change useful after
// they lost Shift+I and Shift+X, and every key a Homer rule allows for I is taken (Alt+I, Alt+Shift+I, Control+I,
// Control+Shift+I), while X's free Alt+X and Alt+Shift+X would clash with X meaning export. So Shift+F10 offers every
// command that has no key, from the kit's SuiteCommands.showContextMenu: Initial Change is Shift+F10 then I, Extension
// Change Shift+F10 then E, and Windows Context Menu, what Shift+F10 opened before, Shift+F10 then W. The rest are
// grouped under File, Edit, Query and Help, as on the menu bar, each with its own letter. A chosen command runs as its
// menu item would, so the Key Describer describes it when it is on.
void MenuHelpContextMenu_Click(object sender, EventArgs e) {
List<Homer.AlternateEntry> lEntries = Homer.SuiteCommands.alternateEntries(menuMain, delegate(ToolStripMenuItem mi) {
HomerToolStripMenuItem hmi = mi as HomerToolStripMenuItem;
return hmi == null ? "" : hmi.getKeySummary()[2].Trim();
}, menuHelpContextMenu);
Dictionary<string, char> dPinned = new Dictionary<string, char>(StringComparer.OrdinalIgnoreCase);
dPinned["Extension Change"] = 'E';
dPinned["Initial Change"] = 'I';
dPinned["Windows Context Menu"] = 'W';
Homer.SuiteCommands.showContextMenu(Homer.SuiteCommands.focusedControl(this), Homer.SuiteCommands.keylessEntries(lEntries), dPinned, delegate(Homer.AlternateEntry oChosen) {
HomerToolStripMenuItem miChosen = oChosen.oItem as HomerToolStripMenuItem;
if (miChosen != null && miChosen.Enabled) miChosen.clickOrDescribe();
else Homer.SuiteCommands.runAlternateEntry(oChosen);
});
} // MenuHelpContextMenu_Click method

//void MenuHelpExplorerMenu_Click(object sender, EventArgs e) {
// WINDOWS CONTEXT MENU (3 December 2026): this was Context Menu, on Shift+F10, until the Homer Context Menu took that key.
void MenuHelpWindowsContextMenu_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;

string[] aDirs, aFiles;
string[] aPaths = list_Helper(out aDirs, out aFiles, 1);
if (aPaths.Length == 0) return; // nothing to act on, or Cancel in Marked or Current

string[] aVerbs = Homer.Util.verbs(Path_Helper());
bool bFound = false;
foreach (string s in aVerbs) {
if (s.Contains("pen Wit")) bFound = true;
if (bFound) break;
} // foreach s
if (!bFound) {
Array.Resize(ref aVerbs, aVerbs.Length + 1);
aVerbs[aVerbs.Length - 1] = "Open With...";
}

string[] aNames = new string[aVerbs.Length];
for (int iVerb = 0; iVerb < aVerbs.Length; iVerb++) aNames[iVerb] = aVerbs[iVerb].Replace("&", "");
string sName = Homer.LbcAsk.listDialog("Pick", "", aNames, true, 0, Homer.LbcHints.verbHint);
if (sName == "") return;

int i = Array.IndexOf(aNames, sName);
string sVerb = aVerbs[i];

foreach (string sPath in aPaths) {
sName = Path.GetFileName(sPath);
App.say(sName);
if (mdiChild.InZip) {
App.say("With temp file");
string sZip = mdiChild.Text;
string sDir = Path.GetTempFileName();
App.lsTempFile.Add(sDir);
sDir = Path.GetDirectoryName(sDir);
string sTarget = zipEntry2Dir(sZip, sPath, sDir);
App.lsTempFile.Add(sTarget);
// if (sVerb == "Open With...") Lbc.OpenWith(sTarget);
if (sVerb.Replace("&", "") == "Open With...") Homer.Util.run("Rundll32.exe shell32.dll, OpenAs_RunDLL " + sTarget);
else Homer.Util.invokeVerb(sTarget, sVerb);
}
//else if (File.Exists(sPath)) {
else if (App.itemExists(sPath)) {
// if (sVerb == "Open With...") Lbc.OpenWith(sPath);
if (sVerb.Replace("&", "") == "Open With...") Homer.Util.run("Rundll32.exe shell32.dll, OpenAs_RunDLL " + sPath);
else Homer.Util.invokeVerb(sPath, sVerb);
}
else if (Directory.Exists(sPath)) {
App.say("Skipping " + sName);
continue;
}
else {
App.say(sName + " not found!");
continue;
}
}
App.say("Done!", true);
} // menuHelpExplorerMenu_Click method

void MenuHelpSendToMenu_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;

string[] aDirs, aFiles;
string[] aPaths = list_Helper(out aDirs, out aFiles, 1);
if (aPaths.Length == 0) return; // nothing to act on, or Cancel in Marked or Current

string sDir = Environment.GetFolderPath(Environment.SpecialFolder.SendTo);
string[]aLinks = Directory.GetFiles(sDir);
string sNameList = "";
foreach (string s in aLinks) sNameList += Path.GetFileNameWithoutExtension(s) + "\n";
string[]aNames = sNameList.Trim().Split('\n');
string sName = Homer.LbcAsk.listDialog("Pick", "", aNames, true, 0, Homer.LbcHints.sendToHint);
if (sName == "") return;

int i = Array.IndexOf(aNames, sName);
string sLink = aLinks[i];

foreach (string sPath in aPaths) {
sName = Path.GetFileName(sPath);
App.say(sName);
if (mdiChild.InZip) {
App.say("With temp file");
string sZip = mdiChild.Text;
sDir = Path.GetTempFileName();
App.lsTempFile.Add(sDir);
sDir = Path.GetDirectoryName(sDir);
string sTarget = zipEntry2Dir(sZip, sPath, sDir);
App.lsTempFile.Add(sTarget);
Process.Start(sLink, sTarget);
}
else if (File.Exists(sPath)) {
Process.Start(sLink, sPath);
}
else if (Directory.Exists(sPath)) {
App.say("Skipping " + sName);
continue;
}
else {
App.say(sName + " not found!");
continue;
}
}
App.say("Done!", true);
} // menuHelpSendToMenu_Click method

void MenuMiscOutputTagged_Click(object sender, EventArgs e) {
// Export Type (Output Type until 16 November 2026).  Look at what the file IS, offer what it can become, and convert
// the tagged files, or the current one, keeping each root name.
//
// This was Output to Text, which only ever wrote .txt.  Text is still one of
// the choices; the rest were behind a second command until now.  A file manager
// reads and writes binary files, so there is no reason to stop at documents:
// mp4 to mp3, mkv to mp4, png to jpg all belong here.
//
// Three engines do the work and nobody has to know which: Pandoc for documents,
// 2htm for the legacy Office formats and PDF that Pandoc cannot read, and
// ffmpeg for audio, video and pictures.
if (abortInZip()) return;
string sTitle = "Export Type";
App.say(sTitle);
string[] aDirs, aFiles;
string[] aPaths = list_Helper(out aDirs, out aFiles, 1);
if (aPaths.Length == 0) return;
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;

// The first real file decides what is offered.  A batch is nearly always one
// kind of thing, and asking per file would defeat the point of tagging.
string sDriver = "";
foreach (string sPath in aPaths) {
if (File.Exists(sPath)) { sDriver = sPath; break; }
}
if (sDriver.Length == 0) {
App.say("No file to convert.");
return;
}
string[] aExtensions;
string[] aLabels = Homer.Conversion.targetLabelsFor(sDriver, out aExtensions);
// A PLAY LIST WHENEVER SOUND OR VIDEO IS AMONG THEM (22 November 2026). Export Type is the keyboard way to write a
// .m3u, so Play List needs no key of its own. The first file decides the other choices, but when it is not sound or
// video and another of the current or marked items is, the play list is offered too; writePlaylist_Helper keeps
// only what mpv can play.
string sDriverKind = Homer.Conversion.categoryOf(sDriver);
if (sDriverKind != "audio" && sDriverKind != "video" && Array.IndexOf(aExtensions, "m3u") < 0) {
bool bAnyMedia = false;
foreach (string sPath in aPaths) {
string sKind = File.Exists(sPath) ? Homer.Conversion.categoryOf(sPath) : "";
if (sKind == "audio" || sKind == "video") { bAnyMedia = true; break; }
}
if (bAnyMedia) {
List<string> lsLabels = new List<string>(aLabels);
List<string> lsExtensions = new List<string>(aExtensions);
lsLabels.Add("Play list of the sound and video files");
lsExtensions.Add("m3u");
aLabels = lsLabels.ToArray();
aExtensions = lsExtensions.ToArray();
}
}
// ONE COMBINED DOCUMENT FROM SEVERAL (17 December 2026, Jamal: KeyLine's combine, "integrated with a minimum of extra
// keys"). When two or more of the marked files are documents, Export Type also offers to join them, in the order they
// are listed, into one web page, Word document or Markdown file with a table of contents, as the play list is offered
// for sound and video: no key of its own. The kit's combineFiles does the joining, so every Homer app joins alike.
int iDocuments = 0;
foreach (string sPath in aPaths) {
if (File.Exists(sPath) && Homer.Conversion.canConvert(sPath, "combined.md")) iDocuments++;
}
if (iDocuments >= 2) {
List<string> lsLabels = new List<string>(aLabels);
List<string> lsExtensions = new List<string>(aExtensions);
lsLabels.Add("htm, combined (one web page of them all)");
lsExtensions.Add("combined:htm");
lsLabels.Add("docx, combined (one Word document of them all)");
lsExtensions.Add("combined:docx");
lsLabels.Add("md, combined (one Markdown file of them all)");
lsExtensions.Add("combined:md");
aLabels = lsLabels.ToArray();
aExtensions = lsExtensions.ToArray();
}
if (aLabels.Length == 0) {
Homer.LbcAsk.show("FileDir does not know what " + Path.GetExtension(sDriver).ToLower()
+ " files can become.\n\nDocuments, legacy Office files, PDF, audio, video and pictures are all understood.", sTitle);
return;
}

// The remembered choice is kept per category, so picking mp3 for audio does not
// become the default the next time a Word document is tagged.
string sCategory = Homer.Conversion.categoryOf(sDriver);
string sKey = "OutputType" + sCategory;
int iIndex = 0;
string sRemembered = App.readValue(App.sIniFile, "Data", sKey, "");
if (sRemembered.Length > 0) {
int iFound = Array.IndexOf(aLabels, sRemembered);
if (iFound >= 0) iIndex = iFound;
}
bool bSort = false;
// Shift+F1 on a format: what it makes, and the tools the kit tries in order (10 December 2026).
string sSourceForHint = sDriver;
string sPicked = Homer.LbcAsk.pick("Pick", aLabels, null, bSort, iIndex, delegate(string sItem) {
if (sItem.StartsWith("Play list")) return "Makes one .m3u play list of the sound and video files, to play them in order.";
if (sItem.Contains(", combined (")) return "Joins the marked documents, in the order listed, into one file that starts with a table of contents.";
return Homer.Conversion.targetHint(sSourceForHint, sItem);
});
if (sPicked.Length == 0) return;
App.writeValue(App.sIniFile, "Data", sKey, sPicked);
int iTarget = Array.IndexOf(aLabels, sPicked);
if (iTarget < 0) return;
string sExt = aExtensions[iTarget];

// A PLAY LIST IS ONE FILE MADE FROM MANY, so it leaves the loop below alone.
// Everything else here turns each tagged file into a file of its own.
if (sExt == "m3u") { writePlaylist_Helper(aPaths); return; }
if (sExt.StartsWith("combined:")) { combineDocuments_Helper(aPaths, sExt.Substring(9), mdiChild); return; }

App.say("Writing " + sExt + " files");
string sLastMade = "";
int iDone = 0;
int iSkipped = 0;
int iFailed = 0;
for (int i = 0; i < aPaths.Length; i++) {
string sPath = aPaths[i];
string sName = Path.GetFileName(sPath);
if (Directory.Exists(sPath)) {
App.say("Skipping folder " + sName);
continue;
}
if (!File.Exists(sPath)) {
App.say(sName + " not found!");
continue;
}
if (String.Compare(Path.GetExtension(sPath).TrimStart('.'), sExt, true) == 0) {
App.say("Skipping " + sName + ", already " + sExt);
iSkipped++;
continue;
}
if (Homer.Conversion.categoryOf(sPath).Length == 0) {
App.say("Skipping " + sName + ", which FileDir cannot convert");
iSkipped++;
continue;
}
App.say(sName + ", " + (i + 1) + " of " + aPaths.Length);
// Same root name, same folder, made unique so nothing is ever overwritten.
string sTarget = Path.Combine(Path.GetDirectoryName(sPath), Path.GetFileNameWithoutExtension(sPath) + "." + sExt);
sTarget = Homer.Web.uniquePath(sTarget);
string sError;
if (Homer.Conversion.convertAny(sPath, sTarget, out sError)) {
iDone++;
sLastMade = sTarget;
}
else {
App.say(sName + ": " + sError);
iFailed++;
}
}
string sFileNoun = iDone == 1 ? "file" : "files";
string sMessage = iDone + " " + sFileNoun + " written";
if (iSkipped > 0) sMessage += ", " + iSkipped + " skipped";
if (iFailed > 0) sMessage += ", " + iFailed + " failed";
App.say(sMessage + ".", true);
refreshFolder_Helper(mdiChild);
// Land on what was just made, rather than wherever the refresh left the
// cursor. goTo_Helper finds the file only if the filter in effect still shows
// it; when a filter hides it the cursor stays put, which is the honest outcome
// rather than a jump to nothing.
if (sLastMade.Length > 0) goTo_Helper(sLastMade);
} // MenuMiscOutputTagged_Click method

void combineDocuments_Helper(string[] aPaths, string sExt, FolderWindow mdiChild) {
// The marked documents, in the order listed, as one file. Its name is asked, starting from the folder's own name, as
// KeyLine's combine took a target root name; nothing is overwritten unless the save box's own question is answered
// yes. Sort the list first (Alt+A for names) to set the order; Reorder Names, Control+F2, pads numbers so it sorts well.
List<string> lsSources = new List<string>();
foreach (string sPath in aPaths) {
if (File.Exists(sPath) && Homer.Conversion.canConvert(sPath, "combined.md")) lsSources.Add(sPath);
}
if (lsSources.Count < 2) { App.say("Two or more documents are needed to combine."); return; }
string sDir = Path.GetDirectoryName(lsSources[0]);
string sFolderName = Path.GetFileName(sDir.TrimEnd('\\'));
if (sFolderName.Length == 0) sFolderName = "Combined";
string sDefault = Homer.Web.uniquePath(Path.Combine(sDir, sFolderName + "." + sExt));
string sFilter = sExt == "htm" ? "Web pages (*.htm)|*.htm" : sExt == "docx" ? "Word documents (*.docx)|*.docx" : "Markdown files (*.md)|*.md";
string sTarget = Homer.LbcAsk.saveFileDialog("Combine", sDefault, sFilter, 0, true);
if (sTarget.Length == 0) return;
App.say("Combining " + Homer.Util.stringPlural("document", lsSources.Count));
string sError;
if (!Homer.Conversion.combineFiles(lsSources.ToArray(), sTarget, Path.GetFileNameWithoutExtension(sTarget), out sError)) {
Homer.LbcAsk.show("The documents could not be combined.\r\n\r\n" + sError, "Export Type");
return;
}
App.say(Path.GetFileName(sTarget) + " written.", true);
refreshFolder_Helper(mdiChild);
goTo_Helper(sTarget);
} // combineDocuments_Helper method

void MenuMiscAppendTagged_Click(object sender, EventArgs e) {
// Append to Clipboard.  The text of every tagged file, one after another, so a
// folder of sources becomes one set of notes in the order you tagged them.
//
// Whatever the file is.  A Word document goes through Pandoc, a PDF or a legacy
// .doc through 2htm, and anything already text is simply read.  A format none
// of them can read is skipped with a word saying so, rather than having its raw
// bytes put on the clipboard, which is what happened before: a tagged .zip put
// a screenful of rubbish there and nothing said why.
if (abortInZip()) return;
App.say("Append to clipboard");
string[] aDirs, aFiles;
string[] aPaths = list_Helper(out aDirs, out aFiles, 1);
if (aPaths.Length == 0) return;
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;

// THE FIRST FILE ONTO AN EMPTY CLIPBOARD KEEPS ITS FORMATTING.
//
// Copying one web page or one Word document and pasting it somewhere that
// understands formatting should give the headings and links, not a flattened
// wall of text. So when the clipboard is empty and exactly one rich file is
// being copied, it goes on as HTML as well as text, and whatever it is pasted
// into takes the richest form it understands.
//
// APPENDING IS DIFFERENT, and has to be. Two documents in two rich formats
// cannot be joined without deciding whose styling wins, and the answer would be
// wrong half the time. So anything appended is Markdown -- which keeps the
// headings, lists and links as text that reads perfectly well on its own, and
// joins cleanly.
string sExisting = "";
try { sExisting = Clipboard.ContainsText() ? Clipboard.GetText().Trim() : ""; }
catch (Exception) { }
bool bFirst = sExisting.Length == 0;
StringBuilder sbText = new StringBuilder(sExisting);
int iDone = 0;
int iSkipped = 0;
string sRichSource = "";
for (int i = 0; i < aPaths.Length; i++) {
string sPath = aPaths[i];
string sName = Path.GetFileName(sPath);
if (Directory.Exists(sPath)) {
App.say("Skipping folder " + sName);
continue;
}
if (!File.Exists(sPath)) {
App.say(sName + " not found!");
continue;
}
App.say(sName);
string sError;
string sBody = Homer.Conversion.toPlainText(sPath, out sError);
if (sBody.Trim().Length == 0) {
App.say("Skipping " + sName + ": " + (sError.Length > 0 ? sError : "no text"));
iSkipped++;
continue;
}
if (Homer.Conversion.hasRichForm(sPath)) sRichSource = sPath;
if (sbText.Length > 0) sbText.Append(Homer.Util.sSectionBreak);
// Each piece is headed by its file name, because three sources run together
// with no seam is one document nobody can take apart again.
sbText.Append(sName + "\r\n\r\n");
sbText.Append(sBody.Trim());
iDone++;
}
sbText.Append(Homer.Util.sEndOfDocument);

// One rich file onto an empty clipboard: offered as HTML as well, so a paste
// into a mail message or a document keeps the formatting.
bool bRich = false;
if (bFirst && iDone == 1 && sRichSource.Length > 0) {
string sHtmlError;
string sHtml = Homer.Conversion.toHtmlFragment(sRichSource, out sHtmlError);
if (sHtml.Length > 0) {
try {
DataObject data = new DataObject();
data.SetData(DataFormats.UnicodeText, sbText.ToString());
data.SetData(DataFormats.Html, Homer.Conversion.htmlClipboardFormat(sHtml));
Clipboard.SetDataObject(data, true);
bRich = true;
}
catch (Exception ex) {
Homer.Log.info("Could not put HTML on the clipboard: " + ex.Message);
}
}
else if (sHtmlError.Length > 0) Homer.Log.info("No HTML for the clipboard: " + sHtmlError);
}
if (!bRich) Clipboard.SetText(sbText.ToString());
string sFileNoun = iDone == 1 ? "file" : "files";
string sMessage = iDone + " " + sFileNoun + " appended";
if (iSkipped > 0) sMessage += ", " + iSkipped + " skipped";
App.say(sMessage + ".", true);
} // menuEditAppendTagged_Click method

void MenuMiscConvertEncodingTagged_Click(object sender, EventArgs e) {
if (abortInZip()) return;
string sTitle = "Convert Encoding";
App.say(sTitle);
string[] aDirs, aFiles;
string[] aPaths = list_Helper(out aDirs, out aFiles, 1);
if (aPaths.Length == 0) return;
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;

// The same list Encoding.exe offered: every encoding this computer has, plus
// utf-8b (with byte-order mark), utf-8n (without), and asciify.
string[] aEncodings = Homer.Util.getEncodingNames();
string sEncoding = App.readValue(App.sIniFile, "Data", "ConvertEncoding", "");
int iIndex = -1;
// The remembered choice, matched as it is stored. This looked it up with
// ToUpper while the list holds lower case names, so it never matched and the
// list always opened at the top -- and a debug line beside it overwrote the
// CLIPBOARD with the index, every single time the command was run.
if (sEncoding.Length > 0) iIndex = Array.IndexOf(aEncodings, sEncoding.ToLower());
if (iIndex == -1) iIndex = 0;
bool bSort = false;
sTitle = "Pick";
sEncoding = Homer.LbcAsk.pick(sTitle, aEncodings, bSort, iIndex).ToLower();
if (sEncoding.Length == 0) return;

App.writeValue(App.sIniFile, "Data", "ConvertEncoding", sEncoding);

for (int i = 0; i < aPaths.Length; i++) {
string sPath = aPaths[i];
string sName = Path.GetFileName(sPath);
if (Directory.Exists(sPath)) {
App.say("Skipping folder " + sName);
}
else if (File.Exists(sPath) ){
App.say(sName);
// Detect the source encoding, rewrite in the chosen one, and keep the .bak
// copy -- exactly Encoding.exe's "backup" task, which is the one FileDir used.
// The target may be utf-8b, utf-8n, asciify, or any named encoding.
try {
Homer.Util.convertFileEncoding(sPath, sEncoding, true);
}
catch (Exception ex) {
App.say(sName + ": " + ex.Message);
}
}
else App.say(sName + " not found!");
}
App.say("Done!", true);
} // menuEditConvertEncodingTagged_Click method

void MenuMiscChatWithAI_Click(object sender, EventArgs e) {
// A plain question, with no file attached, answered by a model on this computer.
// EdSharp puts this on F12 and FileDir now matches it.
//
// Shift+F12 is the one that sends the file.  Keeping them apart matters: a
// question about a folder full of names, or about how to phrase a command, has
// nothing to do with whatever the cursor happens to be on.
string sTitle = "Chat with AI";
// Nothing is said here. Every path from this point opens a window titled
// "Chat with AI" -- the question box, or a message box explaining why there
// is nothing to ask -- and the screen reader reads a window's title when it
// opens. Saying it first only makes the reader say it twice.
if (!Homer.Ollama.isRunning()) {
Homer.LbcAsk.show("Ollama is not running on this computer, so there is nothing to ask.\n\nTo add it, run installOllama.cmd in the FileDir folder, or install FileDir again and mark the Ollama box.\n\nOllama is shared with EdSharp and DbDo, so if you have installed it for one of those it is already here.", sTitle);
return;
}
string sModel = Homer.Ollama.bestTranslateModel();
if (sModel.Length == 0) {
Homer.LbcAsk.show("Ollama is running, but no model is installed.\n\nRun installOllama.cmd in the FileDir folder to fetch llama3.2.", sTitle);
return;
}
string sQuestion = Homer.LbcAsk.input("Chat with AI", "&Question", "", "ChatWithAI").Trim();
if (sQuestion.Length == 0) return;
App.say("Asking " + sModel + ". This can take a while.");
string sError;
string sAnswer = Homer.Ollama.generate(sModel, sQuestion, 600000, out sError);
if (sError.Length > 0) {
Homer.LbcAsk.show("The question could not be answered.\n\n" + sError, sTitle);
return;
}
if (sAnswer.Trim().Length == 0) {
Homer.LbcAsk.show("The model returned nothing. Try asking in fewer words.", sTitle);
return;
}
Homer.LbcAsk.answerDialog(sTitle, "&Answer", sAnswer.Trim());
} // MenuMiscChatWithAI_Click method

void MenuMiscChatAboutFile_Click(object sender, EventArgs e) {
// Ask a question about the current file, answered by a model running on this
// computer.  The file's text travels with the question, so "what is this about"
// and "list the dates in it" both work.
//
// The keys match EdSharp exactly: F12 asks a plain question, Shift+F12 asks
// about the file you are on.  The Timer commands held this column here for
// twenty years and moved to Alt+Control, which nothing else used.  Matching the
// sibling program is worth more than protecting a habit few people had.
if (abortInZip()) return;
string sTitle = "Chat about File";
// Not said here either, for the reason given in the command above: the window
// that opens next carries this same title.
string sPath = Path_Helper();
if (!File.Exists(sPath)) {
Homer.LbcAsk.show("Move to a file first. This command asks about one file, not a folder.", sTitle);
return;
}
if (!Homer.Ollama.isRunning()) {
Homer.LbcAsk.show("Ollama is not running on this computer, so there is nothing to ask.\n\nTo add it, run installOllama.cmd in the FileDir folder, or install FileDir again and mark the Ollama box.\n\nOllama is shared with EdSharp and DbDo, so if you have installed it for one of those it is already here.", sTitle);
return;
}
string sModel = Homer.Ollama.bestTranslateModel();
if (sModel.Length == 0) {
Homer.LbcAsk.show("Ollama is running, but no model is installed.\n\nRun installOllama.cmd in the FileDir folder to fetch llama3.2.", sTitle);
return;
}

string sError;
string sText = Homer.Conversion.toPlainText(sPath, out sError);
if (sText.Trim().Length == 0) {
Homer.LbcAsk.show("There is no text in " + Path.GetFileName(sPath) + " to ask about"
+ (sError.Length > 0 ? ":\n\n" + sError : ".") , sTitle);
return;
}

string sQuestion = App.readValue(App.sIniFile, "Data", "ChatQuestion", "Summarize this file.");
sQuestion = Homer.LbcAsk.input("Chat about File", "&Question", sQuestion, "ChatQuestion").Trim();
if (sQuestion.Length == 0) return;
App.writeValue(App.sIniFile, "Data", "ChatQuestion", sQuestion);

// The file is trimmed to what the model can hold.  A quiet truncation would be
// worse than saying so: an answer about the first half of a document, presented
// as an answer about the document, is wrong in a way nobody can see.
System.Collections.Generic.List<string> lsParts = Homer.Ollama.splitForModel(sText, 12000);
string sSent = lsParts.Count > 0 ? lsParts[0] : "";
if (lsParts.Count > 1) App.say("The file is long, so the first part is being asked about.");

App.say("Asking " + sModel + ". This can take a while.");
string sPrompt = sQuestion + "\r\n\r\nHere is the file, " + Path.GetFileName(sPath) + ":\r\n\r\n" + sSent;
string sAnswer = Homer.Ollama.generate(sModel, sPrompt, 600000, out sError);
if (sError.Length > 0) {
Homer.LbcAsk.show("The question could not be answered.\n\n" + sError, sTitle);
return;
}
if (sAnswer.Trim().Length == 0) {
Homer.LbcAsk.show("The model returned nothing. Try a shorter question, or a smaller file.", sTitle);
return;
}
if (lsParts.Count > 1)
sAnswer = "(Answered from the first part of the file only; it was too long to send whole.)\r\n\r\n" + sAnswer;
Homer.LbcAsk.answerDialog(sTitle, "&Answer", sAnswer.Trim());
} // MenuMiscChatAboutFile_Click method

void menuMiscSaveMainContent_Click(object sender, EventArgs e) {
// SAVE MAIN CONTENT (12 December 2026, Jamal: "Try to incorporate the capabilities of these utilities in Homer apps").
// KeyLine's mainly (Python's readability) and mainer (readabilipy, or Edge's immersive reader through Playwright) cut a
// web page down to its article. This does it with the kit's own .NET code, PageHtml.mainContent, which the
// question mark also uses to read a page: the page's main or article section, else the block that holds most of its
// paragraph text, without menus, banners, sidebars and footers.
//
// What it works on: the marked items, or the current one (Marked or Current asks, as every batch command does). A saved
// page (.htm, .html, .xhtml) is read from disk; an internet shortcut (.url) is fetched from its address. When none of
// them is either, it asks for a web address, as mainer took one. Each result is "<name> main.htm" in this folder, a
// Homer page with the page's title as its heading; a name already taken gets another. Nothing is overwritten.
if (abortInZip()) return;
string sTitle = "Save Main Content";
App.say(sTitle);
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
string sDir = Path_Helper();
if (File.Exists(sDir)) sDir = Path.GetDirectoryName(sDir);
if (!Directory.Exists(sDir)) sDir = Directory.GetCurrentDirectory();
string[] aDirs, aFiles;
string[] aPaths = list_Helper(out aDirs, out aFiles, 1);
List<string> lsPages = new List<string>();
foreach (string sPath in aPaths) {
string sExt = Path.GetExtension(sPath).ToLowerInvariant();
if (File.Exists(sPath) && (sExt == ".htm" || sExt == ".html" || sExt == ".xhtml" || sExt == ".url")) lsPages.Add(sPath);
}
if (lsPages.Count == 0) {
string sAddress = "";
try { if (Clipboard.ContainsText() && Regex.IsMatch(Clipboard.GetText().Trim(), @"^https?://\S+$", RegexOptions.IgnoreCase)) sAddress = Clipboard.GetText().Trim(); } catch (Exception) { }
sAddress = Homer.LbcAsk.input(sTitle, "&Web address", sAddress, "MainContentAddress").Trim();
if (sAddress.Length == 0) return;
if (!Regex.IsMatch(sAddress, @"^https?://", RegexOptions.IgnoreCase)) sAddress = "https://" + sAddress;
lsPages.Add(sAddress);
}
int iDone = 0, iFailed = 0;
string sLast = "";
for (int i = 0; i < lsPages.Count; i++) {
string sSource = lsPages[i];
try {
string sRaw, sName;
if (Regex.IsMatch(sSource, @"^https?://", RegexOptions.IgnoreCase) || Path.GetExtension(sSource).ToLowerInvariant() == ".url") {
string sAddress = sSource;
if (File.Exists(sSource)) {
Match oUrl = Regex.Match(File.ReadAllText(sSource), @"^\s*URL\s*=\s*(\S+)", RegexOptions.Multiline | RegexOptions.IgnoreCase);
if (!oUrl.Success) { App.say(Path.GetFileName(sSource) + " holds no web address"); iFailed++; continue; }
sAddress = oUrl.Groups[1].Value;
}
App.say("Fetching " + (lsPages.Count > 1 ? (i + 1) + " of " + lsPages.Count : sAddress));
string sFinal;
sRaw = Homer.Web.getPage(sAddress, out sFinal);
sName = Homer.PageHtml.pageTitle(sRaw);
if (sName.Length == 0) sName = File.Exists(sSource) ? Path.GetFileNameWithoutExtension(sSource) : Homer.Web.nameFromUrl(sAddress);
}
else {
if (lsPages.Count > 1) App.say((i + 1) + " of " + lsPages.Count);
sRaw = Homer.PageHtml.readPage(sSource);
sName = Path.GetFileNameWithoutExtension(sSource);
}
sName = Homer.Web.sanitizeName(sName).Trim();
if (sName.Length == 0) sName = "page";
if (sName.Length > 80) sName = sName.Substring(0, 80).Trim();
string sTarget = Homer.Web.uniquePath(Path.Combine(sDir, sName + " main.htm"));
string sHow = Homer.PageHtml.convertMainFromHtml(sRaw, sTarget, sName);
Homer.Log.info(sTitle + ": " + sSource + " -> " + sTarget + ", found by " + sHow);
sLast = sTarget;
iDone++;
}
catch (Exception ex) {
Homer.Log.info(sTitle + ": " + sSource + " failed: " + ex.Message);
App.say(Path.GetFileName(sSource) + ": " + ex.Message);
iFailed++;
}
}
refreshFolder_Helper(mdiChild);
if (iDone == 1 && sLast.Length > 0) App.say("Saved " + Path.GetFileName(sLast) + (iFailed > 0 ? ", " + iFailed + " failed" : ""), true);
else App.say(Homer.Util.stringPlural("page", iDone) + " saved" + (iFailed > 0 ? ", " + iFailed + " failed" : ""), true);
} // menuMiscSaveMainContent_Click method

// COMPUTER REPORT (18 December 2026). Jamal: "make sure that FileDir has a feature that reports extensive information
// about the computer in use. Please analyze all KeyLine scripts along these lines, as well as a program called something
// like BelArc Advisor." The kit's ComputerReport gathers it -- KeyLine's drives, installed programs and startup commands,
// and what Belarc Advisor's profile holds: hardware, Windows, the network, accounts, installed updates and security --
// with the screen readers and accessibility settings first after the summary. This command saves it as Markdown and a
// web page in the current folder (Documents when the folder cannot be written), opens the web page in the browser, as
// Belarc does, and leaves focus on it in the list. The gathering runs apart from the window, saying the section it has
// reached at the kit's paced gaps, so a slow part (installed updates) never sounds hung.
void menuMiscComputerReport_Click(object sender, EventArgs e) {
string sTitle = "Computer Report";
App.say(sTitle);
FolderWindow mdiChild = App.frame.getActiveChild();
string sDir = mdiChild == null || mdiChild.InZip ? "" : Directory.GetCurrentDirectory();
bool bHere = sDir.Length > 0 && Directory.Exists(sDir) && folderWritable_Helper(sDir);
if (!bHere) sDir = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
string sMarkdown = null, sSection = "", sSaid = "";
Exception oFailure = null;
System.Threading.Thread oThread = new System.Threading.Thread(delegate() {
try { sMarkdown = Homer.ComputerReport.markdown("FileDir", delegate(string s) { sSection = s; }); }
catch (Exception ex) { oFailure = ex; }
});
oThread.IsBackground = true;
oThread.Start();
Homer.ProgressPacer pacer = new Homer.ProgressPacer();
while (oThread.IsAlive) {
Application.DoEvents();
System.Threading.Thread.Sleep(100);
if (sSection != sSaid && pacer.due()) { pacer.said(); sSaid = sSection; App.say(sSection); }
}
if (oFailure != null || string.IsNullOrEmpty(sMarkdown)) {
Homer.Log.info(sTitle + ": not gathered: " + oFailure);
Homer.LbcAsk.show("The computer report could not be gathered.\r\n\r\n" + (oFailure == null ? "Nothing was read." : oFailure.Message), sTitle);
return;
}
string sStem = "Computer Report " + Homer.Web.sanitizeName(Environment.MachineName) + " " + DateTime.Now.ToString("yyyy-MM-dd");
string sMd = Homer.Web.uniquePath(Path.Combine(sDir, sStem + ".md"));
string sHtm = Path.ChangeExtension(sMd, ".htm");
try { File.WriteAllText(sMd, sMarkdown.Replace("\r\n", "\n").Replace("\n", "\r\n"), new UTF8Encoding(true)); }
catch (Exception ex) { Homer.LbcAsk.show("The report could not be saved in " + sDir + ".\r\n\r\n" + ex.Message, sTitle); return; }
string sError;
bool bPage = Homer.Conversion.convert(sMd, sHtm, out sError);
Homer.Log.info(sTitle + ": " + sMd + (bPage ? " and " + sHtm : "; the web page was not made: " + sError));
App.say(Path.GetFileName(bPage ? sHtm : sMd) + " written.", true);
if (bHere) {
refreshFolder_Helper(mdiChild);
goTo_Helper(bPage ? sHtm : sMd);
}
try { Process.Start(bPage ? sHtm : sMd); } catch (Exception ex) { Homer.Log.info(sTitle + ": not opened: " + ex.Message); }
} // menuMiscComputerReport_Click method

// CHECK ACCESSIBILITY (18 December 2026). Jamal: "FileDir should support an extCheck type of analysis on marked files."
// extCheck's rules already live in the kit (Quality.cs), where every file a Homer app makes is judged; this command runs
// them on the marked files, or the current one -- Markdown, Word, Excel and PowerPoint -- and the kit writes the report
// (QualityCheck.reportMarkdown), so any Homer app checks files the same way. The report is saved and opened as Computer
// Report's is: Markdown and a web page in the current folder (Documents when it cannot be written), focus left on it.
// A file these rules do not read is named in the report, not refused, so marking a whole folder is fine.
void menuMiscCheckAccessibility_Click(object sender, EventArgs e) {
if (abortInZip()) return;
string sTitle = "Check Accessibility";
App.say(sTitle);
string[] aDirs, aFiles;
string[] aPaths = list_Helper(out aDirs, out aFiles, 1);
System.Collections.Generic.List<string> lsFiles = new System.Collections.Generic.List<string>();
int iReadable = 0;
foreach (string sPath in aPaths) {
if (!File.Exists(sPath)) continue;
lsFiles.Add(sPath);
if (Homer.QualityCheck.canCheck(sPath)) iReadable++;
}
if (iReadable == 0) {
App.say("No Markdown, Word, Excel or PowerPoint file to check.", true);
return;
}
FolderWindow mdiChild = App.frame.getActiveChild();
string sDir = Directory.GetCurrentDirectory();
bool bHere = mdiChild != null && Directory.Exists(sDir) && folderWritable_Helper(sDir);
if (!bHere) sDir = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
string sMarkdown = null, sNow = "", sSaid = "";
Exception oFailure = null;
System.Threading.Thread oThread = new System.Threading.Thread(delegate() {
try { sMarkdown = Homer.QualityCheck.reportMarkdown(lsFiles, "FileDir", delegate(string s) { sNow = s; }); }
catch (Exception ex) { oFailure = ex; }
});
oThread.IsBackground = true;
oThread.Start();
Homer.ProgressPacer pacer = new Homer.ProgressPacer();
while (oThread.IsAlive) {
Application.DoEvents();
System.Threading.Thread.Sleep(100);
if (sNow != sSaid && pacer.due()) { pacer.said(); sSaid = sNow; App.say(sNow); }
}
if (oFailure != null || string.IsNullOrEmpty(sMarkdown)) {
Homer.Log.info(sTitle + ": not made: " + oFailure);
Homer.LbcAsk.show("The files could not be checked.\r\n\r\n" + (oFailure == null ? "Nothing was read." : oFailure.Message), sTitle);
return;
}
string sStem = "Accessibility Check " + DateTime.Now.ToString("yyyy-MM-dd HHmm");
string sMd = Homer.Web.uniquePath(Path.Combine(sDir, sStem + ".md"));
string sHtm = Path.ChangeExtension(sMd, ".htm");
try { File.WriteAllText(sMd, sMarkdown.Replace("\r\n", "\n").Replace("\n", "\r\n"), new UTF8Encoding(true)); }
catch (Exception ex) { Homer.LbcAsk.show("The report could not be saved in " + sDir + ".\r\n\r\n" + ex.Message, sTitle); return; }
string sError;
bool bPage = Homer.Conversion.convert(sMd, sHtm, out sError);
Homer.Log.info(sTitle + ": " + lsFiles.Count + " files, " + iReadable + " readable; " + sMd + (bPage ? " and " + sHtm : "; the web page was not made: " + sError));
App.say(Path.GetFileName(bPage ? sHtm : sMd) + " written.", true);
if (bHere) {
refreshFolder_Helper(mdiChild);
goTo_Helper(bPage ? sHtm : sMd);
}
try { Process.Start(bPage ? sHtm : sMd); } catch (Exception ex) { Homer.Log.info(sTitle + ": not opened: " + ex.Message); }
} // menuMiscCheckAccessibility_Click method

// folderWritable_Helper: whether a file can be made in a folder, tried with a file of a unique name that is deleted at once.
bool folderWritable_Helper(string sDir) {
try {
string sProbe = Path.Combine(sDir, "~filedir-" + Guid.NewGuid().ToString("N") + ".tmp");
File.WriteAllText(sProbe, "");
File.Delete(sProbe);
return true;
}
catch (Exception) { return false; }
} // folderWritable_Helper method

void MenuMiscDescribeImages_Click(object sender, EventArgs e) {
// DESCRIBE IMAGES (5.0.290, 17 December 2026, Jamal's request for HomerScribe's picture descriptions in FileDir).
// The current or marked pictures are described by a local vision model through Ollama, and the words are written
// into each picture's own metadata -- the IPTC alt text and extended description fields made for accessibility,
// the title and caption fields photo programs show, and the Title and Comments Windows shows -- so the description
// goes wherever the picture goes. Nothing leaves the computer. The work is the kit's (Homer.Picture), so any Homer
// app can do the same; Question Mark then speaks a picture's description, from any program that wrote one.
if (abortInZip()) return;
string sTitle = "Describe Images";
// The window keeps answering while a picture is described, so the command must not start a second time over itself.
if (bDescribing) {
App.say("Still describing.", true);
return;
}
App.say(sTitle);
string[] aDirs, aFiles;
string[] aPaths = list_Helper(out aDirs, out aFiles, 1);
if (aPaths.Length == 0) return;
System.Collections.Generic.List<string> lsPictures = new System.Collections.Generic.List<string>();
int iNoRoom = 0;
foreach (string sPath in aPaths) {
if (!File.Exists(sPath)) continue;
if (Homer.Picture.isDescribableImage(sPath)) lsPictures.Add(sPath);
else if (Path.GetExtension(sPath).ToLower() == ".bmp") iNoRoom++;
}
if (lsPictures.Count == 0) {
App.say(iNoRoom > 0 ? "A BMP picture has nowhere to keep a description." : "No pictures to describe.", true);
return;
}

// Asked before anything slow: being told a download is needed beats waiting to find out.
if (!Homer.Ollama.isRunning()) {
Homer.LbcAsk.show("Ollama is not running on this computer, so nothing can be described.\n\nTo add it, run installOllama.cmd in the FileDir folder, or install FileDir again and mark the Ollama box.\n\nOllama is shared with EdSharp, DbDo and HomerScribe, so if you have installed it for one of those it is already here.", sTitle);
return;
}
string sModel = Homer.Ollama.bestVisionModel();
if (sModel.Length == 0) {
Homer.LbcAsk.show("Ollama is running, but it has no model that sees pictures.\n\nInstall FileDir again and mark the qwen2.5vl:7b box, which describes pictures (about 5.5 GB). HomerScribe uses the same model, so a computer with both fetches it once.", sTitle);
return;
}

// A description someone already wrote is not replaced without asking: it may be better than a model's.
int iHeld = 0;
System.Collections.Generic.List<string> lsHeld = new System.Collections.Generic.List<string>();
foreach (string sPath in lsPictures) {
string sShortHeld, sLongHeld;
if (Homer.Picture.readImageDescription(sPath, out sShortHeld, out sLongHeld)) {
iHeld++;
lsHeld.Add(sPath);
}
}
if (iHeld > 0) {
string sQuestion = lsPictures.Count == 1 ? "This picture already has a description. Replace it?" : iHeld + " of " + lsPictures.Count + " pictures already have a description. Replace " + (iHeld == 1 ? "it" : "them") + "?";
string sAnswer = Homer.LbcAsk.confirmDialog(sTitle, sQuestion, "N");
if (sAnswer == "") return;
if (sAnswer == "N") foreach (string sPath in lsHeld) lsPictures.Remove(sPath);
if (lsPictures.Count == 0) {
App.say("Nothing to describe.", true);
return;
}
}

App.say("Describing with " + sModel);
bDescribing = true;
try {
int iDone = 0;
int iFailed = 0;
string sLastShort = "";
for (int i = 0; i < lsPictures.Count; i++) {
string sPath = lsPictures[i];
string sName = Path.GetFileName(sPath);
// Which picture of how many, and its percent: a model takes its time, and silence is indistinguishable from a hang.
if (lsPictures.Count > 1) App.say(sName + ", " + (i + 1) + " of " + lsPictures.Count + ", " + (100 * i / lsPictures.Count) + "%");
string sShort = "", sLong = "", sError = "";
// The model runs on a worker, and the window keeps answering; every ten seconds the time so far is said.
System.Threading.Tasks.Task<bool> task = System.Threading.Tasks.Task.Factory.StartNew(delegate() {
return Homer.Picture.describeImage(sPath, out sShort, out sLong, out sError);
});
DateTime dtStart = DateTime.Now;
DateTime dtSaid = dtStart;
while (!task.Wait(200)) {
Application.DoEvents();
if ((DateTime.Now - dtSaid).TotalSeconds >= 10) {
dtSaid = DateTime.Now;
App.say(((int) (dtSaid - dtStart).TotalSeconds) + " sec");
}
}
if (!task.Result) {
App.say(sName + ": " + sError);
iFailed++;
continue;
}
string sWriteError;
if (Homer.Picture.writeImageDescription(sPath, sShort, sLong, out sWriteError)) {
iDone++;
sLastShort = sShort;
}
else {
App.say(sName + ": " + sWriteError);
iFailed++;
}
}
string sNoun = iDone == 1 ? "picture" : "pictures";
// One picture: its description is the answer, said at once. A batch: the count, and Question Mark on each says it.
if (lsPictures.Count == 1 && iDone == 1) App.say(sLastShort, true);
else if (iFailed == 0) App.say(iDone + " " + sNoun + " described.", true);
else App.say(iDone + " " + sNoun + " described, " + iFailed + " not done.", true);
}
finally {
bDescribing = false;
}
} // MenuMiscDescribeImages_Click method

bool bDescribing = false;

void MenuMiscTranslateTagged_Click(object sender, EventArgs e) {
// Translate the tagged files, or the current one, with a language model
// running on this computer.  Nothing leaves the machine.
//
// Batch by design: tag a folder full of files, answer one question, and walk
// away.  A file manager is the right place for that, and it is the reason this
// lives here rather than inside an editor.
if (abortInZip()) return;
string sTitle = "Translate File";
App.say(sTitle);
string[] aDirs, aFiles;
string[] aPaths = list_Helper(out aDirs, out aFiles, 1);
if (aPaths.Length == 0) return;

// Ask Ollama what it has before asking the person anything.  Being told the
// feature needs a download is better than typing a language first and being
// told afterwards.
if (!Homer.Ollama.isRunning()) {
Homer.LbcAsk.show("Ollama is not running on this computer, so nothing can be translated.\n\nTo add it, run installOllama.cmd in the FileDir folder, or install FileDir again and mark the Ollama box.\n\nOllama is shared with EdSharp and DbDo, so if you have installed it for one of those it is already here.", sTitle);
return;
}
string sModel = Homer.Ollama.bestTranslateModel();
if (sModel.Length == 0) {
Homer.LbcAsk.show("Ollama is running, but neither translation model is installed.\n\nRun installOllama.cmd in the FileDir folder for llama3.2, or installTranslateModel.cmd for qwen2.5:7b, which translates better.", sTitle);
return;
}

string sLanguage = App.readValue(App.sIniFile, "Data", "TranslateLanguage", "Spanish");
sLanguage = Homer.LbcAsk.input("Translate File", "&Language to translate into", sLanguage, "TranslateLanguage").Trim();
if (sLanguage.Length == 0) return;
App.writeValue(App.sIniFile, "Data", "TranslateLanguage", sLanguage);

App.say("Translating into " + sLanguage + " with " + sModel);
int iDone = 0;
int iFailed = 0;
for (int i = 0; i < aPaths.Length; i++) {
string sPath = aPaths[i];
string sName = Path.GetFileName(sPath);
if (Directory.Exists(sPath)) {
App.say("Skipping folder " + sName);
continue;
}
if (!File.Exists(sPath)) {
App.say(sName + " not found!");
continue;
}
// Match the noun to the count, and say which file of how many, because a
// model takes its time and silence is indistinguishable from a hang.
App.say(sName + ", " + (i + 1) + " of " + aPaths.Length);
string sText = convert2Text(sPath);
if (sText.Trim().Length == 0) {
App.say(sName + " has no text to translate.");
continue;
}
string sTranslated = translate_Helper(sText, sLanguage, sModel, sName);
if (sTranslated.Length == 0) {
iFailed++;
continue;
}
// Beside the original, named for the language, so a folder of translations
// sorts next to its sources and nothing is ever overwritten.
string sOut = Path.Combine(Path.GetDirectoryName(sPath), Path.GetFileNameWithoutExtension(sPath) + "." + sLanguage + ".txt");
sOut = Homer.Web.uniquePath(sOut);
try {
File.WriteAllText(sOut, sTranslated, new UTF8Encoding(true));
iDone++;
}
catch (Exception ex) {
App.say(sName + ": " + ex.Message);
iFailed++;
}
}
string sFileNoun = iDone == 1 ? "file" : "files";
if (iFailed == 0) App.say(iDone + " " + sFileNoun + " translated into " + sLanguage + ".", true);
else App.say(iDone + " " + sFileNoun + " translated, " + iFailed + " not done.", true);
// The translations are new files in this folder, so show them without making
// anyone press Refresh to find out the command worked.
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild != null) refreshFolder_Helper(mdiChild);
} // MenuMiscTranslateTagged_Click method

string translate_Helper(string sText, string sLanguage, string sModel, string sName) {
// One file, in pieces the model can hold, joined back together.  A piece is
// kept well under the context window: a model given more than it can hold
// silently drops the end, which looks like a translation that stops.
System.Collections.Generic.List<string> lsParts = Homer.Ollama.splitForModel(sText, 4000);
StringBuilder sbResult = new StringBuilder();
for (int i = 0; i < lsParts.Count; i++) {
if (lsParts.Count > 1) App.say("Part " + (i + 1) + " of " + lsParts.Count);
string sPrompt = "Translate the following text into " + sLanguage + ".\n"
+ "Reply with the translation only: no preamble, no explanation, no quotation marks around it.\n"
+ "Keep the paragraph breaks of the original.\n\n"
+ lsParts[i];
string sError;
// Ten minutes a part.  A large model on a modest machine is slow rather than
// broken, and giving up early on it would be the wrong answer.
string sPiece = Homer.Ollama.generate(sModel, sPrompt, 600000, out sError);
if (sError.Length > 0) {
Homer.LbcAsk.show(sName + " could not be translated.\n\n" + sError, "Translate File");
return "";
}
if (sbResult.Length > 0) sbResult.Append("\r\n\r\n");
sbResult.Append(sPiece.Trim());
}
return sbResult.ToString();
} // translate_Helper method

void menuMiscBurnTagged_Click(object sender, EventArgs e) {
if (abortInZip()) return;
App.say("Burn to CD");
string[] aDirs, aFiles;
string[] aPaths = list_Helper(out aDirs, out aFiles, 1);
if (aPaths.Length == 0) return;
string sPathList = String.Join("\r\n", aPaths).Trim() + "\r\n";
App.killFile(App.sTempFile);
Homer.Util.string2File(sPathList, App.sTempFile);
string sExe = Path.Combine(App.sAppDir, "Burn2CD.exe");
//Homer.LbcAsk.show(Homer.Util.file2String(App.sTempFile), App.sTempFile);
//Process.Start(sExe, App.sTempFile);
Homer.Util.run(sExe + " " + App.sTempFile);
} // menuMiscBurnTagged_Click method

void menuMiscMailBody_Click(object sender, EventArgs e) {
if (abortInZip()) return;
App.say("Mail body");
string sPath = Path_Helper();
if (!File.Exists(sPath)) {
App.say("The current item is not a file.");
return;
}

string sSubject = Path.GetFileNameWithoutExtension(sPath);
sPath = Homer.Util.getShortPath(sPath);
bool bBlankDefault = true;
string sBody = App.frame.convert2Text(sPath, bBlankDefault);
if (sBody.Trim().Length == 0) return;
try {
MapiMail.SendMail(sSubject, sBody, null, null);
}
catch {
return;
}
} // menuMiscMailBody_Click method

void menuMiscMailAttachTagged_Click(object sender, EventArgs e) {
if (abortInZip()) return;
App.say("Mail attach");
string[] aDirs, aFiles;
string[] aPaths = list_Helper(out aDirs, out aFiles, 1);
if (aPaths.Length == 0) return;

string sSubject = "";
string sBody = "";
FolderWindow mdiChild = App.frame.getActiveChild();
string sPath = Path_Helper();
// ONE FILE GETS ITS TEXT IN THE BODY (22 November 2026): when files were marked but Marked or Current was answered
// Current, the one file is mailed as a lone file is, its text in the body too; before, any mark in view kept the body
// empty. The path is the one list_Helper chose, not the cursor's when they differ.
bool bTags = aPaths.Length != 1;
if (aPaths.Length == 1) sPath = aPaths[0];
if (File.Exists(sPath)) {

if (!bTags) {
sPath = Homer.Util.getShortPath(sPath);
bool bBlankDefault = true;
sBody = App.frame.convert2Text(sPath, bBlankDefault);
if (sBody.Length > 0) sSubject = Path.GetFileName(sPath) + " (in body and attached)";
}
}

KeyValuePair<string, string>[] aAttachments;
aAttachments = new KeyValuePair<string, string>[aFiles.Length];
for (int i = 0; i < aAttachments.Length; i++) {
string sFile = aFiles[i];
aAttachments[i] = new KeyValuePair<String, String>(Path.GetFileName(sFile), sFile);
}
if (sSubject.Length == 0) sSubject = "(" + Homer.Util.stringPlural("attachment", aAttachments.Length) + ")";
try {
MapiMail.SendMail(sSubject, sBody, null, aAttachments);
//MapiMail.SendMail(sSubject, "", aRecipients, aAttachments);
}
catch {
return;
}
} // menuMiscMailAttachTagged_Click method

void menuMiscBatchMail_Click(object sender, EventArgs e) {
string sFilter = "All Files (*.*)|*.*";
string sMail = Homer.LbcAsk.openFileDialog("", App.sBatchMail, sFilter, 0);
if (sMail.Length == 0) return;

App.sBatchMail = sMail;
string[] aMail = Homer.Util.file2String(sMail).Trim().Replace("\r\n", "\n").Split('\n');
int iLength = aMail.Length;
if (iLength == 0) {
Homer.LbcAsk.show("Cannot find message subject", "Error");
return;
}

string sSubject = aMail[0];
string sBody = "";
int iBody = -1;
for (int i = 1; i < iLength; i++) {
sBody = aMail[i].Trim();
if (File.Exists(sBody)) {
iBody = i;
break;
}
}
if (!File.Exists(sBody)) {
Homer.LbcAsk.show("Cannot find message body file", "Error");
return;
}

string sText = Homer.Util.file2String(sBody);
List<string> list = new List<string>();
for (int i = iBody + 1; i < iLength; i++) {
string sRecipient = aMail[i].Trim();
if (sRecipient.Contains("@")) list.Add(sRecipient);
}
if (list.Count == 0) {
Homer.LbcAsk.show("Cannot find any recipients", "Error");
return;
}

foreach (string s in list) {
App.say(s);
App.sendMail(App.sUserName, App.sPassword, App.sSenderAddress, App.sOutgoingServer, sSubject, sText, s);
}
App.say("Done!", true);
} // menuMiscBatchMail_Click method

void zip_Helper(string sLabel, bool bDelete) {
zip_Helper(sLabel, bDelete, false);
} // zip_Helper method

void zip_Helper(string sLabel, bool bDelete, bool bZipList) {
if (!bZipList && abortInZip()) return;
App.say(sLabel);
string sOldDir = Directory.GetCurrentDirectory();
string[] aPaths;
string sZip;
string sDir, sFile = "";
string sZipDir = "";

if (bZipList) {
string sFilter = "All Files (*.*)|*.*";
string sLst = Homer.LbcAsk.openFileDialog("", App.sZipList, sFilter, 0);
if (sLst.Length == 0) return;

App.sZipList = sLst;
aPaths = Homer.Util.file2String(sLst).Replace("\r\n", "\n").Trim().Split('\n');
sZip = aPaths[0];
sZipDir = Path.GetDirectoryName(sZip);
App.SetDirectory(sZipDir);
}
else {
string[] aDirs, aFiles;
aPaths = list_Helper(out aDirs, out aFiles, 1);
if (aPaths.Length == 0) return;
string sFilter = "Zip archives (*.zip)|*.zip";
sZip = Homer.LbcAsk.saveFileDialog("", App.sZipText, sFilter, 0, false);
if (sZip == "") return;
App.sZipText = sZip;
}

ZipFile z;
if (File.Exists(sZip)) {
App.say("Updating");
z = new ZipFile(sZip);
}
else z = ZipFile.Create(sZip);
if (App.sUnarchivePassword.Trim().Length > 0) {
App.say("With password");
z.Password = App.sUnarchivePassword;
}
z.BeginUpdate();
int iFileCount = 0;
try {
for (int i = 0; i < aPaths.Length; i++) {
if (bZipList && i == 0) continue;
string sPath = aPaths[i];
if (sPath.Trim().Length == 0) continue;
sPath = Path.GetFullPath(sPath);
sDir = Path.GetDirectoryName(sPath);
//if (bZipList && Directory.Exists(sDir)) App.SetDirectory(sDir);
string sName = Path.GetFileName(sPath);
App.say(sName);
//Homer.LbcAsk.show(sDir, sPath);
if (Directory.Exists(sPath)) {
sDir = Path.GetDirectoryName(sPath);
//z.AddDirectory(sName);
//z.AddDirectory(sName + @"/");
ReadOnlyCollection<string> list = App.getFiles(sPath, App.sFilterText);
foreach (string s in list) {
if (bZipList) {
sDir = Path.GetDirectoryName(s);
sFile = s;
sDir = Path.GetDirectoryName(s);
if (!Homer.Util.stringEquiv(sZipDir, sDir)) {
if (s.ToLower().StartsWith(sZipDir.ToLower())) sFile = s.Substring(sZipDir.Length + 1);
else sFile = s.Substring(2);
}
}
//else sFile = s.Substring(Path.GetDirectoryName(sPath).Length + 1);
else sFile = s.Substring(Path.GetDirectoryName(sPath).Length).TrimStart('\\');
sName = Path.GetFileName(sFile);
if (!Homer.Util.stringEquiv(Path.GetFullPath(sFile), sZip)) {
App.say(sName);
z.Add(sFile);
iFileCount ++;
}
}
}
else if (File.Exists(sPath)) {
if (bZipList) {
sDir = Path.GetDirectoryName(sPath);
if (!Homer.Util.stringEquiv(sZipDir, sDir)) {
if (sPath.ToLower().StartsWith(sZipDir.ToLower())) sName = sPath.Substring(sZipDir.Length);
else sName = sPath.Substring(2);
}
}
z.Add(sName);
iFileCount ++;
}
else {
App.say(sName +" not found!");
}
}

z.CommitUpdate();
z.Close();
}
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
return;
}

if (testZip(sZip) && bDelete) {
App.say(App.Recycle ? "Recycling" : "Deleting");
foreach (string sItem in aPaths) {
if (Homer.Util.stringEquiv(sItem, sZip)) continue;
App.deleteItem(sItem, App.Recycle);
delete_Helper(sItem);
}
}
if (testZip(sZip)) App.say("Done!", true);
else App.say("Error.");
App.SetDirectory(sOldDir);
//Homer.Util.stringPlural("file", iFileCount);
//Homer.LbcAsk.show(Homer.Util.stringEquiv(Directory.GetCurrentDirectory(), Path.GetDirectoryName(sZip)));
sDir = Path.GetDirectoryName(sZip);
if (Homer.Util.stringEquiv(Directory.GetCurrentDirectory(), sDir)) {
refresh_Helper(sZip);
goTo_Helper(sZip);
}
else {
App.sGoToText = sDir;
App.sOpenText = sDir;
}
} // zip_Helper method

void menuMiscZipTagged_Click(object sender, EventArgs e) {
zip_Helper("Zip", false);
} // menuMiscZipTagged_Click method

void menuMiscZipTaggedThenDelete_Click(object sender, EventArgs e) {
zip_Helper("Zip then delete", true);
} // menuMiscZipTaggedThenDelete_Click method

void menuMiscZipList_Click(object sender, EventArgs e) {
zip_Helper("Zip List", false, true);
} // menuMiscZipList_Click method

void unarchive_Helper(string sLabel, bool bSubdirs) {
bool bSameName = false;
unarchive_Helper(sLabel, bSubdirs, bSameName);
} // unarchive_Helper method

void unarchive_Helper(string sLabel, bool bSubdirs, bool bSameName) {
App.say(sLabel);
string[] aDirs, aFiles;
string[] aPaths = list_Helper(out aDirs, out aFiles, 1);
if (aPaths.Length == 0) return; // nothing to act on, or Cancel in Marked or Current
aPaths = aFiles;
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
if (App.sUnarchivePassword.Trim().Length > 0) {
App.say("With password");
}
string sUnarchiveDir = App.sUnarchiveText;
if (bSameName) {
if (Directory.Exists(sUnarchiveDir)) sUnarchiveDir = Path.GetDirectoryName(sUnarchiveDir);
else sUnarchiveDir = Directory.GetCurrentDirectory();
sUnarchiveDir = Path.Combine(sUnarchiveDir, Path.GetFileNameWithoutExtension(Path_Helper()));
}
else if (!Directory.Exists(sUnarchiveDir)) sUnarchiveDir = Directory.GetCurrentDirectory();

string sDir = Homer.LbcAsk.directoryDialog("Unarchive To", "Folder", sUnarchiveDir).Trim();
if (sDir == "") return;
if (!bSameName) App.sUnarchiveText = sDir;
App.sGoToText = sDir;
App.sOpenText = sDir;

string sZip = "";
string sSubdir = "";
if (mdiChild.InZip) sZip = mdiChild.Text;

for (int i = 0; i < aPaths.Length; i++) {
string sPath = aPaths[i];
if (sPath.EndsWith("/") || sPath.EndsWith(@"\")) continue;
string sName = Path.GetFileName(sPath);
App.say(sName);
try {
if (mdiChild.InZip) {
if (bSubdirs) {
sSubdir = Path.Combine(sDir, Path.GetDirectoryName(sPath.Replace("/", @"\")));
if (!Directory.Exists(sSubdir)) FileSystem.CreateDirectory(sSubdir);
}
else sSubdir = sDir;
string sTarget = zipEntry2Dir(sZip, sPath, sSubdir);
}
else {
// EVERY ARCHIVE GOES THROUGH 7-ZIP (9 October 2026). A test for .zip once chose between 7-Zip and a built-in
// ZIP loop; it had been replaced by if (true), so the loop that followed could never run, and the compiler
// said so (CS0162). The loop, and the list it filled, are gone; what runs is unchanged.
//
// EACH ARCHIVE TO ITS OWN FOLDER, FOR SAME NAME (1 November 2026). Unarchive to Same Name named the folder
// after the current item, so every marked archive went into that one folder.
string sArchiveDir = sDir;
if (bSameName && aPaths.Length > 1) sArchiveDir = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(sDir)), Path.GetFileNameWithoutExtension(sPath));
//
// ALWAYS REPLACED (6 November 2026, Jamal's instruction). Unarchive puts every file of the archive on disk,
// replacing a file of the same name and path without asking: 7-Zip's -aoa. The comparison and question of
// 1 November are gone.
string sOverwrite = "-aoa";
if (!Directory.Exists(sArchiveDir)) Directory.CreateDirectory(sArchiveDir);
z7Entry2Dir(sPath, "*", sArchiveDir, true, sOverwrite);
if (i < aPaths.Length - 1) continue;
App.say("Done!", true);
if (Homer.Util.stringEquiv(Path.GetDirectoryName(sDir), Directory.GetCurrentDirectory())) {
refresh_Helper(sDir);
goTo_Helper(sDir);
}
return;
}
}
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
return;
}
}
App.say("Done!", true);
if (Homer.Util.stringEquiv(Path.GetDirectoryName(sDir), Directory.GetCurrentDirectory())) {
refresh_Helper(sDir);
goTo_Helper(sDir);
}
} // unarchive_Helper method

void menuMiscUnarchiveTagged_Click(object sender, EventArgs e) {
unarchive_Helper("Unarchive", true);
} // menuMiscUnarchiveTagged_Click method

void menuMiscUnarchiveTaggedWithoutSubfolders_Click(object sender, EventArgs e) {
unarchive_Helper("Unarchive without subfolders", false);
} // menuMiscUnarchiveTaggedWithoutSubfolders_Click method

void menuMiscUnarchiveTaggedToSameName_Click(object sender, EventArgs e) {
unarchive_Helper("Unarchive to same name", true, true);
} // menuMiscUnarchiveTaggedToSameName_Click method

void menuMiscUnarchivePassword_Click(object sender, EventArgs e) {
//App.say("Unarchive password");
string sUnarchivePassword = Homer.LbcAsk.input("Unarchive Password", "&UnarchivePassword", App.sUnarchivePassword);
if (sUnarchivePassword == "") return;
App.sUnarchivePassword = sUnarchivePassword;
} // menuMiscUnarchivePassword_Click method

public static List<ZipEntry> oldGetZipEntries(string sZip) {
List<ZipEntry> entryList = new List<ZipEntry>();
using ( ZipInputStream s = new ZipInputStream(File.OpenRead(sZip))) {
if (App.sUnarchivePassword.Trim().Length > 0) {
App.say("With password");
s.Password = App.sUnarchivePassword;
}

ZipEntry entry;
while ((entry = s.GetNextEntry()) != null) {
entryList.Add(entry);
} // while
} // using
return entryList;
} // oldGetZipEntries method

// public static string[] GetZ7Entries(string sZip) {
public static List<string> GetZ7Entries(string sZip) {
string[] aLines = FolderWindow.getZ7List(sZip);
List<string> lEntries = new List<string>();
for (int i = 0; i < aLines.Length; i++) {
string sLine = aLines[i];
if (!sLine.StartsWith("Path =")) continue;
string sPath = sLine.Substring(6).Trim();
// sPath = sPath.Replace(@"\", "/");
lEntries.Add(sPath);
}
return lEntries;
} // GetZ7Entries

public static List<ZipEntry> getZipEntries(string sZip) {
// public static List<string> getZipEntries(string sZip) {
// return GetZ7Entries(sZip);

List<ZipEntry> entryList = new List<ZipEntry>();
ZipFile z = new ZipFile(sZip);
if (App.sUnarchivePassword.Trim().Length > 0) {
App.say("With password");
z.Password = App.sUnarchivePassword;
}

foreach (ZipEntry ze in z) entryList.Add(ze);
return entryList;
} // getZipEntries method

public bool testZ7(string sPath) {
string sExe = Path.Combine(App.sAppDir, "7z.exe");
string sParams = "t " + Homer.Util.stringQuote(sPath) + " -p" + App.sUnarchivePassword;
string sText = Homer.Util.getProgramOutput(sExe, sParams);
if (App.frame != null && App.frame.TopLevelControl.Handle != (IntPtr) Homer.Util.getForegroundWindow()) Homer.Util.forceWindow(App.frame.TopLevelControl.Handle);
sText = sText.Replace("\r\n", "\n");
string sMatch = "\nEverything is Ok\n";
return sText.IndexOf(sMatch) >= 0;
} // testZ7 method

public bool testZip(string sPath) {
if (!File.Exists(sPath)) return false;
string sExt = Path.GetExtension(sPath);
if (sExt.StartsWith(".")) sExt = sExt.Substring(1).ToLower();
if ("|com|doc|docx|exe|msi|pdf|ppt|pptx|xls|xlsx|".IndexOf("|" + sExt + "|") >= 0) return false;

return testZ7(sPath);
} // testZip method

public string z7Entry2Dir(string sZip, string sPath, string sDir, bool bSubfolders) {
return z7Entry2Dir(sZip, sPath, sDir, bSubfolders, "-aoa");
} // z7Entry2Dir method

// z7Entry2Dir with 7-Zip's overwrite switch: -aoa replaces files of the same name, -aos keeps them.
public string z7Entry2Dir(string sZip, string sPath, string sDir, bool bSubfolders, string sOverwrite) {
string sExe = Path.Combine(App.sAppDir, "7z.exe");
string s = " e ";
if (bSubfolders) s = " x ";
// string sCommand = Homer.Util.stringQuote(sExe) + s+ Homer.Util.stringQuote(sZip) + " " + Homer.Util.stringQuote(sPath) + " " + Homer.Util.stringQuote("-o" + sDir) + " -aoa -p" + App.sUnarchivePassword;
string sParams = s + Homer.Util.stringQuote(sZip) + " " + Homer.Util.stringQuote(sPath) + " " + Homer.Util.stringQuote("-o" + sDir) + " " + sOverwrite + " -p" + App.sUnarchivePassword;
// Homer.Util.runHideWait(sCommand);
string sText = Homer.Util.getProgramOutput(sExe, sParams);
if (App.frame != null && App.frame.TopLevelControl.Handle != (IntPtr) Homer.Util.getForegroundWindow()) Homer.Util.forceWindow(App.frame.TopLevelControl.Handle);
sText = sText.Replace("\r\n", "\n");
string sMatch = "\nEverything is Ok\n";
bool bError = sText.IndexOf(sMatch) < 0;
if (bError) App.say("Error.");
string sReturn = Path.Combine(sDir, Path.GetFileName(sPath));
return sReturn;
} // z7Entry2Dir method

public string zipEntry2Dir(string sZip, string sPath, string sDir) {
bool bSubfolders = false;
return zipEntry2Dir(sZip, sPath, sDir, bSubfolders);
} // zipEntry2Dir method

public string zipEntry2Dir(string sZip, string sPath, string sDir, bool bSubfolders) {
// Every archive is opened through 7-Zip. The older reading of ZIP files that
// followed this line could never run, after the return, and drew the compiler's
// unreachable-code warnings; it was removed on 8 October 2026.
return z7Entry2Dir(sZip, sPath, sDir, bSubfolders);
} // zipEntry2Dir method

void menuMiscUnarchiveTest_Click(object sender, EventArgs e) {
string sPath = Path_Helper();
string sName = Path.GetFileName(sPath);
if (!File.Exists(sPath)) {
App.say("unarchive test: " + sName + " is not a file");
return;
}
bool bResult = testZip(sPath);
App.say("unarchive test" + (App.sUnarchivePassword.Trim().Length > 0 ? ", with password" : "") + ": " + (bResult ? "passed" : "failed"));
} // menuMiscUnarchiveTest_Click method

void menuMiscCommandPrompt_Click(object sender, EventArgs e) {
string sCommand = "cmd.exe";
string sParams = "/k";
try {
Process.Start(sCommand, sParams);
}
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
return;
}
} // menuMiscCommandPrompt_Click method

// OPEN IN DbDo (19 October 2026), Control+Shift+Backslash: the Backslash keys open the current
// thing somewhere else -- Explorer with Alt, a command prompt with Control -- and this hands a
// database or data file to DbDo, the same key as DbDo's Show in FileDir going the other way.
void menuMiscOpenInDbDo_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null || mdiChild.bs.Position < 0 || mdiChild.bs.Position >= mdiChild.tbl.DefaultView.Count) return;
string sPath = (string) mdiChild.tbl.DefaultView[mdiChild.bs.Position]["Path"];
if (!File.Exists(sPath)) { App.say("Open in DbDo takes a database or data file, not a folder.", true); return; }
Homer.SuiteCommands.openInHomerApp(this, "DbDo", sPath);
} // menuMiscOpenInDbDo_Click method

void menuMiscExplorerDir_Click(object sender, EventArgs e) {
string sCommand = "Explorer.exe";
string sParams = Directory.GetCurrentDirectory();
try {
Process.Start(sCommand, sParams);
}
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
return;
}
} // menuMiscExplorerDir_Click method

// FTP PUT AND GET FTP RETIRED (24 November 2026, Jamal: "unused and can be retired"). Their code, menu items, settings
// and hints are gone; the kit's Homer.Util.getFtpDir stays for any other user. ROLLBACK: the FileDir release of 24
// November 2026, evening, has them.


void mediaDownload_Helper(string sUrl) {
// yt-dlp fetches video and audio from the many sites it knows, into the folder
// being looked at.  It is given the whole job: it picks the best streams and
// joins them, which is what it is for and what a hand-rolled download cannot do.
//
// Sound only is offered because it is half of why anyone does this: a talk or a
// lecture is worth keeping as audio and nothing else.  That path needs ffmpeg,
// which yt-dlp calls itself, and FileDir puts the folder holding ffmpeg on the
// path it hands over so a copy beside FileDir is found without anything being
// installed.
string sTitle = "Web Download";
string sExe = Homer.Media.findInstalled("yt-dlp");
if (sExe.Length == 0) {
Homer.LbcAsk.show("yt-dlp was not found, so media cannot be fetched from a page.\n\nInstall the media tools from the FileDir installer, or put yt-dlp.exe in the FileDir folder.", sTitle);
return;
}
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;
string sDir = Path_Helper();
if (File.Exists(sDir)) sDir = Path.GetDirectoryName(sDir);
if (!Directory.Exists(sDir)) {
Homer.LbcAsk.show("The current folder could not be worked out, so there is nowhere to save.", sTitle);
return;
}

string[] aWhat = {"Video and sound, best quality", "Sound only, as an MP3 file"};
string sWhat = App.readValue(App.sIniFile, "Data", "MediaDownloadWhat", aWhat[0]);
int iWhat = Array.IndexOf(aWhat, sWhat);
if (iWhat < 0) iWhat = 0;
bool bSort = false;
sWhat = Homer.LbcAsk.pick("Pick", aWhat, null, bSort, iWhat, delegate(string sItem) {
return sItem.StartsWith("Sound") ? "Saves only the sound, as an MP3 file, which is smaller and plays anywhere."
: "Saves the video with its sound, in the best quality offered.";
});
if (sWhat.Length == 0) return;
App.writeValue(App.sIniFile, "Data", "MediaDownloadWhat", sWhat);

StringBuilder sbArgs = new StringBuilder();
sbArgs.Append("--no-playlist --newline --paths ");
sbArgs.Append(Homer.Util.stringQuote(sDir));
if (sWhat == aWhat[1]) sbArgs.Append(" --extract-audio --audio-format mp3");
string sFfmpeg = Homer.Media.ffmpegProgram();
if (sFfmpeg.Length > 0) {
sbArgs.Append(" --ffmpeg-location ");
sbArgs.Append(Homer.Util.stringQuote(Path.GetDirectoryName(sFfmpeg)));
}
sbArgs.Append(" ");
sbArgs.Append(Homer.Util.stringQuote(sUrl));

App.say("Downloading. This can take a while.");
string sOut, sErr;
int iCode = Homer.Media.run(sExe, sbArgs.ToString(), out sOut, out sErr);
if (iCode == 0) {
App.say("Done!", true);
refreshFolder_Helper(mdiChild);
return;
}
// yt-dlp says plainly what went wrong -- an unsupported site, a private video,
// a missing ffmpeg -- so its own words are shown rather than a code.
string sMessage = sErr.Trim();
if (sMessage.Length == 0) sMessage = sOut.Trim();
if (sMessage.Length == 0) sMessage = "yt-dlp returned " + iCode + ".";
Homer.LbcAsk.show("Nothing was downloaded.\n\n" + sMessage, sTitle);
} // mediaDownload_Helper method

void menuMiscWebDownload_Click(object sender, EventArgs e) {
if (abortInZip()) return;
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;

App.say("Web download");
string sUrl = Homer.Util.getUrl();
if (sUrl.Length == 0) sUrl = App.sWebText;
else App.sWebText = sUrl;

sUrl = Homer.LbcAsk.input("Web Address", "Address", sUrl, "WebAddress");
if (sUrl.Length == 0) return;

// A page of links and a page holding a video want opposite treatment, and no
// scrape of the second finds anything: the video is assembled from pieces this
// command cannot see.  When yt-dlp is here, the choice is offered rather than
// guessed at, because a wrong guess costs either a large download or an empty
// list.  The answer is remembered, so the usual case is one keypress.
if (Homer.Media.findInstalled("yt-dlp").Length > 0) {
string[] aHow = {"Download media from this page (yt-dlp)", "List the files linked from this page"};
string sHow = App.readValue(App.sIniFile, "Data", "WebDownloadHow", aHow[0]);
int iHow = Array.IndexOf(aHow, sHow);
if (iHow < 0) iHow = 0;
bool bSortHow = false;
sHow = Homer.LbcAsk.pick("Pick", aHow, null, bSortHow, iHow, delegate(string sItem) {
return sItem.StartsWith("Download") ? "Uses yt-dlp to save the video or sound this page plays, as a streaming site offers it."
: "Lists every file this page links to, so you can choose which to download.";
});
if (sHow.Length == 0) return;
App.writeValue(App.sIniFile, "Data", "WebDownloadHow", sHow);
if (sHow == aHow[0]) {
mediaDownload_Helper(sUrl);
return;
}
}

App.say("Please wait");

List<string[]> listLinks = App.getLinks(sUrl);
List<string> listFiles = new List<string>();
string sRef;
// Work out the name each link would be saved as, the way durl.py does: the
// server-recommended name from Content-Disposition, and an extension inferred
// from the MIME type when the URL carries none.  That is what makes the
// "Extensions" filter below work for links like "site.com/get?id=42", which
// used to show no extension and so could never be picked by type.  A link whose
// URL already ends in a name with an extension costs no network call.
Dictionary<string, string> dNames = new Dictionary<string, string>();
foreach (string[] aLink in listLinks) {
sRef = aLink[0];
string sFile = Homer.Web.suggestedName(sRef);
if (sFile.Length == 0) sFile = Homer.Util.getFileFromUri(sRef);
dNames[sRef] = sFile;
listFiles.Add(sFile);
}

string[] aFiles = listFiles.ToArray();
string sText = Homer.Util.getExtensions(aFiles);
string sResult = Homer.LbcAsk.input("Download Extensions", "Extensions", sText, "DownloadExtensions").Replace(".", "").Trim().ToLower();
if (sResult.Length == 0) return;

string[] aResults = Homer.Util.getFilesWithExtensions(aFiles, sResult);

listFiles.Clear();
List<string> listItems = new List<string>();
List<string> listRefs = new List<string>();
foreach (string[] aLink in listLinks) {
sRef = aLink[0];
string sFile = dNames.ContainsKey(sRef) ? dNames[sRef] : Homer.Util.getFileFromUri(sRef);
string sExt = Path.GetExtension(sFile).TrimStart('.').ToLower();
if (Array.IndexOf(aResults, sFile) == -1) continue;

sText = aLink[1];
if (String.IsNullOrEmpty(sText)) sText = sRef;

listItems.Add(sText + " = " + sFile);
listFiles.Add(sFile);
listRefs.Add(sRef);
}

if (listItems.Count == 0) {
App.say("No items.");
return;
}

string[] aValues = listItems.ToArray();
aResults = Homer.LbcAsk.multiCheckDialog("Pick Files", aValues, new int[] {}, false, 0);
if (aResults.Length == 0) return;

string sDir = Directory.GetCurrentDirectory();
App.say("Downloading");
foreach (string s in aResults) {
int i = listItems.IndexOf(s);
string sFile = listFiles[i];
sRef = listRefs[i];
App.say(sFile);
try {
// Homer.Web assigns the name the server recommends (Content-Disposition, then
// the MIME type for a missing extension), sanitizes it, and makes it unique in
// the target folder -- the durl.py rules.  The name worked out above is passed
// as the suggestion, so it is used when the server offers nothing better.
string sSaved = Homer.Web.download(sRef, sDir, sFile);
if (sSaved.Length == 0) throw new IOException("Download failed: " + sRef);
sFile = sSaved;
}
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
return;
}
refresh_Helper(sFile);
}
App.say("Done!", true);

/*
string sUserName = "";
string sPassword = "";
string sExe = Path.Combine(App.sAppDir, "WebGet.exe");
string sTmp = Path.Combine(App.sAppDir, "WebGet.tmp");

string s = Homer.Util.getUrl();
if (s != "") App.sWebText = s;

string sURL = Homer.LbcAsk.input("Web Address", "&Address", App.sWebText, "WebAddress");
if (sURL.Length > 0) App.sWebText = sURL;
if (sURL.Trim() == "") return;

if (!sURL.Contains("://")) {
sURL = "http://" + sURL;
//if (!sURL.EndsWith("/")) sURL += "/";
}
App.sWebText = sURL;
string sBaseURL = sURL;

string sFile = "";
string[] aLines = null;
string[] aURLs = null;
string[] aLinks = null;
string[] aFiles = null;
App.say("Please wait");
//string sExe = Path.Combine(App.sAppDir, "WebGet.exe");
try {
Homer.Util.runHideWait(sExe + " " + sURL);
}
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
return;
}
//string sTmp = Path.Combine(App.sAppDir, "WebGet.tmp");
aLines = Homer.Util.file2String(sTmp).Replace("\r\n", "\n").Trim().Split('\n');
StringBuilder sbURLs  = new StringBuilder();
StringBuilder sbLinks = new StringBuilder();
StringBuilder sbFiles  = new StringBuilder();
foreach (string sLine in aLines) {
string[] aParts = sLine.Split('\t');
if (aParts.Length < 3) {
//Homer.LbcAsk.show(sLine);
continue;
}
sbURLs.Append(aParts[1] + "\n");
sbLinks.Append(aParts[0] + " = " + aParts[2] + "\n");
sbFiles.Append(aParts[2] + "\n");
}
aURLs = sbURLs.ToString().Trim().Split('\n');
aLinks = sbLinks.ToString().Trim().Split('\n');
aFiles = sbFiles.ToString().Trim().Split('\n');
if (aFiles.Length == 1 && aFiles[0] == "") aFiles = new string[] {};
if (aFiles.Length == 0) {
App.say("No files.");
return;
}

List<int> listFiles = Homer.LbcAsk.multiListDialog("Multi Pick", aLinks, false);
if (listFiles.Count == 0) return;

string sDir = mdiChild.Text;
foreach (int i in listFiles) {
string sName = aFiles[i];
App.say(sName);
sURL = aURLs[i];
sFile = Path.Combine(sDir, sName);
try {
App.deleteFile(sFile, App.Recycle);
App.downloadFile(sURL, sFile, sUserName, sPassword);
}
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
return;
}
refresh_Helper(sFile);
}

App.say("Done!", true);
*/
} // menuMiscWebDownload_Click method

void menuMiscEvaluate_Click(object sender, EventArgs e) {
string sExp = App.sEvaluateText;
sExp = Homer.LbcAsk.input("Evaluate", "Expression", sExp, "Evaluate");
if (sExp == "") return;
App.sEvaluateText = sExp;
FolderWindow mdiChild = App.frame.getActiveChild();
string sResult = App.runScript(sExp, mdiChild, (mdiChild != null ? mdiChild.tbl : null));
if (string.IsNullOrEmpty(sResult)) return;
Clipboard.SetText(sResult);
App.say(sResult);
} // menuMiscEvaluate_Click method

void menuMiscConvertUnits_Click(object sender, EventArgs e) {
//App.say("Convert Units");
int iItem = App.iCalculateItem;
string sBody = Homer.Util.file2String(Path.Combine(App.sShippedConfigs, "Convert.txt")).Trim().Replace("\r\n", "\n");
string[] aBody = sBody.Split('\n');
//Array.Sort(aBody);
string[] aKeys = new string[aBody.Length];
string[] aValues = new string[aBody.Length];
string[] aItems = new string[aBody.Length];
for (int i = 0; i < aBody.Length; i++) {
string[] a = aBody[i].Split('=');
aKeys[i] = a[0];
aValues[i] = a[1];
aItems[i] = a[0].Replace("_TO_", " to ").Replace("_", " ");
}
//string sItem = Homer.LbcAsk.listDialog("Pick", "", aItems, false, iItem);
string sTitle = "Pick (" + aItems.Length + ") and Input";
//List<string> list = Homer.LbcAsk.listInputDialog("Pick and Input", "&Units", aItems, "&Value", App.sCalculateText, 
List<string> list = Homer.LbcAsk.listInputDialog(sTitle, "&Units", aItems, "&Value", App.sCalculateText, false, iItem);
//if (sItem == "") return;
if (list.Count == 0) return;
//string sValue = Homer.LbcAsk.input("Input", "&Value", App.sCalculateText).Trim();
string sItem = list[0];
iItem = Array.IndexOf(aItems, sItem);
App.iCalculateItem = iItem;
string sValue = list[1];
if (sValue == "") return;
App.sCalculateText = sValue;
//string sResult = Double.Parse(aValues[iItem]).ToString();
//sValue += " " + aValues[iItem];
sValue += " * 1.0 " + aValues[iItem];
string sEval = App.runScript(sValue, App.frame.getActiveChild(), null);
if (string.IsNullOrEmpty(sEval) || sEval.StartsWith("ERROR")) return;
double f = Double.Parse(sEval);
string sResult = Math.Round(f, 2).ToString();
Clipboard.SetText(sResult);
App.say(sResult);
} // menuMiscConvertUnits_Click method

void menuMiscStartTimer_Click(object sender, EventArgs e) {
//App.playWav(Path.Combine(App.sShippedData, "BuzzerLong.wav"));
//App.playWav(Path.Combine(App.sShippedData, "whistle.wav"));
//App.playSystemSound(SystemSounds.Exclamation);
//App.playSystemSound(SystemSounds.Question);
//App.playSystemSound(SystemSounds.Hand);
//System.Media.SystemSounds.Hand.Play();

TimeSpan elapsed;
int iInterval = 60;
DateTime dtStop = new DateTime();

if (App.timer == null) {
App.say("Start timer");

string[] aFields = {"&Announcement Interval", "&Stop Time"};
String[] aValues = {App.sTimerInterval, App.sTimerStop};
ArrayList list = Homer.LbcAsk.fieldDialog("Fields", aFields, aValues);
if (list.Count == 0) return;

string sInterval = list[0].ToString().Trim();
if (sInterval == "") sInterval = "0";
App.sTimerInterval = sInterval;
string sStop = list[1].ToString().Trim();
if (sStop == "") sStop = "0";
App.sTimerStop = sStop;

try {
if (sInterval != "0") iInterval = Int32.Parse(sInterval);
if (sStop != "0") {
dtStop = DateTime.Parse(sStop);
if (dtStop <= DateTime.Now) {
App.say("Stop time has already occurred.");
return;
}
}
}
catch (Exception ex) {
Homer.LbcAsk.show(ex.Message, "Error");
return;
}

App.timer = new System.Timers.Timer();
App.timer.Enabled = false;
App.timer.Elapsed += delegate(object o, System.Timers.ElapsedEventArgs args) {
//dtStop = DateTime.Parse(App.sTimerStop);
if (App.sTimerStop != "0" && args.SignalTime >= dtStop) {
string sWav = Path.Combine(App.sShippedData, "chimes.wav");
for (int i = 0; i < 5; i++) App.playWav(sWav);
menuMiscStopTimer.clickOrDescribe();
return;
}
elapsed = App.tsElapsed + (args.SignalTime - App.dtTimerStart);
if (App.sTimerInterval !="" && App.sTimerInterval != "0") timer_Helper(elapsed);};
//}

//if (!App.timer.Enabled && App.tsElapsed.Ticks == 0) {
App.timer.Interval = iInterval * 1000;
App.dtTimerStart = DateTime.Now;
App.timer.Start();
App.dtTimerStart -= TimeSpan.FromMilliseconds(500);
App.say("Go");
}
else if (App.timer.Enabled) {
App.timer.Enabled = false;
App.tsElapsed += DateTime.Now - App.dtTimerStart;
App.say("Pause timer");
timer_Helper(App.tsElapsed);
}
else {
App.timer.Enabled = true;
App.dtTimerStart = DateTime.Now;
App.say("Resume timer");
}
} // menuMiscStartTimer_Click method

void timer_Helper(TimeSpan elapsed) {
if (elapsed.Days > 0) App.say(Homer.Util.stringPlural("day", elapsed.Days), true);
if (elapsed.Hours > 0) App.say(Homer.Util.stringPlural("hour", elapsed.Hours), true);
if (elapsed.Minutes > 0) App.say(Homer.Util.stringPlural("minute", elapsed.Minutes), true);
if (elapsed.Seconds > 0) App.say(Homer.Util.stringPlural("second", elapsed.Seconds), true);
//if (elapsed.Milliseconds > 0) App.say(Homer.Util.stringPlural("millisecond", elapsed.Milliseconds), true);
} // timer_Helper method

void menuMiscStopTimer_Click(object sender, EventArgs e) {
if (App.timer == null) {
App.say("No timer.");
return;
}

App.stopWav();
TimeSpan elapsed;
if (App.timer.Enabled) {
elapsed = App.tsElapsed + (DateTime.Now - App.dtTimerStart);
}
else elapsed = App.tsElapsed;

App.say("Stop timer");
App.timer.Stop();
timer_Helper(elapsed);
App.tsElapsed = new TimeSpan();
App.timer.Dispose();
App.timer = null;
} // menuMiscStopTimer_Click method

void menuMiscConfigureTimer_Click(object sender, EventArgs e) {
string[] aFields = {"&Announcement Interval", "&Stop Time"};
String[] aValues = {App.sTimerInterval, App.sTimerStop};
ArrayList list = Homer.LbcAsk.fieldDialog("Fields", aFields, aValues);
if (list.Count == 0) return;

string sInterval = (string) list[0];
string sStop = (string) list[1];

int iInterval = Int32.Parse(sInterval);
App.sTimerInterval = iInterval.ToString();
DateTime dtStop = DateTime.Parse(sStop);
App.sTimerStop = dtStop.ToString();
} // menuMiscConfigureTimer_Click method

void MenuMiscPlayFolder_Click(object sender, EventArgs e) {
// Play something now in the Homer Player: the marked files; else a play list or a document with media links under
// the cursor; else whatever is on the clipboard if that is playable; else everything playable in this folder.
// (Before 21 November 2026 the clipboard came first and mpv's own window played; Homer Player had its own key.)
//
// THE CLIPBOARD, AND WHY.
//
// mpv plays anything it can reach, and with yt-dlp beside it that includes a
// YouTube address. So a play list of web addresses is as playable as a folder
// of MP3 files, and the clipboard is where such a list arrives -- copied from a
// mail message, a web page, or a file open in EdSharp.
//
// WHAT MPV DOES AND DOES NOT DO WITH THE CLIPBOARD.
//
// mpv reads the clipboard perfectly well at run time: clipboard/text is a
// read and write property, native clipboard support is on by default, and
// Windows has its own backend. Inside a running mpv, Control+V appends the
// file or address in the clipboard to the play list, and plays it at once if
// nothing is playing.
//
// But that is ONE entry, and there is no --playlist=clipboard and no
// clipboard:// protocol -- --playlist takes a file name. A forty-track list
// cannot be handed over that way.
//
// So FileDir writes the clipboard to a temporary play list and hands mpv that.
// It could pipe the same text to --playlist=- instead, and a file is chosen
// deliberately: it can be replayed, saved, or opened as a virtual folder
// afterwards, and standard input can be handed over only once.
//
// Control+V still works inside the player, so more can be queued while
// listening. That is worth knowing and is in the guide.
//
// The clipboard is only used when it LOOKS playable: a web address, or a line
// naming a file that exists. Ordinary copied prose is ignored and the folder is
// played instead, so the command never does something surprising with whatever
// happened to be copied last.
if (abortInZip()) return;
string sTitle = "Play Media";
App.say(sTitle);
if (Homer.Media.mpvProgram().Length == 0) {
Homer.LbcAsk.show("mpv was not found, so there is nothing to play with.\r\n\r\n"
+ "Run installMpv.cmd in the FileDir folder, or install FileDir again and mark the mpv box. "
+ "Export Type (Control+Shift+X), with m3u, still writes a play list without it.\r\n\r\n"
+ "If mpv IS installed, this is where FileDir looked. Send these lines and the search can be widened:\r\n\r\n"
+ Homer.Media.searchLog(), sTitle);
return;
}
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;

// PLAY MEDIA PLAYS IN THE HOMER PLAYER (21 November 2026, the AV group), as DbDo's does: one play command in the suite, on Control+P.
// Homer Player is retired into it, and Play List, which hands a list to mpv's own window, keeps no key. The order:
// the marked files; else a play list or document under the cursor, its media links found; else the clipboard,
// when it holds addresses or file names; else everything playable in the folder.
List<string> lsPlay = new List<string>();
string sWhere = "";
bool bFiles = false;
string[] aDirs, aFiles;
string[] aPaths = list_Helper(out aDirs, out aFiles, 1);
if (aPaths.Length == 0) return; // nothing to act on, or Cancel in Marked or Current

// 1. The marked files -- or, when some are marked and Marked or Current was answered Current, the current one.
bool bAnyMarked = false;
foreach (DataRowView rowMarked in mdiChild.tbl.DefaultView) if ((char) rowMarked["Tagged"] == '>') { bAnyMarked = true; break; }
if (aPaths.Length > 1 || bAnyMarked) {
foreach (string sPath in aPaths)
if (File.Exists(sPath) && isPlayable_Helper(sPath)) lsPlay.Add(sPath);
if (lsPlay.Count > 0) { sWhere = "the marked files"; bFiles = true; }
}

// 2. A play list under the cursor, or a document whose text holds media links: the Homer Player reads it. A file
// that is neither (a program, a picture, a document without links) does not stop the folder from playing.
if (lsPlay.Count == 0 && aPaths.Length == 1 && File.Exists(aPaths[0])) {
string sOne = aPaths[0];
string sOneExt = Path.GetExtension(sOne).ToLower();
bool bPlayList = sOneExt == ".m3u" || sOneExt == ".m3u8" || sOneExt == ".pls";
bool bDocument = !bPlayList && !isPlayable_Helper(sOne)
&& (Homer.Conversion.readableAsText(sOne) || ".docx.pdf.rtf.epub.odt".IndexOf(sOneExt.Length > 1 ? sOneExt : "?", StringComparison.Ordinal) >= 0);
if (bPlayList || (bDocument && documentLinks_Helper(sOne).Count > 0)) {
homerPlayer_Helper(new string[] { sOne });
return;
}
}

// 3. The clipboard, when it holds addresses or file names.
if (lsPlay.Count == 0) {
foreach (string sLine in clipboardPlaylist_Helper()) lsPlay.Add(sLine);
if (lsPlay.Count > 0) sWhere = "the clipboard";
}

// 4. Everything playable in the window, in the order shown. Sort by date and
// this plays in date order, which is how a recording session or a downloaded
// series wants to be heard.
if (lsPlay.Count == 0) {
DataView view = mdiChild.tbl.DefaultView;
for (int i = 0; i < view.Count; i++) {
string sPath = (string) view[i]["Path"];
if (File.Exists(sPath) && isPlayable_Helper(sPath)) lsPlay.Add(sPath);
}
if (lsPlay.Count > 0) { sWhere = "this folder"; bFiles = true; }
}

if (lsPlay.Count == 0) {
App.say("Nothing to play. Copy a play list or some addresses, or move to a folder holding sound or video.", true);
return;
}

Homer.Log.info("Play Media: " + lsPlay.Count + " entries from " + sWhere + ".");

// Warned before the silence rather than after it. If nothing in the list names
// a media file, every entry is a page the player has to fetch and examine
// first, which takes seconds each and fails outright on a site yt-dlp does not
// know. A hundred and eighty-five of those is a long wait with nothing to hear,
// and that is what happened.
int iPages = 0;
int iAddresses = 0;
foreach (string sEntry in lsPlay) {
if (sEntry.StartsWith("#")) continue;
if (sEntry.IndexOf("://", StringComparison.Ordinal) < 0) continue;
iAddresses++;
if (!isDirectMedia_Helper(sEntry)) iPages++;
}
if (iAddresses > 0 && iPages == iAddresses) {
string[] aButtons = {"&Try anyway", "Cancel"};
string sWarn = Homer.Util.stringPlural("address", iAddresses)
+ ", and not one of them names a media file. They look like web pages.\r\n\r\n"
+ "The player must fetch and examine each page before anything can play. That takes "
+ "several seconds each, and does not work at all for a site it does not recognise, so "
+ "this could be a long wait with nothing to hear.\r\n\r\n"
+ "Addresses that end in .mp3 or .m4a play at once. A podcast's own feed usually holds "
+ "those, where its web pages do not.";
if (Homer.LbcAsk.choose(sTitle, sWarn, aButtons, 1) != "&Try anyway") return;
}
List<Homer.MediaTrack> lsTracks = bFiles ? Homer.MediaPlayer.fromFiles(lsPlay) : Homer.MediaPlayer.fromPlaylistLines(lsPlay);
Homer.MediaPlayer.run(App.frame, sWhere == "this folder" ? mdiChild.Text : "Player", sWhere, lsTracks, bRecordPlayback);
} // MenuMiscPlayFolder_Click method

bool bRecordPlayback = false;

// RECORD PLAYBACK (21 November 2026, the AV group): Control+Shift+P, Play Media playing at once and recording, as in DbDo. Shift adds
// recording to Play Media, and P begins Playback.
void menuMiscRecordPlayback_Click(object sender, EventArgs e) {
bRecordPlayback = true;
try { MenuMiscPlayFolder_Click(sender, e); }
finally { bRecordPlayback = false; }
} // menuMiscRecordPlayback_Click method

List<string> linksToPlay_Helper(string sText) {
// Media links found in a piece of text, with their titles.
//
// This was inside the clipboard reader, and is now its own so that Play List
// on a single document can use exactly the same rules. One place decides what
// counts as a link, so the two commands can never disagree about a file.
List<string> lsKept = new List<string>();
List<string> lsSeen = new List<string>();
if (sText == null || sText.Length == 0) return lsKept;
sText = sText.TrimStart('\uFEFF');
int iFound = 0;

foreach (Match link in Regex.Matches(sText, @"\[([^\]]{1,120})\]\(\s*(https?://[^\s\)]+)\s*\)")) {
if (addAddress_Helper(lsKept, lsSeen, link.Groups[2].Value, link.Groups[1].Value)) iFound++;
}
foreach (Match link in Regex.Matches(sText,
@"<a\b[^>]*href\s*=\s*[""']\s*(https?://[^""'\s>]+)\s*[""'][^>]*>(.*?)</a>",
RegexOptions.IgnoreCase | RegexOptions.Singleline)) {
string sTitle = Regex.Replace(link.Groups[2].Value, "<[^>]+>", "").Trim();
if (addAddress_Helper(lsKept, lsSeen, link.Groups[1].Value, sTitle)) iFound++;
}
foreach (Match link in Regex.Matches(sText, @"HYPERLINK\s+""(https?://[^""]+)""", RegexOptions.IgnoreCase)) {
if (addAddress_Helper(lsKept, lsSeen, link.Groups[1].Value, "")) iFound++;
}
foreach (string sRaw in sText.Replace("\r\n", "\n").Split('\n')) {
string sLine = sRaw.Trim();
if (sLine.Length == 0 || sLine.StartsWith("#")) continue;
foreach (Match search in Regex.Matches(sLine, @"ytdl://\S.*$")) {
if (addAddress_Helper(lsKept, lsSeen, search.Value.Trim(), "")) iFound++;
}
if (sLine.StartsWith("ytdl://", StringComparison.OrdinalIgnoreCase)) continue;
foreach (Match bare in Regex.Matches(sLine, @"(?:https?|rtmp|rtsp|mms|srt)://[^\s""'<>\)\]]+")) {
if (addAddress_Helper(lsKept, lsSeen, bare.Value, "")) iFound++;
}
if (sLine.IndexOf("://", StringComparison.Ordinal) < 0) {
bool bFile = false;
try { bFile = File.Exists(sLine); }
catch (Exception) { }
if (bFile && addAddress_Helper(lsKept, lsSeen, sLine, "")) iFound++;
}
}
if (iFound < 2) return new List<string>();

// A direct media address beats a page address, since a page has to be fetched
// and examined before anything can play.
List<string> lsDirect = new List<string>();
int iDirect = 0;
for (int i = 0; i < lsKept.Count; i++) {
string sEntry = lsKept[i];
if (sEntry.StartsWith("#")) continue;
if (!isDirectMedia_Helper(sEntry)) continue;
if (i > 0 && lsKept[i - 1].StartsWith("#EXTINF")) lsDirect.Add(lsKept[i - 1]);
lsDirect.Add(sEntry);
iDirect++;
}
if (iDirect >= 2) return lsDirect;
return lsKept;
} // linksToPlay_Helper method

// The facts the last document gave up, waiting to be attached to the tracks
// built from it. One document is read at a time, so one holder is enough.
Dictionary<string, Dictionary<string, string>> gDocumentFacts
= new Dictionary<string, Dictionary<string, string>>();

List<Homer.MediaTrack> tracksWithFacts_Helper(List<string> lsLines) {
// Tracks from play list lines, each carrying whatever the document said about
// it: the date, the duration, the summary, the people. The address is the key,
// because that is the one thing both halves agree on.
List<Homer.MediaTrack> lsTracks = Homer.MediaPlayer.fromPlaylistLines(lsLines);
int iWithFacts = 0;
foreach (Homer.MediaTrack track in lsTracks) {
Dictionary<string, string> dFacts;
if (!gDocumentFacts.TryGetValue(track.sTarget, out dFacts)) continue;
foreach (KeyValuePair<string, string> oPair in dFacts) track.addFact(oPair.Key, oPair.Value);
// A duration written in the document saves playing the track to find out.
if (track.dSeconds <= 0 && dFacts.ContainsKey("Duration")) {
double dLength = Homer.Mpv.parseTime(dFacts["Duration"]);
if (dLength > 0) track.dSeconds = dLength;
}
if (track.sEpisode.Length == 0 && dFacts.ContainsKey("Episode")) track.sEpisode = dFacts["Episode"];
iWithFacts++;
}
if (iWithFacts > 0) Homer.Log.info("Play List: the document described " + iWithFacts + " of " + lsTracks.Count + " tracks");
return lsTracks;
} // tracksWithFacts_Helper method

Dictionary<string, Dictionary<string, string>> documentFacts_Helper(string sText) {
// What a podcast directory says about each episode, keyed by the address.
//
// These directories are written the same way every time: a heading holding the
// media link, and under it a run of paragraphs of the form "Field: value" --
// Date, Duration, Summary, and often the people and topics. All of it was being
// thrown away, so a search for somebody named in a summary found nothing and
// the player knew only what the link text said.
//
// Nothing here is required: a document written some other way simply yields no
// facts, and the player carries on with the title.
Dictionary<string, Dictionary<string, string>> dByAddress = new Dictionary<string, Dictionary<string, string>>();
if (string.IsNullOrEmpty(sText)) return dByAddress;
try {
foreach (Match oHeading in Regex.Matches(sText,
@"<h[23][^>]*>\s*<a\b[^>]*href\s*=\s*[""']\s*(https?://[^""'\s>]+)\s*[""'][^>]*>(.*?)</a>\s*</h[23]>(.*?)(?=<h[23]\b|$)",
RegexOptions.IgnoreCase | RegexOptions.Singleline)) {
string sAddress = oHeading.Groups[1].Value.Trim();
string sBlock = oHeading.Groups[3].Value;
Dictionary<string, string> dFacts = new Dictionary<string, string>();
foreach (Match oField in Regex.Matches(sBlock,
@"<strong>\s*([^<:]{1,40}?)\s*:?\s*</strong>\s*:?\s*(.*?)(?=</p>)",
RegexOptions.IgnoreCase | RegexOptions.Singleline)) {
string sField = Regex.Replace(oField.Groups[1].Value, "<[^>]+>", "").Trim();
string sValue = Regex.Replace(oField.Groups[2].Value, "<[^>]+>", " ").Trim();
sValue = Regex.Replace(sValue, @"\s+", " ");
if (sField.Length == 0 || sValue.Length == 0) continue;
if (!dFacts.ContainsKey(sField)) dFacts[sField] = sValue;
}
// The episode page, which is a link rather than a field, and worth keeping:
// it is where a person goes when the audio is not enough.
Match oPage = Regex.Match(sBlock,
@"<a\b[^>]*href\s*=\s*[""']\s*(https?://[^""'\s>]+)\s*[""'][^>]*>\s*Episode page\s*</a>",
RegexOptions.IgnoreCase);
if (oPage.Success && !dFacts.ContainsKey("Episode page")) dFacts["Episode page"] = oPage.Groups[1].Value.Trim();
if (dFacts.Count > 0 && !dByAddress.ContainsKey(sAddress)) dByAddress[sAddress] = dFacts;
}
}
catch (Exception ex) {
Homer.Log.info("Could not read the document's own metadata: " + ex.Message);
}
return dByAddress;
} // documentFacts_Helper method

List<string> documentLinks_Helper(string sPath) {
// The media links inside one document, as play list lines.
//
// THE FILE IS READ RAW, NOT AS PLAIN TEXT, and that distinction is the whole
// bug this replaced.
//
// toPlainText hands a web page to Pandoc with "-t plain", which is right for
// reading aloud and fatal here: plain text has no links in it, so Pandoc
// DELETES every address and leaves only the words. A directory of podcasts came
// back as a list of show names with nothing to play. Markdown directories still
// worked, because those are read straight off the disk -- which is exactly why
// this failed on .htm and not on .md.
//
// So the bytes are read as they are, and the links are found in the markup, the
// same way the clipboard is read when a page is copied from a browser.
//
// Play List and Homer Player both call this, so the two can never disagree about
// what a document holds.
string sText = "";
try {
sText = Homer.Util.file2String(sPath);
}
catch (Exception ex) {
Homer.Log.info("Could not read " + sPath + ": " + ex.Message);
}
// A format that is not text at all -- a Word document, a PDF -- has no markup
// to scan, so it goes through the extractor after all. Its links are gone, but
// an address written out in the body of the text still survives.
if (sText.Length == 0 || !Homer.Conversion.readableAsText(sPath)
|| sText.IndexOf("://", StringComparison.Ordinal) < 0) {
string sReadError;
string sExtracted = Homer.Conversion.toPlainText(sPath, out sReadError);
if (sExtracted.Length > 0) sText = sExtracted;
}
// The document's own account of each episode, kept for the tracks that are
// about to be built from these links.
gDocumentFacts = documentFacts_Helper(sText);
List<string> lsLinks = linksToPlay_Helper(sText);
// LOGGED HERE, where the text still exists. Both commands report nothing found;
// only this method can say how much it had to look at, which is the difference
// between "the document has no links" and "the document could not be read".
if (lsLinks.Count == 0) {
Homer.Log.info("No media links in " + sPath
+ " (" + sText.Length + " characters read).");
}
return lsLinks;
} // documentLinks_Helper method

List<string> clipboardPlaylist_Helper() {
// The clipboard as a list of things to play.
//
// The rules for what counts as a link live in linksToPlay_Helper, which Play
// List uses on a document as well. One place decides, so the two commands can
// never disagree about the same file.
//
// The clipboard is read as HTML and rich text before plain text, because a
// page copied from a browser keeps its addresses in the markup and only the
// visible words in the text: asking for text alone throws the addresses away.
return linksToPlay_Helper(clipboardText_Helper());
} // clipboardPlaylist_Helper method

bool isDirectMedia_Helper(string sAddress) {
// A ytdl search is not a page: yt-dlp resolves it to a media stream, so it
// plays at once and must not raise the warning meant for lists of web pages.
if (sAddress.StartsWith("ytdl://", StringComparison.OrdinalIgnoreCase)) return true;
// Whether an address names a media file outright, rather than a page that has
// one somewhere on it. Judged by the extension before any query string, since a
// podcast address usually carries tracking parameters after a question mark.
string sPath = sAddress;
int iQuery = sPath.IndexOfAny(new char[] {'?', '#'});
if (iQuery >= 0) sPath = sPath.Substring(0, iQuery);
string sExt = "";
try { sExt = Path.GetExtension(sPath).ToLower(); }
catch (Exception) { return false; }
foreach (string sMedia in new string[] {
".mp3", ".m4a", ".aac", ".ogg", ".oga", ".opus", ".flac", ".wav", ".wma",
".mp4", ".m4v", ".mkv", ".webm", ".mov", ".avi", ".flv", ".m3u8"})
if (sExt == sMedia) return true;
return false;
} // isDirectMedia_Helper method

string unwrapAddress_Helper(string sAddress) {
// The real address inside a wrapper.
//
// Mail systems rewrite every link they forward. Outlook's Safe Links turns
// https://example.com/show.mp3 into a safelinks.protection.outlook.com address
// with the original buried in a url parameter, so a saved newsletter has no
// recognisable media links in it at all -- only tracking addresses that all
// look alike. Unwrapping gives back the address the sender wrote, which is the
// one worth judging and the one worth playing.
if (sAddress.IndexOf("safelinks.protection.outlook.com", StringComparison.OrdinalIgnoreCase) < 0
&& sAddress.IndexOf("urldefense", StringComparison.OrdinalIgnoreCase) < 0) return sAddress;
try {
Match oInner = Regex.Match(sAddress, @"[?&]url=([^&]+)", RegexOptions.IgnoreCase);
if (!oInner.Success) return sAddress;
string sReal = Uri.UnescapeDataString(oInner.Groups[1].Value);
if (sReal.StartsWith("http", StringComparison.OrdinalIgnoreCase)) return sReal;
}
catch (Exception) { }
return sAddress;
} // unwrapAddress_Helper method

bool addAddress_Helper(List<string> lsKept, List<string> lsSeen, string sAddress, string sTitle) {
// Add one address, with its title when there is one, unless it has been seen.
//
// A saved web page names the same address in several places, and a Markdown
// document often repeats a link in a list and again in prose. Playing a show
// three times because its address appeared three times is not what anybody
// meant.
if (sAddress == null) return false;
sAddress = unwrapAddress_Helper(sAddress.Trim().TrimEnd('.', ',', ';'));
if (sAddress.Length == 0) return false;
foreach (string sHad in lsSeen) if (Homer.Util.stringEquiv(sHad, sAddress)) return false;
lsSeen.Add(sAddress);
if (sTitle != null && sTitle.Trim().Length > 0) {
// #EXTINF is where a play list keeps its titles, and mpv reads them.
lsKept.Add("#EXTINF:-1," + sTitle.Trim().Replace("\r", " ").Replace("\n", " "));
}
lsKept.Add(sAddress);
return true;
} // addAddress_Helper method

string clipboardText_Helper() {
// The clipboard as text, whatever format it arrived in.
//
// A page copied from a browser is on the clipboard as HTML as well as text,
// and a passage from Word as rich text. Asking only for plain text throws away
// the addresses, because the visible text of a link is its title and the
// address lives in the markup. So the richer formats are asked for first, and
// the links are read out of the markup itself.
try {
DataObject data = Clipboard.GetDataObject() as DataObject;
if (data == null) return "";
StringBuilder sb = new StringBuilder();
foreach (string sFormat in new string[] {"HTML Format", DataFormats.Rtf}) {
if (!data.GetDataPresent(sFormat)) continue;
object oValue = data.GetData(sFormat);
if (oValue is string) sb.Append((string) oValue).Append("\r\n");
}
if (data.GetDataPresent(DataFormats.UnicodeText)) {
object oText = data.GetData(DataFormats.UnicodeText);
if (oText is string) sb.Append((string) oText);
}
return sb.ToString();
}
catch (Exception) {
try { return Clipboard.ContainsText() ? Clipboard.GetText() : ""; }
catch (Exception) { return ""; }
}
} // clipboardText_Helper method


bool isPlayable_Helper(string sPath) {
// Sound or moving pictures. Asked of Homer.Conversion, which already keeps the
// lists that Export Type uses, so a format added there is playable here too
// without a second list to keep in step.
string sCategory = Homer.Conversion.categoryOf(sPath);
return sCategory == "audio" || sCategory == "video";
} // isPlayable_Helper method

void menuMiscHomerPlayer_Click(object sender, EventArgs e) {
// Play the same things Play List plays, but inside FileDir rather than inside
// mpv's own window.
//
// WHY BOTH COMMANDS EXIST.
//
// Play List (Control+Shift+L) hands everything to mpv and steps out of the
// way. mpv takes the foreground, its keys work, and FileDir is not involved
// again until you press q. That is the right shape for "start this and let it
// run", and it is unchanged.
//
// Homer Player keeps the list here: the tracks sit in a listbox with the names
// they arrived with -- for a document, the words somebody wrote about each
// link -- and every key belongs to the dialog. mpv plays with no window at
// all, so nothing takes the foreground and nothing has keys of its own.
//
// The sources are identical, deliberately. One command to learn about what can
// be played, two ways to play it.
if (abortInZip()) return;
App.say("Homer Player");
string[] aQueueDirs, aQueueFiles;
string[] aQueuePaths = list_Helper(out aQueueDirs, out aQueueFiles, 1);
if (aQueuePaths.Length == 0) return; // nothing to act on, or Cancel in Marked or Current
aQueuePaths = aQueueFiles;
homerPlayer_Helper(aQueuePaths);
} // menuMiscHomerPlayer_Click method

// homerPlayer_Helper: a play list, a media file or the media links in a document, or several marked files, queued
// in the Homer Player. Play Media and Record Playback come here for a single play list or document.
void homerPlayer_Helper(string[] aQueuePaths) {
if (aQueuePaths.Length == 0) return;

List<Homer.MediaTrack> lsTracks = null;
string sQueueTitle = "Player";
// Where the queue came from, in a few words. It goes in the list's own label,
// which a screen reader reads every time the cursor enters the list, rather
// than only in the title bar, which is read once.
string sQueueSource = "";

if (aQueuePaths.Length == 1 && File.Exists(aQueuePaths[0])) {
string sOne = aQueuePaths[0];
string sOneExt = Path.GetExtension(sOne).ToLower();
string sLeaf = Path.GetFileName(sOne);
if (sOneExt == ".m3u" || sOneExt == ".m3u8" || sOneExt == ".pls") {
try {
lsTracks = Homer.MediaPlayer.fromPlaylistLines(File.ReadAllLines(sOne));
}
catch (Exception ex) {
Homer.Log.info("Homer Player: could not read " + sOne + ": " + ex.Message);
}
sQueueTitle = sLeaf;
sQueueSource = sLeaf;
}
else if (isPlayable_Helper(sOne)) {
lsTracks = Homer.MediaPlayer.fromFiles(new string[] { sOne });
sQueueTitle = sLeaf;
sQueueSource = sLeaf;
}
else {
App.say("Looking for media links in " + sLeaf);
List<string> lsFound = documentLinks_Helper(sOne);
lsTracks = tracksWithFacts_Helper(lsFound);
sQueueTitle = sLeaf;
sQueueSource = "links in " + sLeaf;
if (lsTracks.Count == 0) {
App.say("0 media links in " + sLeaf, true);
return;
}
}
}
else {
// Several tagged files are a queue already. Anything that is not media is
// left out rather than handed to the player to refuse.
List<string> lsPlayable = new List<string>();
foreach (string sPath in aQueuePaths) if (isPlayable_Helper(sPath)) lsPlayable.Add(sPath);
lsTracks = Homer.MediaPlayer.fromFiles(lsPlayable);
sQueueSource = "the marked files";
}

if (lsTracks == null || lsTracks.Count == 0) {
App.say("0 tracks to play", true);
return;
}
Homer.Log.info("Homer Player: " + lsTracks.Count + " tracks");
Homer.MediaPlayer.run(App.frame, sQueueTitle, sQueueSource, lsTracks, bRecordPlayback);
} // homerPlayer_Helper method

void menuMiscPlayList_Click(object sender, EventArgs e) {
// Make a play list of the tagged files, and, when mpv is installed, offer to
// play it there and then.
//
// WHY THIS COMMAND RATHER THAN A NEW ONE.
//
// A play list is already the thing that says "these files, in this order" --
// which is exactly what a player needs. Hanging playback off it means no new
// key to learn, no second way of choosing files, and the list is still on disk
// afterwards for any other player. FileDir has few keys left, and this one was
// already the right place.
//
// Without mpv the command behaves exactly as it always has: the list is
// written and nothing else is said. A person who does not play media from the
// file list sees no change at all.
if (abortInZip()) return;
App.say("Play list");
string[] aDirs, aFiles;
string[] aPaths = list_Helper(out aDirs, out aFiles, 1);
if (aPaths.Length == 0) return;

// WITH NOTHING TAGGED, THE COMMAND READS THE ITEM YOU ARE ON.
//
// The same idea as Control+C in EdSharp taking the current line when there is
// no selection: with no selection, act on what is under the cursor, and act on
// it sensibly. A single file is not a set worth writing a list about, so the
// question becomes "what does this one file mean here", and there are three
// useful answers.
//
//   A play list        -- play it. Nothing to write; it already exists.
//   A sound or a video -- play it.
//   Anything readable  -- look inside for links to media and play those, which
//                         is exactly what Alt+Shift+L does with the clipboard.
//                         A directory of podcasts is the case this serves: put
//                         the cursor on it, press the key, and it plays.
//
// Several files tagged still means what it always meant: write a play list of
// them. That is the case where a list is the point.
if (aPaths.Length == 1 && File.Exists(aPaths[0])) {
string sOne = aPaths[0];
string sOneExt = Path.GetExtension(sOne).ToLower();
bool bList = sOneExt == ".m3u" || sOneExt == ".m3u8" || sOneExt == ".pls";
bool bMedia = isPlayable_Helper(sOne);
bool bReadable = Homer.Conversion.readableAsText(sOne);
if (bList || bMedia || bReadable) {
if (Homer.Media.mpvProgram().Length == 0) {
Homer.LbcAsk.show("mpv is not installed, so there is nothing to play with.\r\n\r\n"
+ "Run installMpv.cmd in the FileDir folder, or install FileDir again and mark the mpv box.\r\n\r\n"
+ "Mark two or more files and press this key again to write a play list without playing it.", "Play List");
return;
}
// A play list or a media file goes straight to the player.
if (bList || bMedia) {
List<Homer.MediaTrack> lsOne = (bList && !bMedia)
? Homer.MediaPlayer.fromPlaylistLines(File.ReadAllLines(sOne))
: Homer.MediaPlayer.fromFiles(new string[] { sOne });
playQueue_Helper(lsOne, Path.GetFileName(sOne), Path.GetFileName(sOne));
return;
}
// Otherwise the file is read and its links are gathered, the same way the
// clipboard is read. A document with no links in it is not a failure worth a
// dialog; it simply has nothing to play.
App.say("Looking for media links in " + Path.GetFileName(sOne));
List<string> lsFound = documentLinks_Helper(sOne);
if (lsFound.Count == 0) {
// The count of characters read is logged by documentLinks_Helper itself, which
// is the only place that still has the text. A run that finds nothing must
// leave a trace, or a report that some files worked and some did not cannot be
// told apart from a report that the command was never pressed.
App.say("No media links in " + Path.GetFileName(sOne) + ".", true);
return;
}
string sTempList = Path.Combine(Path.GetTempPath(), "FileDir_play.m3u");
try {
File.WriteAllText(sTempList, "#EXTM3U\r\n" + String.Join("\r\n", lsFound.ToArray()), new UTF8Encoding(false));
}
catch (Exception ex) {
Homer.LbcAsk.show("The play list could not be written.\r\n\r\n" + ex.Message, "Play List");
return;
}
int iLinks = 0;
foreach (string sEntry in lsFound) if (!sEntry.StartsWith("#")) iLinks++;
Homer.Log.info("Play List: " + iLinks + " links from " + sOne);
playQueue_Helper(tracksWithFacts_Helper(lsFound), Path.GetFileName(sOne), "links in " + Path.GetFileName(sOne));
return;
}
}

// SEVERAL TAGGED FILES ARE A QUEUE, NOT A FILE TO NAME.
//
// This used to ask for a file name, write an .m3u, and hand it to mpv's own
// window. Writing a play list is still available -- it is one of the choices in
// Export Type, on Alt+Shift+X -- but it is a different job from playing, and asking
// for a file name before anything can be heard was a form to fill in on the way
// to pressing play.
playQueue_Helper(Homer.MediaPlayer.fromFiles(aPaths), "Player", "the marked files");
} // menuMiscPlayList_Click method

void writePlaylist_Helper(string[] aPaths) {
// One .m3u naming the tagged files, in the order they are tagged.
//
// Only what mpv can read goes in: a play list with a spreadsheet in it is a
// play list that stops when it reaches the spreadsheet.
List<string> lsMedia = new List<string>();
foreach (string sPath in aPaths) {
if (File.Exists(sPath) && Homer.Mpv.canPlay(sPath)) lsMedia.Add(sPath);
}
if (lsMedia.Count == 0) { App.say("0 media files to list", true); return; }
int iLeftOut = aPaths.Length - lsMedia.Count;

string sFile = Path.Combine(Directory.GetCurrentDirectory(), "PlayList.m3u");
sFile = Homer.Util.getUniqueName(sFile);
sFile = Homer.LbcAsk.saveFileDialog("Save Play List", sFile, "Play lists (*.m3u)|*.m3u", 1, true);
if (sFile == null || sFile.Trim().Length == 0) return;

StringBuilder sbList = new StringBuilder();
sbList.Append("#EXTM3U\r\n");
foreach (string sPath in lsMedia) {
sbList.Append("#EXTINF:-1,");
sbList.Append(Path.GetFileNameWithoutExtension(sPath));
sbList.Append("\r\n");
sbList.Append(sPath);
sbList.Append("\r\n");
}
try {
// UTF-8 with no byte order mark: several players read a mark at the head of a
// play list as part of the first entry and then cannot find it.
File.WriteAllText(sFile, sbList.ToString(), new UTF8Encoding(false));
}
catch (Exception ex) {
Homer.LbcAsk.show("The play list could not be written.\r\n\r\n" + ex.Message, "Export Type");
return;
}
Homer.Log.info("Export Type: wrote " + lsMedia.Count + " entries to " + sFile);
if (iLeftOut > 0) App.say(Homer.Util.stringPlural("item", iLeftOut) + " left out, not media");
App.say(Homer.Util.stringPlural("track", lsMedia.Count) + " written");
refresh_Helper(sFile);
goTo_Helper(sFile);
} // writePlaylist_Helper method

void playQueue_Helper(List<Homer.MediaTrack> lsTracks, string sTitle, string sSource) {
// Open the Homer Player on a queue, leaving out anything mpv cannot read.
//
// WHAT IS LEFT OUT IS SAID ONCE, AS A COUNT. mpv handed something it cannot
// read draws an error on its own display, which is never spoken: silence and a
// window that will not answer. Asking first turns that into one short sentence.
if (lsTracks == null || lsTracks.Count == 0) { App.say("0 tracks", true); return; }
List<Homer.MediaTrack> lsPlayable = new List<Homer.MediaTrack>();
foreach (Homer.MediaTrack track in lsTracks) if (Homer.Mpv.canPlay(track.sTarget)) lsPlayable.Add(track);
int iSkipped = lsTracks.Count - lsPlayable.Count;
if (lsPlayable.Count == 0) {
// THE ANSWER IS THE COUNT, AND THE COUNT IS THE ANSWER. A document with links
// in it but no media -- a saved newsletter, say -- used to open a player full
// of tracking addresses that played nothing. It now says what is true.
App.say("0 media links, of " + Homer.Util.stringPlural("link", lsTracks.Count), true);
Homer.Log.info("Play List: nothing playable among " + lsTracks.Count + " links");
return;
}
if (iSkipped > 0) {
App.say(Homer.Util.stringPlural("item", iSkipped) + " left out, not media");
Homer.Log.info("Play List: left out " + iSkipped + " items mpv cannot read");
}
Homer.MediaPlayer.run(App.frame, sTitle, sSource, lsPlayable);
} // playQueue_Helper method

void playMedia_Helper(string sPlayList) {
// Hand a play list to mpv and let it play.
//
// NO QUESTIONS. This used to ask whether to play sound and picture or sound
// alone, and remembered the answer. That was a menu in front of a command whose
// whole point is to start playing: the default experience is the whole one, and
// mpv's own keys handle the rest -- there is a key in the player for muting the
// video if that is ever wanted.
//
// mpv is left to run on its own rather than waited for: it is a player, the
// person will be listening to it, and FileDir should not sit frozen meanwhile.
// Its own keys work in its window -- space to pause, arrows to seek, angle
// brackets for the previous and next item, q to stop.
string sTitle = "Play Media";
string sMpv = Homer.Media.mpvProgram();
if (sMpv.Length == 0) return;

StringBuilder sbArgs = new StringBuilder();

// mpv reaches YouTube and the rest through yt-dlp, which it looks for on the
// path. FileDir may hold the only copy -- beside its own program, where mpv
// would never look -- so it is named outright when it is there. Options come
// before the file, as mpv's own synopsis has them.
string sYtDlp = Homer.Media.findInstalled("yt-dlp");
if (sYtDlp.Length > 0) {
sbArgs.Append("--script-opts=ytdl_hook-ytdl_path=");
sbArgs.Append(Homer.Util.stringQuote(sYtDlp));
sbArgs.Append(" ");
}

// A WINDOW STRAIGHT AWAY.
//
// Without this, mpv shows nothing until it has decoded something. A list that
// is slow to start -- or never starts -- leaves a player running with no window
// at all: not on the task bar, not reachable by Alt+Tab, and no way to press q
// at it. That is exactly what happened with a list of podcast page addresses,
// each of which had to be fetched before anything could play.
//
// This is the one option added back after the play list was reduced to a plain
// file name, and it is added because a player nobody can find is worse than no
// player. It changes nothing about what plays.
sbArgs.Append("--force-window=immediate ");

// THE PLAY LIST AS A PLAIN ARGUMENT, which is how a person would type it:
//
//   mpv.exe "C:\...\temp.m3u"
//
// It used to be handed over as --playlist=<file>, and that is where this went
// wrong. mpv opens a play list perfectly well when it is simply named -- its
// own manual says so, "You can play playlists directly, without this option" --
// and --playlist applies security rules of its own that a list of web addresses
// can fall foul of. Typing the plain form at the Run box played the same file
// that FileDir could not, which settled it.
//
// Nothing else is passed. Every option is one more thing that can refuse the
// list, and the default experience is the whole one.
sbArgs.Append(Homer.Util.stringQuote(sPlayList));
Homer.Log.info("Playing " + sPlayList + " with " + sMpv);
Homer.Log.info("  Arguments: " + sbArgs.ToString());
try {
System.Diagnostics.ProcessStartInfo info = new System.Diagnostics.ProcessStartInfo();
if (Homer.Media.needsShell(sMpv)) {
// A .cmd or .bat wrapper cannot be started directly, so it goes through the
// command interpreter. A real player is preferred over a wrapper wherever
// both exist, because a wrapper that does not forward its arguments
// swallows the play list without a word -- which is exactly what happened.
info.FileName = "cmd.exe";
info.Arguments = "/c " + Homer.Util.stringQuote(sMpv) + " " + sbArgs.ToString();
info.CreateNoWindow = true;
}
else {
info.FileName = sMpv;
info.Arguments = sbArgs.ToString();
}
info.UseShellExecute = false;
info.WorkingDirectory = Path.GetDirectoryName(sPlayList);
System.Diagnostics.Process process = System.Diagnostics.Process.Start(info);
// A player that stops within a second or two has not played anything: mpv
// refusing a list exits at once. Rather than say "Playing" and leave a person
// waiting for sound that is not coming, the exit is noticed and said.
if (process != null && process.WaitForExit(2000)) {
Homer.Log.info("The player exited immediately, code " + process.ExitCode + ".");
App.say("The player closed straight away. Nothing played.", true);
Homer.LbcAsk.show("mpv started and closed again without playing.\r\n\r\n"
+ "This is what it was given:\r\n\r\n"
+ sMpv + "\r\n" + sbArgs.ToString() + "\r\n\r\n"
+ "The play list is still at " + sPlayList + ", so the same line can be tried by hand.", sTitle);
return;
}
App.say("Playing. Press q in the player window to stop.", true);
}
catch (Exception ex) {
Homer.LbcAsk.show("mpv could not be started.\r\n\r\n" + ex.Message + "\r\n\r\nIt was found at " + sMpv, sTitle);
}
} // playMedia_Helper method

void MenuMiscNetworkConnections_Click(object sender, EventArgs e) {
string sTitle = "Network Connections";
string[] aButtons = new string[] {"&Connect", "&Disconnect", "&Restore"};
string sResult = Homer.LbcAsk.buttonDialog(sTitle, "", aButtons, 0);

NetworkDrive oNetDrive  = new NetworkDrive();
switch (sResult) {
case "&Connect" :
oNetDrive.ShowConnectDialog(null);
break;
case "&Disconnect" :
oNetDrive.ShowDisconnectDialog(null);
break;
case "&Restore" :
oNetDrive.RestoreDrives();
break;
}
oNetDrive = null;
} // menuNetworkConnections_Click method

void menuMiscVolumeFormat_Click(object sender, EventArgs e) {
string sName = "";
string sNameList = "";
//string[] aNames = Environment.GetLogicalDrives();
DriveInfo[] allDrives = DriveInfo.GetDrives();
//foreach (string s in aNames) {
foreach (DriveInfo d in allDrives){
sName = d.Name.Substring(0, 1);
sName += "\t" + d.DriveType;
if (d.IsReady && d.VolumeLabel != "") sName += "\t" + d.VolumeLabel;
sNameList += sName + "\n";
}
string[] aNames = sNameList.Trim().Split('\n');
sName = Homer.LbcAsk.listDialog("Pick", "", aNames, true, 0);
if (sName.Length == 0) return;
string sDir = sName.Substring(0, 1) + ":";
Homer.Util.formatDrive(App.frame.Handle, sDir);
} // menuMiscVolumeFormat_Click method

void MenuMiscWindowsControlPanel_Click(object sender, EventArgs e) {
string sName = "Control.exe";
string sFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), sName);
if (!File.Exists(sFile)) sFile = Homer.Util.findOnPath(sName);
if (!File.Exists(sFile)) sFile = sName;
//Process.Start(sFile);
Homer.Util.run(sFile);
} // menuWindowsControlPanel_Click method

void MenuMiscIterateProcesses_Click(object sender, EventArgs e) {
int iPid;
string s, sTitle, sButton;
string[] aItems;
object[] aPids, aResult;
Process[] aProcesses;
Process process = null;

string[] aButtons = {"&Activate", "&Terminate"};
int iIndex = 0;
bool bLoop = true;
while (bLoop) {
aProcesses = Process.GetProcesses();
aItems = new string[aProcesses.Length];
aPids = new object[aProcesses.Length];
for (int i = 0; i < aProcesses.Length; i++) {
aItems[i] = aProcesses[i].ProcessName;
s = aProcesses[i].MainWindowTitle;
if (!Homer.Util.stringEquiv(aItems[i], s)) aItems[i] += "\t" + s;
if (!aProcesses[i].Responding) aItems[i] += "\t" + "Not Responding";
}
Array.Sort(aItems, aProcesses);

for (int i = 0; i < aProcesses.Length; i++) aPids[i] = aProcesses[i].Id;

if (iIndex >= aItems.Length) iIndex = 0;
sTitle = "Iterate Processes";
aResult = Homer.LbcAsk.listButtonDialog(sTitle, aPids, aItems, aButtons, true, iIndex);
if (aResult.Length == 0) return;

iPid = (int) aResult[0];
iIndex = Array.IndexOf(aPids, iPid);
s = aItems[iIndex].Split('\t')[0];
sButton = (string) aResult[1];

try {
process = Process.GetProcessById(iPid);
}
catch {
process = null;
}

switch (sButton) {
case "&Activate" :
if (process == null) Homer.LbcAsk.show("Can no longer find " + s + "process", "Alert");
else {
Microsoft.VisualBasic.Interaction.AppActivate(iPid);
bLoop = false;
}
break;
case "&Terminate" :
if (process == null) break;
process.CloseMainWindow();
System.Threading.Thread.Sleep(500);
try {
process = Process.GetProcessById(iPid);
if (Homer.LbcAsk.confirmDialog("Confirm", s + " did not close by request.  Try to force it?", "Y") == "Y") process.Kill();
System.Threading.Thread.Sleep(500);
 break;
}
catch {
}
break;
default :
bLoop = false;
break;
}
}
process.Dispose();
process = null;
} // menuIterateProcesses_Click method

void MenuMiscInquireDifferences_Click(object sender, EventArgs e) {
String sDivider = "\n----------\n\f\n";
string sEndOfDocument = "\n----------\nEnd of Document\n";

string sSourceDir = Directory.GetCurrentDirectory();
string sTargetDir = App.sGoToText;
if (sTargetDir == null || sTargetDir.Length == 0) sTargetDir = App.sOpenText;
sTargetDir = Homer.LbcAsk.directoryDialog("Target Folder", "Folder", sTargetDir).Trim();
if (sTargetDir.Length == 0) return;

string[] aSourceDirs, aSourceFiles;
string[] aSourcePaths = list_Helper(out aSourceDirs, out aSourceFiles, 0);
string[] aTargetFiles = Directory.GetFiles(sTargetDir);

List<string[]> lCommon = new List<string[]>();
List<string[]> lMissing = new List<string[]>();
List<string[]> lAdditional = new List<string[]>();

foreach (string sSourceFile in aSourceFiles) {
string sName = Path.GetFileName(sSourceFile);
string sTargetFile = Path.Combine(sTargetDir, sName);
if (File.Exists(sTargetFile)) {
FileInfo fiSource = new FileInfo(sSourceFile);
long iSourceSize = fiSource.Length;
DateTime dSourceDate = Directory.GetLastWriteTime(sSourceFile);
FileInfo fiTarget = new FileInfo(sTargetFile);
long iTargetSize = fiTarget.Length;
DateTime dTargetDate = Directory.GetLastWriteTime(sTargetFile);

string sCompare = compare_Helper(dSourceDate, iSourceSize, dTargetDate, iTargetSize);
lCommon.Add(new string[] {sName, sCompare});
}
else lMissing.Add(new string[] {sName, ""});
}

foreach (string sTargetFile in aTargetFiles) {
string sName = Path.GetFileName(sTargetFile);
string sSourceFile = Path.Combine(sSourceDir, sName);
if (!File.Exists(sSourceFile)) lAdditional.Add(new string[] {sName, ""});
}

string sContents = "Folder Comparison" + "\n";
sContents += "Source: " + sSourceDir + "\n";
sContents += "Target: " + sTargetDir + "\n\n";
sContents += "Contents" + "\n\n";

string sTopic = "Common Target Files";
sContents += sTopic + "\n";
string sBody = sTopic + "\n\n";

foreach (string[] a in lCommon) {
string sName = a[0];
string sCompare = a[1];
sBody += sCompare + " " + sName + "\n";
}
sBody += sDivider;

sTopic = "Missing Target Files";
sContents += sTopic +"\n";
sBody += sTopic + "\n\n";
foreach (string[] a in lMissing) {
string sName = a[0];
string sCompare = a[1];
sBody += sName + "\n";
}
sBody += sDivider;

sTopic = "Additional Target Files";
sContents += sTopic +"\n";
sBody += sTopic + "\n\n";
foreach (string[] a in lAdditional) {
string sName = a[0];
string sCompare = a[1];
sBody += sName + "\n";
}
sBody += sEndOfDocument;

sBody = sContents + sDivider + sBody;
string sReportFile = Path.Combine(sSourceDir, "Report.txt");
sReportFile = Homer.Util.getUniqueName(sReportFile);
string sFilter = "Text files (*.txt)|*.txt";
sReportFile = Homer.LbcAsk.saveFileDialog("", sReportFile, sFilter, 0, true);
if (sReportFile.Length == 0) return;

Homer.Util.string2File(sBody, sReportFile);

if (File.Exists(sReportFile)) {
App.say("Done.");
refresh_Helper(sReportFile);
goTo_Helper(sReportFile);
}
else App.say("Error.");
} // menuInquireDifferences_Click method

void menuWindowArrangeIcons_Click(object sender, EventArgs e) {
this.LayoutMdi(MdiLayout.ArrangeIcons);
} // menuWindowArrangeIcons_Click method

void menuWindowCascade_Click(object sender, EventArgs e) {
this.LayoutMdi(MdiLayout.Cascade);
} // menuWindowCascade_Click method

void menuWindowTileHorizontal_Click(object sender, EventArgs e) {
this.LayoutMdi(MdiLayout.TileHorizontal);
} // menuWindowTileHorizontal_Click method

void menuWindowTileVertical_Click(object sender, EventArgs e) {
this.LayoutMdi(MdiLayout.TileVertical);
} // menuWindowTileVertical_Click method

void menuWindowDrive_Click(object sender, EventArgs e) {
HomerToolStripMenuItem menuItem = (HomerToolStripMenuItem) sender;
string sText = menuItem.Text.Replace("&", "").Trim();
string sDrive = sText.Substring(sText.Length - 1, 1);
App.say("Drive " + sDrive);
DriveInfo drive = new DriveInfo(sDrive);
if (!drive.IsReady) {
App.say("Drive not ready.");
return;
}

App.SetDrive(sDrive);
string sDir = Directory.GetCurrentDirectory();
activate_Helper(sDir);
} // menuWindowDrive_Click method

void MenuHelpAbout_Click(object sender, EventArgs e) {
// The version comes from BuildVersion, generated by Build.cmd from
// version.txt, so the About box, the installer, and the release tag can never
// disagree.  It used to be typed here, and said "5.0 beta" and the wrong
// licence for fourteen releases.  The date is the build date of this assembly.
string sText = "FileDir " + BuildVersion.Version + "\n";
sText += File.GetLastWriteTime(Assembly.GetExecutingAssembly().Location).ToString("d MMMM yyyy") + "\n\n";
sText += "Copyright 2006 - 2026 by Jamal Mazrui\nMIT License\n\n";
sText += ".NET Framework " + RuntimeEnvironment.GetSystemVersion() + "\n\n";
sText += App.getPortableExecutableKind();
Homer.LbcMessage.show(sText, "About");
} // menuHelpAbout_Click method

void MenuHelpDocumentation_Click(object sender, EventArgs e) {
string sFile = Path.Combine(App.sShippedHelp, "FileDir.htm");
Process.Start(sFile);
} // menuHelpDocumentation_Click method

void MenuHelpChangeHistory_Click(object sender, EventArgs e) {
Homer.SuiteCommands.openHistory();
} // menuHelpChangeHistory_Click method

void MenuHelpKeyDescriber_Click(object sender, EventArgs e) {
if (App.bKeyDescriber) {
App.say("No Key Describer");
App.bKeyDescriber = false;
}
else {
App.say("Key Describer On");
App.bKeyDescriber = true;
}
} // menuHelpKeyDescriber_Click method

void MenuHelpHotKeys_Click(object sender, EventArgs e) {
// THE LIVE LIST, AS IN EVERY HOMER APP (7 November 2026): this opened the Hotkeys document, the same as the
// Hotkeys command; it now shows every command, key and summary in a window, as DbDo's and EdSharp's do.
Homer.HelpDialog.show(this, "Hotkey Summary", Homer.KeyMap.hotkeySummary());
} // menuHelpHotKeys_Click method

// What This Does (Shift+F1): the focused control's one-sentence hint, from Hints.inix or its own description.
void menuHelpWhatThisDoes_Click(object sender, EventArgs e) {
Homer.Say.sayForced(Homer.LbcHints.sentenceForFocused(this));
} // menuHelpWhatThisDoes_Click method

// Where Am I (Alt+Shift+Slash): the folder, then the item's place in it, each as its own utterance.
void menuHelpWhereAmI_Click(object sender, EventArgs e) {
FolderWindow mdiChild = (FolderWindow) ActiveMdiChild;
if (mdiChild == null) { Homer.SuiteCommands.whereAmI(this, new string[] { "No folder window is open." }); return; }
int iCount = mdiChild.bs.Count;
string sPlace = "No items";
if (iCount > 0) sPlace = String.Format("{0} of {1}, {2} percent through", mdiChild.bs.Position + 1, iCount, Math.Round(100.0 * (mdiChild.bs.Position + 1) / iCount, 1));
// Control+Slash (9 November 2026): everything at once; twice, the same in a window with every command and key.
Homer.SuiteCommands.whereAmI(this, new string[] { mdiChild.Text, sPlace });
} // menuHelpWhereAmI_Click method


// THE KIT'S ALTERNATE MENU (9 November 2026): the same dialog in every Homer app -- the list alone, the suite's
// search keys, and Menu, Name and Key order buttons. FileDir supplies each command's sentence, and a chosen command
// is run, or described when the Key Describer is on, as its menu item would be.
void MenuHelpAlternateMenu_Click(object sender, EventArgs e) {
List<Homer.AlternateEntry> lEntries = Homer.SuiteCommands.alternateEntries(menuMain, delegate(ToolStripMenuItem mi) {
HomerToolStripMenuItem hmi = mi as HomerToolStripMenuItem;
return hmi == null ? "" : hmi.getKeySummary()[2].Trim();
}, menuHelpAlternateMenu);
Homer.AlternateEntry oChosen = Homer.SuiteCommands.showAlternateMenu(this, lEntries);
if (oChosen == null) return;
HomerToolStripMenuItem miChosen = oChosen.oItem as HomerToolStripMenuItem;
if (miChosen != null) miChosen.clickOrDescribe();
else Homer.SuiteCommands.runAlternateEntry(oChosen);
} // menuHelpAlternateMenu_Click method

void MenuHelpCopyLog_Click(object sender, EventArgs e) {
Homer.SuiteCommands.copyLog();
} // MenuHelpCopyLog_Click method

void menuHelpElevateVersion_Click(object sender, EventArgs e) {
// Check GitHub Releases for a newer FileDir, then download and run its
// installer. This replaces the old AppStamp.ini / Url2File mechanism with the
// GitHub Releases approach used by the sibling DbDo and EdSharp projects. All
// network work goes through Homer.Web (User-Agent + modern TLS). FileDir is not
// closed here: the Inno Setup installer detects the running copy and offers to
// close it before proceeding. The asset name must match the installer's
// OutputBaseFilename exactly (GitHub download URLs are case-sensitive).
string sOwnerRepo = "JamalMazrui/FileDir";
string sReleasesUrl = "https://github.com/" + sOwnerRepo + "/releases/latest";
string sName = "FileDir_setup.exe";
App.say("Checking for updates");
string sTag = App.fetchLatestReleaseTag(sOwnerRepo);
if (sTag.Length == 0) {
Homer.LbcAsk.show("Could not check for updates right now.\nPlease check your internet connection and try again.\nYou can also download the latest installer from\n" + sReleasesUrl, "Elevate Version");
return;
}
string sLocal = App.VersionString;
string sLatest = sTag.TrimStart('v', 'V').Trim();
int iCompare = App.compareVersions(sLatest, sLocal);
string sDefault = "N";
string sMsg;
if (iCompare > 0) {
sMsg = "A newer FileDir is available.\nInstalled: " + sLocal + "\nAvailable: " + sLatest + "\n\nDownload and run the new installer now?";
sDefault = "Y";
}
else if (iCompare == 0) sMsg = "FileDir is up to date (version " + sLocal + ").\nLatest release: " + sLatest + "\n\nReinstall the latest release anyway?";
else sMsg = "FileDir is running a newer version (" + sLocal + ") than the latest public release (" + sLatest + ").\n\nReinstall the public release anyway?";
if (Homer.LbcAsk.confirmDialog("Elevate Version", sMsg, sDefault) != "Y") return;
App.say("Downloading installer");
string sUrl = sReleasesUrl + "/download/" + sName;
string sFile = Homer.Web.download(sUrl, Path.GetTempPath(), sName);
if (sFile.Length == 0) {
Homer.LbcAsk.show("The download did not complete.\nYou can download the installer manually from\n" + sReleasesUrl, "Elevate Version");
return;
}
App.say("Starting installer");
try {
ProcessStartInfo processStartInfo = new ProcessStartInfo();
processStartInfo.FileName = sFile;
processStartInfo.UseShellExecute = true;
Process.Start(processStartInfo);
}
catch (Exception ex) {
Homer.LbcAsk.show("The installer downloaded but could not be started.\n" + ex.Message + "\n\nThe file is here:\n" + sFile, "Elevate Version");
}
} // menuHelpElevateVersion_Click method

void OldMenuHelpContextMenu_Click(object sender, EventArgs e) {
FolderWindow mdiChild = App.frame.getActiveChild();
if (mdiChild == null) return;

string sPath = Path_Helper();
if (!File.Exists(sPath)) {
//App.say("The current item is not a file.");
return;
}

App.say("Context Menu");
Process process = new Process();
process.StartInfo.FileName = sPath;
string[] aVerbs = process.StartInfo.Verbs;
Array.Resize(ref aVerbs, aVerbs.Length + 1);
aVerbs[aVerbs.Length - 1] = "OpenWith";
//Array.Resize(ref aVerbs, aVerbs.Length + 1);
//aVerbs[aVerbs.Length - 1] = "Properties";
if (aVerbs.Length == 0) {
App.say("No actions available for this file type.");
return;
}

string sChoice = Homer.LbcAsk.listDialog("Pick", "", aVerbs, true, 0, Homer.LbcHints.verbHint);
if (sChoice == "") return;
process.StartInfo.Verb = sChoice;
if (mdiChild.InZip) {
App.say("With temp file");
string sZip = mdiChild.Text;
string sDir = Path.GetTempFileName();
App.lsTempFile.Add(sDir);
sDir = Path.GetDirectoryName(sDir);
string sTarget = zipEntry2Dir(sZip, sPath, sDir);
App.lsTempFile.Add(sTarget);
process.StartInfo.FileName = sTarget;
sPath = sTarget;
}
//if (sChoice == "OpenWith") Lbc.OpenWith(sPath);
Clipboard.SetText(sChoice);
if (sChoice.Replace("&", "").StartsWith("Open With")) Homer.Util.run("rundll32.exe shell32.dll,OpenAs_RunDLL " + sPath + "");
//else if (sChoice == "Properties") Homer.Util.properties(sPath);
else process.Start();
//}
} // menuHelpContextMenu_Click method

protected override bool ProcessCmdKey(ref Message msg, Keys keyData) {
return App.frame.processCmdKey_Helper(ref msg, keyData);
} // ProcessCmdKey method

public bool processCmdKey_Helper(ref Message msg, Keys keyData) {
// THE HOMER KEY ROUTER (19 October 2026). FileDir's keys were a switch of
// about two hundred cases, each clicking a menu item, beside a second place
// that named the same keys for the menus. The cases that only click an item
// are now one table, declareKeys below, declared to the kit's KeyMap, and every
// key goes to Homer.KeyMap.route, the one router of every Homer app: it keeps typing
// keys for a text box, keeps letters for the list's first-letter movement, says
// why a command cannot run, and counts a quick second press. What stays here
// are the keys whose meaning depends on the item under the cursor or on a
// setting, which a table cannot hold.
declareKeys();
// DESCRIBED, NOT DONE (7 November 2026, both audits): Enter, Shift+Enter and Comma ran item_Helper and
// parentFolder_Helper directly, so in the Key Describer they opened an item or changed folder. They now
// describe the menu command they stand for, as the other keys of this switch already do.
if (App.bKeyDescriber) {
if (keyData == Keys.Enter) { menuFileOpenItem.clickOrDescribe(); return true; }
if (keyData == (Keys.Shift | Keys.Enter)) { menuFileGoToItem.clickOrDescribe(); return true; }
if (keyData == Keys.Oemcomma) { menuFileGoToParentFolder.clickOrDescribe(); return true; }
}
switch (keyData) {
case Keys.Enter :
case Keys.Shift | Keys.Enter :
//if (File.Exists(Path_Helper()) || (App.Recycle && (keyData == Keys.Enter)) || (!App.Recycle && (keyData == (Keys.Shift | Keys.Enter)))) App.frame.menuFileOpenItem.clickOrDescribe();
// if (testZip(Path_Helper()) && (keyData == (Keys.Enter | Keys.Shift))) App.frame.menuFileGoToItem.clickOrDescribe();
bool bZip = testZip(Path_Helper());
if (bZip && (keyData == (Keys.Enter | Keys.Shift))) item_Helper("Run", false, bZip);
// else if (((char) Field_Helper("Type") == ' ') || (App.Recycle && (keyData == Keys.Enter)) || (!App.Recycle && (keyData == (Keys.Shift | Keys.Enter)))) App.frame.menuFileOpenItem.clickOrDescribe();
else if (((char) Field_Helper("Type") == ' ') || (App.Recycle && (keyData == Keys.Enter)) || (!App.Recycle && (keyData == (Keys.Shift | Keys.Enter)))) item_Helper("Open", false, bZip);
//if (((char) Field_Helper("Type") == ' ' && !testZip(Path_Helper())) || (App.Recycle && (keyData == Keys.Enter)) || (!App.Recycle && (keyData == (Keys.Shift | Keys.Enter)))) App.frame.menuFileOpenItem.clickOrDescribe();
// else App.frame.menuFileGoToItem.clickOrDescribe();
else item_Helper("Go to", true, bZip);
return true;
case Keys.Back :
case Keys.Shift | Keys.Back :
if ((App.Recycle && (keyData == Keys.Back)) || (!App.Recycle && (keyData == (Keys.Shift | Keys.Back)))) App.frame.menuFileOpenParentFolder.clickOrDescribe();
else App.frame.menuFileGoToParentFolder.clickOrDescribe();
return true;
case Keys.Oemcomma :
parentFolder_Helper("Come up level", true);
return true;
case Keys.OemBackslash :
case Keys.Shift | Keys.OemBackslash :
case Keys.OemPipe :
case Keys.Shift | Keys.OemPipe :
if ((App.Recycle && (keyData == Keys.OemBackslash)) || (!App.Recycle && (keyData == (Keys.Shift | Keys.OemBackslash)))) App.frame.menuFileOpenRootFolder.clickOrDescribe();
else if ((App.Recycle && (keyData == Keys.OemPipe)) || (!App.Recycle && (keyData == (Keys.Shift | Keys.OemPipe)))) App.frame.menuFileOpenRootFolder.clickOrDescribe();
else App.frame.menuFileGoToRootFolder.clickOrDescribe();
return true;
}
if (Homer.KeyMap.route(this, ref msg, keyData)) return true;
return base.ProcessCmdKey (ref msg, keyData);
} // processCmdKey_Helper method

// declareKeys: FileDir's key table, generated on 19 October 2026 from the
// switch it replaces, so no key was lost -- each menu item with every key that
// clicked it. Zip and Zip then Delete take Control+Z and Control+Shift+Z, as
// recorded below. Run once, at the first key.
private bool bKeysDeclared = false;
public bool declareKeys() {
if (bKeysDeclared) return true;
bKeysDeclared = true;
// FORMER NAMES (15 November 2026, the keyboard audit's A11): each command renamed that day stays findable by its old
// name; the Alternate Menu ends its line with "Formerly <name>.", through the kit's KeyMap.
Homer.KeyMap.addFormerName("Append File Contents", "Append to Clipboard");
Homer.KeyMap.addFormerName("Say Unarchive Test", "Unarchive Test");
Homer.KeyMap.addFormerName("Export Type", "Output Type");
Homer.KeyMap.addFormerName("Mail File", "Mail Body");
// TWO WORDS AT LEAST (3 December 2026): a command's name says what it does, as Homer's menu rules ask; each old name
// still finds its command in the Alternate Menu.
Homer.KeyMap.addFormerName("Mark Item", "Mark");
Homer.KeyMap.addFormerName("Unmark Item", "Unmark");
Homer.KeyMap.addFormerName("Hide Items", "Hide");
Homer.KeyMap.addFormerName("Show Items", "Show");
Homer.KeyMap.addFormerName("Make Read Only", "ReadOnly");
Homer.KeyMap.addFormerName("Make Writable", "ReadWrite");
Homer.KeyMap.addFormerName("Make System", "System");
Homer.KeyMap.addFormerName("Make Ordinary", "General");
Homer.KeyMap.addFormerName("Mail File", "Mail");
Homer.KeyMap.addFormerName("Zip Files", "Zip");
Homer.KeyMap.addFormerName("Unarchive Files", "Unarchive");
Homer.KeyMap.addFormerName("Cascade Windows", "Cascade");
Homer.KeyMap.addFormerName("Forward Jump", "Jump");
Homer.KeyMap.addFormerName("Forward Keywords", "Keywords");
Homer.KeyMap.addFormerName("First Marked", "Beginning Marked");
Homer.KeyMap.addFormerName("Last Marked", "End Marked");
Homer.KeyMap.addFormerName("Mark to First", "Mark to Top");
Homer.KeyMap.addFormerName("Mark to Last", "Mark to Bottom");
Homer.KeyMap.addFormerName("Unmark to First", "Unmark to Top");
Homer.KeyMap.addFormerName("Unmark to Last", "Unmark to Bottom");
Homer.KeyMap.addFormerName("Name to Clipboard", "Copy Name");
Homer.KeyMap.addFormerName("Filter Items", "Set Filter");
Homer.KeyMap.addFormerName("New Copy", "New Item Copy");
Homer.KeyMap.addFormerName("Play Media", "Homer Player");
Homer.KeyMap.addFormerName("Copy", "Path to Clipboard");
Homer.KeyMap.addFormerName("Mail File", "Mail Attachment");
Homer.KeyMap.addFormerName("Say Character Encoding", "Character Encoding");
Homer.KeyMap.addFormerName("Read Lean", "List");
Homer.KeyMap.addFormerName("Read Lean", "Say List");
Homer.KeyMap.addFormerName("Say List Files", "List Files");
Homer.KeyMap.addFormerName("Read Lean Marked", "List Marked");
Homer.KeyMap.addFormerName("Read Lean Marked", "Say List Marked");
Homer.KeyMap.addFormerName("Say Timer", "Say Status");
Homer.KeyMap.addFormerName("Say Yield", "Yield");
Homer.KeyMap.addFormerName("Say Yield Files", "Yield Files");
Homer.KeyMap.addFormerName("Say Yield Marked", "Yield Marked");
Homer.KeyMap.addFormerName("Say Yield in Operating System", "Yield in Operating System");
Homer.KeyMap.addFormerName("Say Yield on Drive", "Yield on Drive");
Homer.KeyMap.addFormerName("Show Type Extended", "Type Extended");
Homer.KeyMap.addFormerName("Timer Toggle", "Start Timer");
// ECHO BY THE SUITE'S RULE (19 October 2026). The handlers no longer say their own names --
// 69 of them did, some with names since changed ("Tag and next") -- so the router says a
// command's name if and only if nothing else would tell you it is under way: help\CommandEcho.md.
// The Query commands keep their labels, which introduce the answer that follows.
Homer.KeyMap.bEchoCommands = true;
declareKey("menuFileProperties", menuFileProperties, Keys.Alt | Keys.Enter);
declareKey("menuEditToggleTag", menuEditToggleTag, Keys.Space, Keys.Control | Keys.Space);
declareKey("menuQuerySelected", menuQuerySelected, Keys.Shift | Keys.Space);
// SHIFT+LETTER SAYS, NEVER ACTS (16 and 17 November 2026): the Shift layer is for saying, as in DbDo.
// Mark and Next keeps Shift+DownArrow; Unmark and Next keeps Control+Shift+DownArrow, as in DbDo; Next and Previous Marked
// keep Control+DownArrow and UpArrow; Beginning and End Marked keep Control+Shift+Home and End. Initial Change and
// Extension Change are on the Navigate menu without a key, as DbDo's Jump to Next Initial is. Stamp, Hide, Show, System,
// General and Short Path to Clipboard are on the Edit menu without a key: rare work now, and actions on the Shift layer.
// > AND < ARE BACK (24 November 2026, Jamal: "an efficiency gain from the home row of the keyboard"): > (Shift+Period)
// marks and goes to the next item, < (Shift+Comma) unmarks and goes to the next, as in DbDo. They were dropped on 17
// November under "Shift+letter says, never acts", but that rule is about letters; > and < are punctuation, and neither
// can begin a Windows file name, so the list's type-ahead never wants them.
declareKey("menuEditTagAndNext", menuEditTagAndNext, Keys.Shift | Keys.Down, Keys.Shift | Keys.OemPeriod);
declareKey("menuEditUntagAndNext", menuEditUntagAndNext, Keys.Control | Keys.Shift | Keys.Down, Keys.Shift | Keys.Oemcomma);
declareKey("menuEditTagAndPrevious", menuEditTagAndPrevious, Keys.Shift | Keys.Up);
declareKey("menuEditUntagAndPrevious", menuEditUntagAndPrevious, Keys.Control | Keys.Shift | Keys.Up);
declareKey("menuEditTagToBottom", menuEditTagToBottom, Keys.Control | Keys.Shift | Keys.End, Keys.Shift | Keys.End);
declareKey("menuEditUntagToBottom", menuEditUntagToBottom, Keys.Alt | Keys.Control | Keys.Shift | Keys.End, Keys.Alt | Keys.Shift | Keys.End);
declareKey("menuEditTagToTop", menuEditTagToTop, Keys.Control | Keys.Shift | Keys.Home, Keys.Shift | Keys.Home);
declareKey("menuEditUntagToTop", menuEditUntagToTop, Keys.Alt | Keys.Control | Keys.Shift | Keys.Home, Keys.Alt | Keys.Shift | Keys.Home);
declareKey("menuEditTagAllFiles", menuEditTagAllFiles, Keys.Alt | Keys.OemPeriod);
declareKey("menuEditTagDuplicateFiles", menuEditTagDuplicateFiles, Keys.Alt | Keys.Shift | Keys.OemPeriod);
declareKey("menuEditTagSimilarFiles", menuEditTagSimilarFiles, Keys.Alt | Keys.Shift | Keys.Oemcomma);
declareKey("menuEditReorderNames", menuEditReorderNames, Keys.Control | Keys.F2);
declareKey("menuEditFindDuplicates", menuEditFindDuplicates, Keys.Alt | Keys.Shift | Keys.J);
declareKey("menuEditTagWithRegularExpression", menuEditTagWithRegularExpression, Keys.Control | Keys.Shift | Keys.OemPeriod);
declareKey("menuEditUntagAllButCurrent", menuEditUntagAllButCurrent, Keys.Alt | Keys.Oemcomma);
declareKey("menuEditTag", menuEditTag, Keys.OemSemicolon);
// MAIN KEYS FIRST (15 November 2026, the keyboard audit's A13): the first key is the one Hotkeys and the describer name, and
// a keypad key (Clear is keypad 5 with Num Lock off) is not on every keyboard, so it follows as an alias.
declareKey("menuEditUntag", menuEditUntag, Keys.OemQuestion, Keys.Alt | Keys.Shift | Keys.Clear);
declareKey("menuEditDeleteTagged", menuEditDeleteTagged, Keys.Delete);
declareKey("menuEditDeleteTaggedWithoutRecycle", menuEditDeleteTaggedWithoutRecycle, Keys.Shift | Keys.Delete);
declareKey("menuMiscAlphaOrder", menuMiscAlphaOrder, Keys.Alt | Keys.A);
declareKey("menuMiscReverseAlphaOrder", menuMiscReverseAlphaOrder, Keys.Alt | Keys.Shift | Keys.A);
declareKey("menuMiscAppendTagged", menuMiscAppendTagged, Keys.Alt | Keys.Shift | Keys.C);
declareKey("menuMiscConvertEncodingTagged", menuMiscConvertEncodingTagged, Keys.Control | Keys.D2);
declareKey("menuEditTagAll", menuEditTagAll, Keys.Control | Keys.A);
declareKey("menuEditUntagAll", menuEditUntagAll, Keys.Control | Keys.Shift | Keys.A);
declareKey("menuEditCopyToClipboardTagged", menuEditCopyToClipboardTagged, Keys.Control | Keys.C);
declareKey("menuEditCopyAppendToClipboardTagged", menuEditCopyAppendToClipboardTagged, Keys.Alt | Keys.C);
declareKey("menuEditCopyNameTagged", menuEditCopyNameTagged, Keys.Alt | Keys.Shift | Keys.N);
declareKey("menuMiscConfigurationOptions", menuMiscConfigurationOptions, Keys.Alt | Keys.Shift | Keys.E);
declareKey("menuEditStartTagOrUntag", menuEditStartTagOrUntag, Keys.F8);
declareKey("menuEditCompleteTag", menuEditCompleteTag, Keys.Shift | Keys.F8);
declareKey("menuEditCompleteUntag", menuEditCompleteUntag, Keys.Alt | Keys.Shift | Keys.F8);
declareKey("menuEditCopyTagged", menuEditCopyTagged, Keys.Control | Keys.Shift | Keys.C);
declareKey("menuMiscOpenRecycleBin", menuMiscOpenRecycleBin, Keys.Control | Keys.B);
declareKey("menuNavigateBeginningFile", menuNavigateBeginningFile, Keys.Alt | Keys.B, Keys.Alt | Keys.Home);
declareKey("menuNavigateBeginningTagged", menuNavigateBeginningTagged, Keys.Control | Keys.PageUp);
declareKey("menuNavigateEndTagged", menuNavigateEndTagged, Keys.Control | Keys.PageDown);
declareKey("menuMiscEnvironmentVariables", menuMiscEnvironmentVariables, Keys.Control | Keys.E);
declareKey("menuMiscEvaluate", menuMiscEvaluate, Keys.Control | Keys.Oemplus);
declareKey("menuEditExportClipboardToFile", menuEditExportClipboardToFile, Keys.Control | Keys.OemQuotes);
declareKey("menuEditAppendClipboard", menuEditAppendClipboard, Keys.Control | Keys.Shift | Keys.OemQuotes);
declareKey("menuHelpPlayTutorials", menuHelpPlayTutorials, Keys.Alt | Keys.F12);
declareKey("menuHelpReadMe", menuHelpReadMe, Keys.Alt | Keys.Shift | Keys.F1);
declareKey("menuNavigateNextTagged", menuNavigateNextTagged, Keys.Control | Keys.Down);
declareKey("menuFileRefreshFolder", menuFileRefreshFolder, Keys.OemPeriod, Keys.F5);
declareKey("menuMiscMailAttachTagged", menuMiscMailAttachTagged, Keys.Control | Keys.M);
declareKey("menuFileNewFolder", menuFileNewFolder, Keys.Control | Keys.N);
declareKey("menuFileNewItemCopy", menuFileNewItemCopy, Keys.Control | Keys.Shift | Keys.N);
declareKey("menuMiscNetworkConnections", menuMiscNetworkConnections);
// EXPORT IS CONTROL+SHIFT+X IN THE SUITE (17 November 2026), beside Control+Shift+I for Import in DbDo.
declareKey("menuMiscOutputTagged", menuMiscOutputTagged, Keys.Control | Keys.Shift | Keys.X);
declareKey("menuNavigatePreviousTagged", menuNavigatePreviousTagged, Keys.Control | Keys.Up);
declareKey("menuQueryDate", menuQueryDate, Keys.Shift | Keys.D);
declareKey("menuEditDeleteFileNow", menuEditDeleteFileNow, Keys.Control | Keys.D);
declareKey("menuEditDeleteFileNowWithoutRecycle", menuEditDeleteFileNowWithoutRecycle, Keys.Control | Keys.Shift | Keys.D);
declareKey("menuMiscDateOrder", menuMiscDateOrder, Keys.Alt | Keys.D);
declareKey("menuMiscReverseDateOrder", menuMiscReverseDateOrder, Keys.Alt | Keys.Shift | Keys.D);
declareKey("menuNavigateSetFilter", menuNavigateSetFilter, Keys.Control | Keys.F);
declareKey("menuNavigateClearFilter", menuNavigateClearFilter, Keys.Control | Keys.Shift | Keys.F);
declareKey("menuFileFind", menuFileFind, Keys.Alt | Keys.Shift | Keys.F);
declareKey("menuFileGoToFolder", menuFileGoToFolder, Keys.Control | Keys.G);
declareKey("menuFileGoToSpecialFolder", menuFileGoToSpecialFolder, Keys.Control |Keys.Shift | Keys.G);
declareKey("menuFileGoToDrive", menuFileGoToDrive, Keys.Alt | Keys.G);
declareKey("menuFileGoToVirtualFolder", menuFileGoToVirtualFolder, Keys.Alt |Keys.Shift | Keys.G);
declareKey("menuEditInvertTagged", menuEditInvertTagged, Keys.Control | Keys.I);
declareKey("menuEditRenameToTitle", menuEditRenameToTitle, Keys.Control | Keys.Shift | Keys.I);
declareKey("menuMiscExtractTagged", menuMiscExtractTagged, Keys.Control | Keys.Shift | Keys.E);
declareKey("menuMiscIterateProcesses", menuMiscIterateProcesses, Keys.Alt | Keys.I);
declareKey("menuMiscInquireDifferences", menuMiscInquireDifferences, Keys.Alt | Keys.Shift | Keys.I);
declareKey("menuNavigateJump", menuNavigateJump, Keys.Control | Keys.J);
declareKey("menuNavigateReverseJump", menuNavigateReverseJump, Keys.Control | Keys.Shift | Keys.J);
declareKey("menuNavigateKeywordsBack", menuNavigateKeywordsBack, Keys.Control | Keys.Shift | Keys.K);
declareKey("menuNavigateSearchAgain", menuNavigateSearchAgain, Keys.F3);
declareKey("menuNavigateNextPart", menuNavigateNextPart, Keys.F6);
declareKey("menuNavigatePreviousPart", menuNavigatePreviousPart, Keys.Shift | Keys.F6);
declareKey("menuNavigateNextSiblingFolder", menuNavigateNextSiblingFolder, Keys.Control | Keys.F6);
declareKey("menuNavigatePreviousSiblingFolder", menuNavigatePreviousSiblingFolder, Keys.Control | Keys.Shift | Keys.F6);
declareKey("menuNavigateNextVisitedFolder", menuNavigateNextVisitedFolder, Keys.Alt | Keys.F6);
declareKey("menuNavigatePreviousVisitedFolder", menuNavigatePreviousVisitedFolder, Keys.Alt | Keys.Shift | Keys.F6);
declareKey("menuNavigateSearchBack", menuNavigateSearchBack, Keys.Shift | Keys.F3);
declareKey("menuNavigateKeywords", menuNavigateKeywords, Keys.Control | Keys.K);
declareKey("menuQueryListTagged", menuQueryListTagged, Keys.Alt | Keys.Shift | Keys.L);
declareKey("menuQueryListCurrent", menuQueryListCurrent, Keys.Control | Keys.L);
declareKey("menuQueryListCurrentTagged", menuQueryListCurrentTagged);
// declareKey("menuMiscPlayList", menuMiscPlayList);  // retired 29 November 2026: on no menu
declareKey("menuMiscRecordPlayback", menuMiscRecordPlayback, Keys.Control | Keys.Shift | Keys.P);
declareKey("menuMiscPlayFolder", menuMiscPlayFolder, Keys.Control | Keys.P);
declareKey("menuQueryListFiles", menuQueryListFiles);
declareKey("menuQueryList", menuQueryList, Keys.Alt | Keys.L, Keys.Alt | Keys.F8);  // Alt+F8 reads everything, as Read All in EdSharp and HomerView
declareKey("menuEditMoveTagged", menuEditMoveTagged, Keys.Control | Keys.Shift | Keys.M);
declareKey("menuFileOpenFolder", menuFileOpenFolder, Keys.Control | Keys.O);
declareKey("menuFileOpenSpecialFolder", menuFileOpenSpecialFolder, Keys.Control |Keys.Shift | Keys.O);
declareKey("menuFileOpenDrive", menuFileOpenDrive, Keys.Alt | Keys.O);
declareKey("menuFileOpenVirtualFolder", menuFileOpenVirtualFolder, Keys.Alt |Keys.Shift | Keys.O);
declareKey("menuEditPathList", menuEditPathList, Keys.Control | Keys.Shift | Keys.L);
declareKey("menuQueryPath", menuQueryPath, Keys.Alt | Keys.P);
declareKey("menuFileGoToQuickFolder", menuFileGoToQuickFolder, Keys.Oemtilde);
declareKey("menuFileOpenQuickFolder", menuFileOpenQuickFolder, Keys.Control | Keys.Q);
declareKey("menuFileQuickShortcut", menuFileQuickShortcut, Keys.Control | Keys.Shift | Keys.Q);
declareKey("menuFileQuickURL", menuFileQuickURL, Keys.Alt | Keys.Shift | Keys.Q);
// SHIFT+F2, THE SUITE'S RENAME KEY (15 November 2026): it was shown and listed in Hotkeys, but no key ran it.
declareKey("menuEditRename", menuEditRename, Keys.F2, Keys.Shift | Keys.F2);
declareKey("menuEditRenameWithWildcards", menuEditRenameWithWildcards, Keys.Control | Keys.R);
// EVERY LIVE COMMAND IN THE REGISTRY (15 November 2026, the keyboard audit's A13): these three had no keys, so they were
// never declared, and the Alternate Menu's name order, the export and the checks could not see them. They stay keyless
// by recorded exception (help\KeyDecisions.md in the kit): Print, Hotkeys and Hotkey Summary.
declareKey("menuFilePrintTagged", menuFilePrintTagged);
declareKey("menuHelpHotkeysPage", menuHelpHotkeysPage);
declareKey("menuHelpHotKeys", menuHelpHotKeys);
declareKey("menuEditRenameWithRegex", menuEditRenameWithRegex, Keys.Control | Keys.Shift | Keys.R);
declareKey("menuFileRecentFolders", menuFileRecentFolders, Keys.Alt | Keys.R);
declareKey("menuMiscRecycleToggle", menuMiscRecycleToggle, Keys.Alt | Keys.Shift | Keys.R);
declareKey("menuQuerySize", menuQuerySize, Keys.Shift | Keys.S);
declareKey("menuEditSaveTags", menuEditSaveTags, Keys.Control | Keys.S);
declareKey("menuEditRestoreTags", menuEditRestoreTags, Keys.Control | Keys.Shift | Keys.S);
declareKey("menuMiscSizeOrder", menuMiscSizeOrder, Keys.Alt | Keys.S);
declareKey("menuMiscReverseSizeOrder", menuMiscReverseSizeOrder, Keys.Alt | Keys.Shift | Keys.S);
declareKey("menuQueryType", menuQueryType, Keys.Shift | Keys.T);
declareKey("menuQueryTypeExtended", menuQueryTypeExtended, Keys.Control | Keys.Shift | Keys.T);
declareKey("menuMiscSendToTextEditor", menuMiscSendToTextEditor, Keys.Control | Keys.T);
declareKey("menuMiscTypeOrder", menuMiscTypeOrder, Keys.Alt | Keys.T);
declareKey("menuMiscReverseTypeOrder", menuMiscReverseTypeOrder, Keys.Alt | Keys.Shift | Keys.T);
declareKey("menuMiscUnarchiveTagged", menuMiscUnarchiveTagged, Keys.Control | Keys.U);
declareKey("menuMiscUnarchiveTaggedWithoutSubfolders", menuMiscUnarchiveTaggedWithoutSubfolders, Keys.Alt | Keys.U);
declareKey("menuMiscUnarchiveTaggedToSameName", menuMiscUnarchiveTaggedToSameName, Keys.Control | Keys.Shift | Keys.U);
declareKey("menuMiscUnarchiveTest", menuMiscUnarchiveTest, Keys.Shift | Keys.U);
declareKey("menuMiscUnarchivePassword", menuMiscUnarchivePassword, Keys.Alt | Keys.Shift | Keys.U);
declareKey("menuEditPasteFromClipboard", menuEditPasteFromClipboard, Keys.Control | Keys.V);
declareKey("menuMiscVolumeFormat", menuMiscVolumeFormat);
declareKey("menuEditPasteCopy", menuEditPasteCopy);
declareKey("menuEditPasteMove", menuEditPasteMove, Keys.Control | Keys.Shift | Keys.V);
declareKey("menuQueryWindowsOpen", menuQueryWindowsOpen, Keys.Shift | Keys.F4, Keys.Alt | Keys.Clear);
declareKey("menuMiscSendToWordProcessor", menuMiscSendToWordProcessor, Keys.Control | Keys.W);
declareKey("menuMiscWindowsControlPanel", menuMiscWindowsControlPanel, Keys.Control | Keys.Shift | Keys.W);
declareKey("menuMiscWebDownload", menuMiscWebDownload, Keys.Alt | Keys.Shift | Keys.W);
declareKey("menuEditCutToClipboardTagged", menuEditCutToClipboardTagged, Keys.Control | Keys.X);
declareKey("menuEditDeleteAndRecycleTagged", menuEditDeleteAndRecycleTagged, Keys.Control | Keys.Delete);
declareKey("menuQueryYieldTagged", menuQueryYieldTagged, Keys.Alt | Keys.Shift | Keys.Y);
declareKey("menuQueryYieldFiles", menuQueryYieldFiles);
declareKey("menuQueryYieldCurrent", menuQueryYieldCurrent, Keys.Control | Keys.Y);
declareKey("menuQueryYieldCurrentTagged", menuQueryYieldCurrentTagged);
declareKey("menuQueryYield", menuQueryYield, Keys.Alt | Keys.Y);
// THE PATTERN FAMILY (17 November 2026): Control+Shift+Y is Yield with Regex in the suite, as in EdSharp and HomerView,
// so Say Yield on Drive moves to Alt+Shift+Y, which Say Yield in Operating System gives up: Windows says its own version.
declareKey("menuQueryYieldOnDrive", menuQueryYieldOnDrive, Keys.Shift | Keys.Y);
declareKey("menuQueryYieldWithRegex", menuQueryYieldWithRegex, Keys.Control | Keys.Shift | Keys.Y);
declareKey("menuMiscZipTagged", menuMiscZipTagged, Keys.Control | Keys.Z);
declareKey("menuQueryStatus", menuQueryStatus, Keys.Shift | Keys.Z);
declareKey("menuQueryPercentThrough", menuQueryPercentThrough, Keys.Alt | Keys.Delete);
declareKey("menuQuerySayPercent", menuQuerySayPercent, Keys.Shift | Keys.D5);
declareKey("menuQueryCharacterEncoding", menuQueryCharacterEncoding, Keys.Shift | Keys.D2);
declareKey("menuMiscConvertUnits", menuMiscConvertUnits, Keys.Control | Keys.D3);
declareKey("menuQuerySayFilter", menuQuerySayFilter, Keys.Shift | Keys.F);
declareKey("menuQuerySayMarked", menuQuerySayMarked, Keys.Shift | Keys.M);
declareKey("menuQuerySayOrder", menuQuerySayOrder, Keys.Shift | Keys.O);
declareKey("menuQueryFilter", menuQueryFilter, Keys.Shift | Keys.D8);
declareKey("menuWindowDriveA", menuWindowDriveA, Keys.Alt | Keys.D1);
declareKey("menuWindowDriveB", menuWindowDriveB, Keys.Alt | Keys.D2);
declareKey("menuWindowDriveC", menuWindowDriveC, Keys.Alt | Keys.D3);
declareKey("menuWindowDriveD", menuWindowDriveD, Keys.Alt | Keys.D4);
declareKey("menuWindowDriveE", menuWindowDriveE, Keys.Alt | Keys.D5);
declareKey("menuWindowDriveF", menuWindowDriveF, Keys.Alt | Keys.D6);
declareKey("menuWindowDriveG", menuWindowDriveG, Keys.Alt | Keys.D7);
declareKey("menuWindowDriveH", menuWindowDriveH, Keys.Alt | Keys.D8);
declareKey("menuWindowDriveI", menuWindowDriveI, Keys.Alt | Keys.D9);
declareKey("menuQueryName", menuQueryName, Keys.OemQuotes);
declareKey("menuQueryFolderName", menuQueryFolderName, Keys.Shift | Keys.OemQuotes);
declareKey("menuEditFullFolderToClipboard", menuEditFullFolderToClipboard);
declareKey("menuQueryClipboard", menuQueryClipboard, Keys.Alt | Keys.OemQuotes);
declareKey("menuEditClearClipboard", menuEditClearClipboard, Keys.Alt | Keys.Shift | Keys.OemQuotes);
declareKey("menuQueryWhat", menuQueryWhat, Keys.Shift | Keys.OemQuestion);
declareKey("menuMiscCommandPrompt", menuMiscCommandPrompt, Keys.Control | Keys.Oem5);
declareKey("menuMiscExplorerDir", menuMiscExplorerDir, Keys.Alt | Keys.Oem5);
declareKey("menuMiscOpenInDbDo", menuMiscOpenInDbDo, Keys.Control | Keys.Shift | Keys.Oem5);
declareKey("menuEditReadOnlyTagged", menuEditReadOnlyTagged, Keys.OemCloseBrackets);
declareKey("menuEditReadWriteTagged", menuEditReadWriteTagged, Keys.OemOpenBrackets);
declareKey("menuHelpDocumentation", menuHelpDocumentation, Keys.F1);
declareKey("menuHelpChangeHistory", menuHelpChangeHistory, Keys.Control | Keys.Shift | Keys.F1);
declareKey("menuHelpWhatThisDoes", menuHelpWhatThisDoes, Keys.Shift | Keys.F1);
declareKey("menuHelpWhereAmI", menuHelpWhereAmI, Keys.Control | Keys.OemQuestion);
declareKey("menuHelpAbout", menuHelpAbout, Keys.Alt | Keys.F1);
declareKey("menuHelpKeyDescriber", menuHelpKeyDescriber, Keys.Control | Keys.F1);
declareKey("menuFileCurrentWindows", menuFileCurrentWindows, Keys.F4);
declareKey("menuFileNextWindow", menuFileNextWindow, Keys.Control | Keys.Tab);
declareKey("menuFilePreviousWindow", menuFilePreviousWindow, Keys.Control | Keys.Shift | Keys.Tab);
declareKey("menuFileGoBack", menuFileGoBack, Keys.Alt | Keys.Left);
declareKey("menuFileGoForward", menuFileGoForward, Keys.Alt | Keys.Right);
declareKey("menuFileClose", menuFileClose, Keys.Control | Keys.F4);
declareKey("menuFileCloseAllButCurrent", menuFileCloseAllButCurrent, Keys.Control | Keys.Shift | Keys.F4);
declareKey("menuFileExit", menuFileExit, Keys.Alt | Keys.F4);
declareKey("menuFileRestartWindows", menuFileRestartWindows, Keys.Alt | Keys.Shift | Keys.F4);
declareKey("menuHelpContextMenu", menuHelpContextMenu, Keys.Apps, Keys.Shift | Keys.F10);
declareKey("menuHelpSendToMenu", menuHelpSendToMenu, Keys.Control | Keys.F10);
declareKey("menuHelpAlternateMenu", menuHelpAlternateMenu, Keys.Alt | Keys.F10);
declareKey("menuHelpElevateVersion", menuHelpElevateVersion, Keys.F11);
declareKey("menuMiscChatWithAI", menuMiscChatWithAI, Keys.F12);
declareKey("menuMiscChatAboutFile", menuMiscChatAboutFile, Keys.Shift | Keys.F12);
declareKey("menuHelpCopyLog", menuHelpCopyLog, Keys.Control | Keys.F12);
declareKey("menuMiscStartTimer", menuMiscStartTimer, Keys.Alt | Keys.Shift | Keys.Z);
declareKey("menuMiscStopTimer", menuMiscStopTimer, Keys.Alt | Keys.F2);
declareKey("menuMiscTranslateTagged", menuMiscTranslateTagged, Keys.Alt | Keys.Shift | Keys.F7);
// THE MORE DESTRUCTIVE ONE TAKES SHIFT (22 November 2026, Jamal's key guideline): Zip, which leaves the files on
// disk, is Control+Z, and Zip then Delete, which removes them once the new archive tests whole, is Control+Shift+Z,
// beside its other key, Control+Shift+Delete. The history below is how it stood before.
// CONTROL+Z IS ZIP THEN DELETE AGAIN (19 October 2026, Jamal's ruling). FileDir's
// list has no Undo for Control+Z to mean, and he missed it. It is a recorded
// exception: the command asks before deleting anything, so a reflex press costs
// only an Escape. Control+Shift+Delete stays as its second key, beside the other
// delete keys. Zip, which left Shift+Z on 16 November 2026 (no Shift+letter acts), takes
// Control+Shift+Z beside it, and Zip List moves to Alt+Shift+L, for List.
declareKey("menuMiscZipTaggedThenDelete", menuMiscZipTaggedThenDelete, Keys.Control | Keys.Shift | Keys.Z, Keys.Control | Keys.Shift | Keys.Delete);
declareKey("menuMiscZipList", menuMiscZipList);
foreach (string sProblem in Homer.KeyMap.lsProblems) Homer.Log.warn("Key map: " + sProblem);
return true;
} // declareKeys method

// declareKey: one menu item's keys, as a command of the kit's Homer.KeyMap. The
// command runs the item as a key always did, describing it instead when the
// Key Describer is on.
private bool declareKey(string sVar, HomerToolStripMenuItem item, params Keys[] aKeys) {
if (item == null) return false;
string sName = item.Text.Replace("&", "").Replace("...", "").Trim();
Homer.KeyMap.Command oCommand = new Homer.KeyMap.Command();
oCommand.sName = sName;
oCommand.sId = Homer.KeyMap.toId(sName);
if (oCommand.sId.Length == 0 || Homer.KeyMap.dCommands.ContainsKey(oCommand.sId)) oCommand.sId = sVar;
oCommand.oItem = item;
foreach (Keys k in aKeys) oCommand.lsKeys.Add(k);
oCommand.fRun = delegate() { item.clickOrDescribe(); return true; };
// ITS DESCRIPTION TOO (7 November 2026): with one describer, the kit's, a command's sentence must be on the
// command itself, or the kit would say only its name and key. Taken from Hotkeys.inix, then the built-in table.
try {
string sSummary = item.getKeySummary()[2].Trim();
if (sSummary != "No description available") oCommand.sSummary = sSummary;
}
catch (Exception oError) { Homer.Log.exception(oError); }
// THE QUERY MENU IS FILEDIR'S SAY FAMILY (19 October 2026). Its captions lack the word "Say" (Yield
// Marked is the manifest's Say Yield Marked), so the echo rule took them for actions and said
// "Yield Marked" before the answer. Each speaks its own answer, so none is echoed.
if (item.OwnerItem == menuQuery) oCommand.bNoEcho = true;
Homer.KeyMap.addCommand(oCommand);
return true;
} // declareKey method

public FolderWindow getActiveChild() {
FolderWindow mdiChild = (FolderWindow) App.frame.ActiveMdiChild;
if (mdiChild == null) App.say("Command unavailable outside view window.");
return mdiChild;
} // getActiveChild method

} // Frame class

// NAMED FOR WHAT IT IS (10 November 2026): a folder window; it was MdiChild, the name of the kit's own, different class.
public class FolderWindow : Form {
public int StartTagOrUntag = -1;
public bool InZip = false;
public bool InVirtual = false;
public string sCopyText;
public string sMoveText;
public string sFilterText;
public string sGoToText;
public string sJumpText;
public string sKeywordsText;
public string sTagWithRegExpText = "";
public string sOpenText;
public string sOrderText;
public ListBox lst;
public DataTable tbl;
public BindingSource bs;

public FolderWindow(Frame frame, string sDir, string sOrder, string sFilter, string sZip, string[] aPaths) {
string sVirtualFolder = "";
if (aPaths != null) {
sVirtualFolder = sZip;
sZip = "";
}

if (sZip != "") this.InZip = true;
this.SuspendLayout();
this.MdiParent = frame;

if (this.InZip) {
}
else if (aPaths != null) {
}
else if (!Directory.Exists(sDir)) sDir = Directory.GetCurrentDirectory();
if (sOrder == "") sOrder = "Type desc, Time desc";
if (sFilter == "") sFilter = "*";
this.sOrderText = sOrder;
this.sFilterText = sFilter;
App.sOrderText = sOrder;
App.sFilterText = sFilter;

tbl = new DataTable();
tbl.Columns.Add("Path", typeof(string));
tbl.Columns.Add("Name", typeof(string));
tbl.Columns.Add("Ext", typeof(string));
tbl.Columns.Add("Size", typeof(long));
tbl.Columns.Add("Time", typeof(DateTime));
tbl.Columns.Add("Attr", typeof(int));
tbl.Columns.Add("Type", typeof(char));
tbl.Columns.Add("Hidden", typeof(char));
tbl.Columns.Add("ReadOnly", typeof(char));
tbl.Columns.Add("System", typeof(char));
tbl.Columns.Add("Tagged", typeof(char));

// WHAT THE LIST SHOWS, and why this is not an expression column.
//
// It used to be one: DisplayFields carried an Expression joining six columns,
// and the DataTable expression engine parsed and evaluated it for EVERY ROW.
// That engine is a general-purpose interpreter -- it boxes each value, walks a
// parsed tree, and re-evaluates whenever any column it mentions changes. For a
// folder of ten thousand files that is ten thousand interpreted evaluations to
// produce ten thousand string concatenations, and it runs again every time a
// tag is set.
//
// It is an ordinary column now, written by the loader in the same pass that
// reads the folder, and updated in the one place a tag changes. Same text, one
// concatenation each, no interpreter.
DataColumn column = new DataColumn("DisplayFields", typeof(string));
tbl.Columns.Add(column);
watchDisplayFields(tbl);

lst = new ListBox();
lst.GotFocus += checkKeyDescriber;

bs = new BindingSource();
bs.DataSource = tbl;
if (this.InZip) {
sZip = Path.GetFullPath(sZip);
fillTableFromZip(tbl, sZip);
}
else if (aPaths != null) {
fillTableFromVirtual(tbl, aPaths);
}
else {
//Homer.LbcAsk.show(sDir, Path.GetFullPath(sDir));
sDir = Path.GetFullPath(sDir);
fillTableFromDir(tbl, sDir);
}

bs.Sort = sOrder;
frame.filter_Helper(frame, this, sFilter);
lst.DataSource = bs;
lst.DisplayMember = "DisplayFields";

bs.PositionChanged += delegate(object o, EventArgs e) { Frame.status_Helper(frame, this);};

//lst.Dock = DockStyle.Fill;
lst.Width = 6 * lst.Width;
lst.Height = 4 * lst.Height;
//lst.Font = new Font("Courier New", 12.0f);
lst.Font = new Font("Courier New", 10.0f);
//lst.Left = 14;
//this.DockPadding.All = 14;
lst.Padding = new Padding(4, 4, 4, 4);
//Homer.LbcAsk.show(lst.Padding.All);
this.Controls.Add(lst);
//this.Text = Path.Combine(dir, spec);
//this.Activated += delegate(object sender, EventArgs e) { if (Directory.Exists(sDir)) App.SetDirectory(sDir); };
//this.Activated += delegate(object sender, EventArgs e) { if (Directory.Exists(sDir)) App.SetDirectory(sDir); App.say(Homer.Util.stringPlural("item", this.bs.Count)); };
this.Activated += delegate(object sender, EventArgs e) {
//App.say("Activated");
string sPath = sDir;
if (this.InZip) {
sDir = Path.GetDirectoryName(sZip); 
sPath = sZip;
}
else if (aPaths != null) {
sDir = Path.GetDirectoryName(sVirtualFolder); 
sPath = sVirtualFolder;
}
else if (!Directory.Exists(sDir)) return;
App.SetDirectory(sDir);

App.recordVisit(sPath);
};

this.Shown += delegate(object sender, EventArgs e) { if (Directory.Exists(sDir)) App.SetDirectory(sDir); App.say(Homer.Util.stringPlural("item", this.bs.Count)); };
//this.Activated += delegate(object sender, EventArgs e) { if (Directory.Exists(sDir)) {App.SetDirectory(sDir); this.Text = sDir;} };
if (this.InZip) this.Text = sZip;
else if (aPaths != null) this.Text = "Virtual " + sVirtualFolder;
else this.Text = sDir;
//this.KeyPreview = true;
this.Load += delegate(object o, EventArgs e) { Frame.status_Helper(frame, this);};

this.StartPosition = FormStartPosition.CenterParent;
//this.WindowState = FormWindowState.Maximized;
this.AutoSize = true;
this.ResumeLayout();
this.Show();
} // FolderWindow method

public FolderWindow(Frame frame, string sDir, string sOrder, string sFilter, string sZip) {
string[] aPaths = null;
//return new FolderWindow(frame, sDir, sOrder, sFilter, sZip, aPaths);
new FolderWindow(frame, sDir, sOrder, sFilter, sZip, aPaths);
} // FolderWindow method

public FolderWindow(Frame frame, string sDir, string sOrder, string sFilter) {
string sZip = "";
string[] aPaths = null;
//return new FolderWindow(frame, sDir, sOrder, sFilter, sZip, aPaths);
new FolderWindow(frame, sDir, sOrder, sFilter, sZip, aPaths);
} // FolderWindow method

public void checkKeyDescriber(object sender, EventArgs e) {
if (App.bKeyDescriber) {
App.say("No Key Describer");
App.bKeyDescriber = false;
}
} // checkKeyDescriber method

public static void fillTableFromZip(DataTable tbl, string sZip) {
fillTableFromZ7(tbl, sZip);
} // fillTableFromZip method

public static string[] getZ7List(string sZip) {
string sExe = Path.Combine(App.sAppDir, "7z.exe");
string sParams = "l " + Homer.Util.stringQuote(sZip) + " -slt -p" + App.sUnarchivePassword;
string sText = Homer.Util.getProgramOutput(sExe, sParams);
if (App.frame != null && App.frame.TopLevelControl.Handle != (IntPtr) Homer.Util.getForegroundWindow()) Homer.Util.forceWindow(App.frame.TopLevelControl.Handle);
sText = sText.Replace("\r\n", "\n");
sText = sText.Replace(@"\", "/");
// THE ARCHIVE'S OWN RECORD, and why it kept appearing in the list.
//
// "7z l -slt" prints a block about the ARCHIVE first -- its own path, type and
// physical size -- then a line of dashes, then a block per entry inside it.
// Everything up to and including those dashes has to go, or the archive turns
// up as an item within itself.
//
// The pattern required a BLANK LINE after the dashes. Some versions of 7-Zip
// print one and some do not, and when there is none the pattern matches
// nothing at all, so nothing is stripped and the archive's own record becomes
// the first row. That is the extra item: it is not a miscount, it is the
// header being read as content.
//
// The blank line is no longer required, and the dash run is counted rather
// than spelled out, since its length has varied between versions too.
string sMatch = @"^(?:.|\n)*?\n-{6,}[ \t]*\r?\n";
string sReplace = "";
sText = Regex.Replace(sText, sMatch, sReplace);
/*
sMatch = @"------------------- ----- ------------ ------------  ------------------------(.|\n)*?$";
sText = Regex.Replace(sText, sMatch, sReplace);
sText = Regex.Replace(sText, @"^\s*", "");
sText = Regex.Replace(sText, @"\s*$", "");
sText = Regex.Replace(sText, @"  +", "\t");
*/
string[] aLines = sText.Split('\n');

// Belt and braces. If 7-Zip ever changes the shape of its header again, a
// record naming the archive itself is still not an item inside it, so it is
// dropped by name as well as by position.
string sOwn = sZip.Replace('\\', '/');
List<string> lsKeep = new List<string>();
bool bSkipping = false;
foreach (string sTest in aLines) {
if (sTest.StartsWith("Path =")) {
string sThis = sTest.Substring(6).Trim();
bSkipping = Homer.Util.stringEquiv(sThis, sOwn);
if (bSkipping) continue;
}
// The lines that follow a skipped Path belong to it, up to the blank line
// that ends the record.
if (bSkipping) {
if (sTest.Trim().Length == 0) bSkipping = false;
continue;
}
lsKeep.Add(sTest);
}
aLines = lsKeep.ToArray();
/*
List<string> lLines = new List<string>();
foreach (string sTestLine in aLines) {
string[] aParts = sTestLine.Split('\t');
if (aParts.Length != 4) continue;
lLines.Add(sTestLine);
}
aLines = lLines.ToArray();
*/
return aLines;
} // getZ7List method

public static void fillTableFromZ7(DataTable tbl, string sZip) {
char type, hidden, readOnly, system, tagged;
DateTime time;
FileAttributes attr;
long size;
string sPath, sName, sExt;

string[] aLines = getZ7List(sZip);

sPath = "";
sName = "";
sExt = "";
size = 0;
time = DateTime.MinValue;
attr = 0;
type = ' ';
hidden = ' ';
readOnly = ' ';
system = ' ';
tagged = ' ';

int iCount = aLines.Length;
for (int i = 0; i < iCount; i++) {
string sLine = aLines[i];

// The brackets matter. This read as "(A and B) or C", so on the LAST line it
// added a row whether or not a path had been read -- an empty entry at the end
// of every listing. It has to be "A and (B or C)".
if (sPath.Length > 0 && ((i > 0 && sLine.StartsWith("Path =")) || (i == iCount - 1))) {
// Homer.LbcAsk.show("Path", sPath);
tbl.Rows.Add(sPath, sName.PadRight(50), sExt, size, time, attr, type, hidden, readOnly, system, tagged);
attr = 0;
hidden = ' ';
readOnly = ' ';
system = ' ';
tagged = ' ';
}

if (sLine.Length == 0) {
// Do nothing
}
else if (sLine.StartsWith("Path =")) {
sPath = sLine.Substring(6).Trim();
sName = sPath;
if (sName.EndsWith("/")) { 
sName = sName.Substring(0, sName.Length - 1);
type = '\\';
}
else type = ' ';
sExt = Path.GetExtension(sName);
}
else if (sLine.StartsWith("Size =")) {
string s = sLine.Substring(6).Trim();
if (s.Length > 0) size = Int32.Parse(s);
}
else if (sLine.StartsWith("Modified =")) {
DateTime.TryParse(sLine.Substring(10).Trim(), out time);
}
else if (sLine.StartsWith("Attributes =")) {
string s = sLine.Substring(12).Trim();
if (s.IndexOf("h") >= 0) hidden = ')';
if (s.IndexOf("r") >= 0) readOnly = ']';
if (s.IndexOf("s") >= 0) system = '}';
}

}
} // fillTableFromZ7 method

public static void fillTableFromVirtual(DataTable tbl, string[] aPaths) {
char type, hidden, readOnly, system, tagged;
DateTime time;
FileAttributes attr;
long size;
string sName, sExt;

foreach (string s in aPaths) {
string sPath = s.Trim();
if (sPath.Length == 0 || (!Directory.Exists(sPath) && !File.Exists(sPath))) continue;
sName = Path.GetFileName(sPath);
if (Directory.Exists(sPath)) {
type = '\\';
size = -1;
}
else {
type = ' ';
size = (new FileInfo(sPath)).Length;
}

sExt = Path.GetExtension(sName);
time = File.GetLastWriteTime(sPath);
attr = File.GetAttributes(sPath);
hidden = ((attr & FileAttributes.Hidden) == FileAttributes.Hidden) ? ')' : ' ';
readOnly = ((attr & FileAttributes.ReadOnly) == FileAttributes.ReadOnly) ? ']' : ' ';
system = ((attr & FileAttributes.System) == FileAttributes.System) ? '}' : ' ';
tagged = ' ';
tbl.Rows.Add(sPath, sName.PadRight(50), sExt, size, time, attr, type, hidden, readOnly, system, tagged);
}
} // fillTableFromVirtual method

public static void fillTable(DataTable tbl, string sDir) {
char hidden, readOnly, system;
int i;
FileAttributes attr;
long size;
string file, path, name, ext;
DateTime time;

//this.bs.SuspendBinding();
tbl.Clear();

string[] files = Directory.GetDirectories(sDir);
int iDirCount = files.Length;
string sDirYield = iDirCount.ToString() + " folder";
if (iDirCount != 1) sDirYield += "s";
//if (iDirCount > 0) App.say(sDirYield);

for (i = 0; i < iDirCount; i++) {
file = files[i];
path = file;
DirectoryInfo fi = new DirectoryInfo(file);
name = Path.GetFileName(file);
ext = Path.GetExtension(file);
//size = App.DirSize(fi);
size = -1;
time = File.GetLastWriteTime(file);
attr = File.GetAttributes(file);
hidden = ((attr & FileAttributes.Hidden) == FileAttributes.Hidden) ? ')' : ' ';
readOnly = ((attr & FileAttributes.ReadOnly) == FileAttributes.ReadOnly) ? ']' : ' ';
system = ((attr & FileAttributes.System) == FileAttributes.System) ? '}' : ' ';
tbl.Rows.Add(file, name.PadRight(50), ext, size, time, attr, '\\', hidden, readOnly, system, ' ');
}

files = Directory.GetFiles(sDir);
int iFileCount = files.Length;
string sFileYield = iFileCount.ToString() + " file";
if (iFileCount != 1) sFileYield += "s";
//if (iFileCount > 0) App.say(sFileYield);

for (i = 0; i < iFileCount; i++) {
file = files[i];
path = file;
FileInfo fi = new FileInfo(file);
name = Path.GetFileName(file);
ext = Path.GetExtension(file);
//size = File.GetSize(file);
size = fi.Length;
time = File.GetLastWriteTime(file);
attr = File.GetAttributes(file);
hidden = ((attr & FileAttributes.Hidden) == FileAttributes.Hidden) ? ')' : ' ';
readOnly = ((attr & FileAttributes.ReadOnly) == FileAttributes.ReadOnly) ? ']' : ' ';
system = ((attr & FileAttributes.System) == FileAttributes.System) ? '}' : ' ';
tbl.Rows.Add(file, name.PadRight(50), ext, size, time, attr, ' ', hidden, readOnly, system, ' ');
//tbl.Rows.Add(file, name.PadRight(50), ext, size, time, attr, ' ', ' ');
//if ((attr & FileAttributes.Hidden) == FileAttributes.Hidden) Homer.LbcAsk.show(file);
}
//this.bs.ResumeBinding();
} // fillTable method

public static void fillTableFromDir(DataTable tbl, string sDir) {
char type, hidden, readOnly, system;
FileAttributes attr;
long lSize;
string sPath, sName, sExt;
DateTime time;

tbl.Clear();

// STREAMED, not gathered first. GetFileSystemInfos builds an array of every
// entry before the first row can be added, so a folder with a hundred thousand
// files allocated the lot and showed nothing meanwhile. EnumerateFileSystemInfos
// hands them over as the directory is read.
//
// Either way the attributes, times and lengths come from the enumeration itself
// and cost nothing extra: Windows returns them with each entry, and the
// FileSystemInfo keeps them. Asking File.GetAttributes and File.GetLastWriteTime
// per item -- as the older, now unused, fillTable does -- is three more trips to
// the disk for something already in hand.
DirectoryInfo di = new DirectoryInfo(sDir);
tbl.BeginLoadData();
try {
foreach (FileSystemInfo fs in di.EnumerateFileSystemInfos()) {
sPath = fs.FullName;
sName = Path.GetFileName(sPath);
sExt = Path.GetExtension(sPath);
time = fs.LastWriteTime;
attr = fs.Attributes;
hidden = ((attr & FileAttributes.Hidden) == FileAttributes.Hidden) ? ')' : ' ';
readOnly = ((attr & FileAttributes.ReadOnly) == FileAttributes.ReadOnly) ? ']' : ' ';
system = ((attr & FileAttributes.System) == FileAttributes.System) ? '}' : ' ';
if ((attr & FileAttributes.Directory) == FileAttributes.Directory) {
type = '\\';
lSize = -1;
}
else {
type = ' ';
lSize = ((FileInfo) fs).Length;
}
tbl.Rows.Add(sPath, sName.PadRight(50), sExt, lSize, time, attr, type, hidden, readOnly, system, ' ');
}
}
finally {
// EndLoadData in a finally, or one unreadable entry would leave the table in
// loading state for the rest of the session.
tbl.EndLoadData();
}
// BeginLoadData suppresses the row events, so the display column is filled in
// one pass here rather than row by row.
refreshDisplayFields(tbl);
} // fillTableFromDir method

public static string displayFields_Helper(DataRow row) {
// The line the list shows: the name, then the four attribute marks and the tag.
// Exactly what the expression built, in one concatenation.
return (string) row["Name"] + " " + row["Type"] + " " + row["Hidden"] + " "
+ row["ReadOnly"] + " " + row["System"] + " " + row["Tagged"];
} // displayFields_Helper method

public static void refreshDisplayFields(DataTable tbl) {
// Fill the display column for every row, in one pass.
foreach (DataRow row in tbl.Rows) row["DisplayFields"] = displayFields_Helper(row);
} // refreshDisplayFields method

public static void watchDisplayFields(DataTable tbl) {
// Keep the display column right without every caller having to remember.
//
// The expression column did this automatically, at the price of an interpreted
// evaluation per row. Two events do the same job for the cost of a string join,
// and only when something that shows actually changes.
//
// FOUR places add rows and TWENTY-FIVE set a tag. Hooking the table once is not
// merely less typing: a hook cannot be forgotten by the next command that sets
// a tag, and twenty-nine edited call sites could be.
tbl.RowChanged += delegate(object o, DataRowChangeEventArgs e) {
if (e.Action != DataRowAction.Add) return;
e.Row["DisplayFields"] = displayFields_Helper(e.Row);
};
tbl.ColumnChanged += delegate(object o, DataColumnChangeEventArgs e) {
// Only the columns that show. Writing DisplayFields here would call this
// again, so that column is passed over.
string sColumn = e.Column.ColumnName;
if (sColumn == "DisplayFields") return;
if (sColumn != "Tagged" && sColumn != "Name" && sColumn != "Type"
&& sColumn != "Hidden" && sColumn != "ReadOnly" && sColumn != "System") return;
e.Row["DisplayFields"] = displayFields_Helper(e.Row);
};
} // watchDisplayFields method

protected override bool ProcessCmdKey(ref Message msg, Keys keyData) {
return App.frame.processCmdKey_Helper(ref msg, keyData);
} // ProcessCmdKey method

public void ListBox_KeyPress(Object sender, KeyPressEventArgs e) {
if (skipKey) e.Handled = true;
}

public bool skipKey;
public void listBox_KeyDown(Object sender, KeyEventArgs e) {
skipKey = true;
Keys code = e.KeyCode;
bool alt = e.Alt;
bool control = e.Control;
bool shift = e.Shift;
if (code == Keys.Alt) App.say("alt");
else if (code == Keys.D && !alt && !control && shift) App.frame.menuQueryDate.clickOrDescribe();
else if (code == Keys.D && alt && !control && !shift) App.frame.menuMiscDateOrder.clickOrDescribe();
else if (code == Keys.L && !alt && control && !shift) App.frame.menuQueryListCurrent.clickOrDescribe();
else if (code == Keys.S && !alt && !control && shift) App.frame.menuQuerySize.clickOrDescribe();
else {
skipKey = false;
//base.OnKeyDown(e);
}
} // listBox_KeyDown method

public void listBox_KeyUp(Object sender, KeyEventArgs e) {
skipKey = true;
Keys code = e.KeyCode;
bool alt = e.Alt;
bool control = e.Control;
bool shift = e.Shift;
e.Handled = true;
if (code == Keys.Alt) App.say("alt");
else if (code == Keys.D && !alt && !control && shift) App.frame.menuQueryDate.clickOrDescribe();
else if (code == Keys.D && alt && !control && !shift) App.frame.menuMiscDateOrder.clickOrDescribe();
else if (code == Keys.L && !alt && control && !shift) App.frame.menuQueryListCurrent.clickOrDescribe();
else if (code == Keys.S && !alt && !control && shift) App.frame.menuQuerySize.clickOrDescribe();
else {
skipKey = false;
//base.OnKeyDown(e);
}
} // listBox_KeyUp method
} // FolderWindow class

class CompareFileSystemInfo: IComparer {
public int Compare(object fs1, object fs2) {
FileSystemInfo f1 = (FileSystemInfo) fs1;
FileSystemInfo f2 = (FileSystemInfo) fs2;
return DateTime.Compare(f1.LastWriteTime, f2.LastWriteTime);
} // compareDate method
} // CompareFileInfo class

public class HomerToolStripMenuItem : ToolStripMenuItem {
public HomerToolStripMenuItem(string sText) {
this.Text = sText;
this.Name = sText.Replace("&", "").Replace(" ...", "");
}

public HomerToolStripMenuItem(string sText, string s, EventHandler eh) {
this.Text = sText;
this.Name = sText.Replace("&", "").Replace(" ...", "");
this.Click += eh;
}

// THE COMMAND'S NAME WHILE IT RUNS (17 November 2026), for a question it asks, such as Marked or Current, whose title
// then confirms the command. A key sets it through the kit's KeyMap; a menu click sets it here.
protected override void OnClick(EventArgs e) {
// CHOSEN, NOT DESCRIBED (3 December 2026): a menu description still waiting to be spoken is dropped before the
// command runs, so it never talks over the command or the dialog it opens.
Homer.MenuSpeech.cancel();
string sWas = Homer.KeyMap.sRunningName;
if (string.IsNullOrEmpty(sWas)) Homer.KeyMap.sRunningName = this.Name;
try { base.OnClick(e); }
finally { Homer.KeyMap.sRunningName = sWas; }
}

public string[] getKeySummary() {
// string sCommand = this.Text.Replace("&", "").Replace(" ...", "");
string sCommand = this.Name;
string sHotkeyIni = Path.Combine(App.sShippedConfigs, "Hotkeys.inix");
string sValue = App.readValue(sHotkeyIni, "Hotkeys", sCommand, "");
if (sCommand.StartsWith("Drive ") && sCommand.Length == 7) {
string sLetter = sCommand.Substring(6, 1);
int iDigit = "ABCDEFGHI".IndexOf(sLetter) + 1;
sValue = "Alt+" + iDigit + ", Open " + sCommand;
}
else if (sValue.Length == 0) sValue = App.readValue(sHotkeyIni, "Hotkeys", "Say " + sCommand, "");

// Hotkeys.inix is a user override and is read first.  The shipped defaults live
// in KeyMap.cs, generated from Hotkeys.inix and compiled into the program,
// because the installer copies Hotkeys.inix with the onlyifdoesntexist flag: a
// machine that already has FileDir never receives an updated copy, so a
// description added in a new version would otherwise never be heard.
if (sValue.Length == 0) sValue = FileDir.KeyText.lookUp(sCommand);

if (sValue.Length == 0) sValue = "No description available";
// EVERY KEY BEFORE THE DESCRIPTION (9 November 2026). A line may give a command two keys -- "Comma, or Backspace,
// Go to ..." -- and the first comma had been taken as the end of the keys, so the description began "or Backspace".
// Parts after the first that begin "or " or "through " are keys too.
string sKey = "";
string sDescription = sValue;
string[] aParts = sValue.Split(',');
if (aParts.Length > 1) {
int iKeys = 1;
while (iKeys < aParts.Length && (aParts[iKeys].TrimStart().StartsWith("or ") || aParts[iKeys].TrimStart().StartsWith("through "))) iKeys++;
sKey = string.Join(",", aParts, 0, iKeys);
sDescription = iKeys < aParts.Length ? string.Join(",", aParts, iKeys, aParts.Length - iKeys) : "";
}

return new string[] {sCommand, sKey, sDescription};
} // getKeySummary method

public void clickOrDescribe() {
string sCommand = this.Text.Replace("&", "").Replace(" ...", "");
// THE TOGGLE ITSELF IS NEVER DESCRIBED, found by the item, not its name (19 October 2026): renaming
// it Key Describer Toggle broke a comparison with "Key Describer", so Control+F1 was described
// instead of switching the mode off, and there was no way out but the menu.
if (App.bKeyDescriber && this != App.frame.menuHelpKeyDescriber) {
string[] aSummary = getKeySummary();
string sKey = aSummary[1];
string sDescription = aSummary[2];
App.say(sCommand);
App.say(sKey);
App.say(sDescription);
}
else this.PerformClick();
} // clickOrDescribe method
} // HomerToolStripMenuItem class

// class Homer.HomerList is the kit's now, Homer.HomerList in Util.cs (10 November 2026).

} // FileDir namespace
