
// "new <Tag>" (Task "new day" aus tasks.json): DayXX.cs aus Template.cs anlegen und Input laden
if (args.Length > 0 && args[0].Equals("new", StringComparison.OrdinalIgnoreCase)) {
	CreateNewDay(args.Skip(1).FirstOrDefault());
	return;
}

// Alle Klassen "DayN" / "DayNN" mit ihrer Tagesnummer
var days = System.Reflection.Assembly.GetExecutingAssembly().GetTypes()
	.Select(t => (Type: t, Match: System.Text.RegularExpressions.Regex.Match(t.Name, @"^Day(\d+)$")))
	.Where(x => x.Match.Success)
	.Select(x => (x.Type, No: int.Parse(x.Match.Groups[1].Value)))
	.ToList();

if (days.Count == 0) {
	Console.WriteLine("Keine Day-Klassen gefunden.");
	return;
}

var dayT = days.MaxBy(d => d.No).Type;

// Parameter aus launch.json (${input:day}): "3", "03", "Day3", "day03" – leer = letzter Tag
var dayArg = args.FirstOrDefault(a => !string.IsNullOrWhiteSpace(a))?.Trim();
if (dayArg != null) {
	var numPart = dayArg.StartsWith("day", StringComparison.OrdinalIgnoreCase) ? dayArg[3..] : dayArg;
	if (int.TryParse(numPart, out var dayNo) && days.Any(d => d.No == dayNo)) {
		dayT = days.First(d => d.No == dayNo).Type;
		Console.WriteLine($"Loaded {dayT.Name} from CmdLineArgs");
	} else {
		Console.WriteLine($"Tag '{dayArg}' nicht gefunden – starte {dayT.Name}");
	}
}

var doitM = dayT.GetMethod("doit", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
doitM?.Invoke(null, null);


static void CreateNewDay(string? dayArg) {
	dayArg = dayArg?.Trim() ?? "";
	var numPart = dayArg.StartsWith("day", StringComparison.OrdinalIgnoreCase) ? dayArg[3..] : dayArg;
	if (!int.TryParse(numPart, out var dayNo) || dayNo < 1 || dayNo > 25) {
		Console.WriteLine($"Ungültiger Tag '{dayArg}' – erwartet z.B. 3");
		return;
	}

	// Projektverzeichnis suchen (der Task startet im bin-Verzeichnis)
	var root = new DirectoryInfo(Directory.GetCurrentDirectory());
	while (root != null && !root.GetFiles("*.csproj").Any()) root = root.Parent;
	if (root == null) {
		Console.WriteLine("Projektverzeichnis (*.csproj) nicht gefunden.");
		return;
	}

	var name = $"Day{dayNo:00}";
	var target = Path.Combine(root.FullName, name + ".cs");
	if (File.Exists(target)) {
		Console.WriteLine($"{target} existiert bereits – nichts überschrieben.");
	} else {
		var template = File.ReadAllText(Path.Combine(root.FullName, "Template.cs"));
		var code = System.Text.RegularExpressions.Regex.Replace(template, @"\bclass\s+Day\d+\b", $"class {name}");
		File.WriteAllText(target, code);
		Console.WriteLine($"Angelegt: {target}");
	}

	// Input ins Projektverzeichnis laden (input\* wird beim Build nach bin kopiert)
	var oldCwd = Directory.GetCurrentDirectory();
	try {
		Directory.SetCurrentDirectory(root.FullName);
		Helper.loadInput(dayNo);
		Console.WriteLine($"Input geladen: {Path.Combine(root.FullName, "input", "day" + dayNo)}");
	} catch (Exception ex) {
		Console.WriteLine($"Input konnte nicht geladen werden: {ex.Message}");
	} finally {
		Directory.SetCurrentDirectory(oldCwd);
	}
}
