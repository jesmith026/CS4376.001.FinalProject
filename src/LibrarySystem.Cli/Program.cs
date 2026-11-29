using System.Globalization;
using LibrarySystem.Cli;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var context = new LibrarySystemContext(DateTime.Today, msg => Console.WriteLine($"  [notification] {msg}"));
var cli = new LibraryCli(context);
cli.Run();
