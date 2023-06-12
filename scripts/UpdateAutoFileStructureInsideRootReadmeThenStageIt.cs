using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

const string startMarker = "<!-- BEGIN UpdateAutoFileStructureInsideRootReadme -->";
const string endMarker = "<!-- END UpdateAutoFileStructureInsideRootReadme -->";
const string folderIcon = "📁";

var rootPath = Directory.GetCurrentDirectory();
var readmePath = Path.Combine(rootPath, "README.md");
var existingContent = File.ReadAllText(readmePath);
var startIndex = existingContent.IndexOf(startMarker, StringComparison.Ordinal) + startMarker.Length;
var endIndex = existingContent.IndexOf(endMarker, StringComparison.Ordinal);
if (startIndex < 0 || endIndex < 0 || endIndex < startIndex)
{
	Console.Error.WriteLine($"Could not find the expected markers ({string.Join(" & ", [startMarker, endMarker])})in README.md.");
	return 1;
}

var rootInfo = new DirectoryInfo(rootPath);
var rootReadme = ReadFirstNonTitleLine(Path.Combine(rootPath, "README.md"));
var rootNode = new FolderNode(rootInfo.Name, rootReadme ?? string.Empty, hasReadme: rootReadme is not null);

rootNode.Children.AddRange(ScanChildren(rootPath));

var treeLines = new List<string>();
AppendChildren(rootNode.Children, treeLines, "");
if (treeLines[^1].Contains('│'))
{
	treeLines[^1] = treeLines[^1].Replace('│', ' ');
}
if (treeLines[^2].Contains('│'))
{
	treeLines[^2] = treeLines[^2].Replace('│', ' ');
}
if (string.IsNullOrWhiteSpace(treeLines[^1]))
{
	treeLines.RemoveAt(treeLines.Count-1);
}

var asciiTreeView = new StringBuilder();
asciiTreeView.AppendLine("```text");
asciiTreeView.AppendLine(folderIcon);
if (treeLines.Count == 0)
{
	asciiTreeView.AppendLine("(No folders containing README.md were found.)");
}
foreach (var line in treeLines)
{
	asciiTreeView.AppendLine(line);
}
asciiTreeView.AppendLine("```");

var updatedContent = $"{existingContent[..startIndex]}{Environment.NewLine}{asciiTreeView}{existingContent[endIndex..]}";
if (updatedContent == existingContent)
{
	Console.WriteLine($"Already up to date: {readmePath}");
	return 0;
}

File.WriteAllText(readmePath, updatedContent, new UTF8Encoding(false));
Console.WriteLine($"Updated: {readmePath}");

var startInfo = new ProcessStartInfo
{
	FileName = "git",
	WorkingDirectory = Environment.CurrentDirectory,
	UseShellExecute = false,
	RedirectStandardOutput = true,
	RedirectStandardError = true
};
startInfo.ArgumentList.Add("add");
startInfo.ArgumentList.Add("--");
startInfo.ArgumentList.Add(Path.GetRelativePath(Environment.CurrentDirectory, readmePath));

try
{
	using var process = Process.Start(startInfo);
	if (process is null)
	{
		Console.Error.WriteLine("Could not start Git.");
		return 1;
	}

	var stdoutTask = process.StandardOutput.ReadToEndAsync();
	var stderrTask = process.StandardError.ReadToEndAsync();
	await process.WaitForExitAsync();

	var stdout = await stdoutTask;
	var stderr = await stderrTask;
	if (!string.IsNullOrWhiteSpace(stdout)) Console.Write(stdout);
	if (!string.IsNullOrWhiteSpace(stderr)) Console.Error.Write(stderr);

	if (process.ExitCode == 0)
	{
		Console.WriteLine($"Staged: {readmePath}");
	}

	return process.ExitCode;
}
catch (System.ComponentModel.Win32Exception ex)
{
	Console.Error.WriteLine($"Unable to run Git. Is Git installed and on PATH? {ex.Message}");
	return 1;
}

static List<FolderNode> ScanChildren(string parentPath)
{
	var result = new List<FolderNode>();

	IEnumerable<string> directories;
	try
	{
		directories = Directory
			.EnumerateDirectories(parentPath)
			.OrderBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase);
	}
	catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
	{
		Console.Error.WriteLine($"Cannot access directory '{parentPath}': {ex.Message}");
		return result;
	}

	foreach (var directory in directories)
	{
		try
		{
			var isSymlinkOrJunction = (File.GetAttributes(directory) & FileAttributes.ReparsePoint) != 0;
			if (isSymlinkOrJunction)
			{
				// Avoid cycles
				continue;
			}

			var children = ScanChildren(directory);
			var firstNonTitleLine = ReadFirstNonTitleLine(Path.Combine(directory, "README.md"));

			if (firstNonTitleLine is not null)
			{
				var node = new FolderNode(Path.GetFileName(directory), firstNonTitleLine, hasReadme: true);
				node.Children.AddRange(children);
				result.Add(node);
			}
			else
			{
				result.AddRange(children);
			}
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
		{
			Console.Error.WriteLine($"Skipping '{directory}': {ex.Message}");
		}
	}

	return result;
}

static string? ReadFirstNonTitleLine(string readmePath)
{
	if (!File.Exists(readmePath))
	{
		return null;
	}

	try
	{
		using var reader = new StreamReader(readmePath);

		string? line;
		while ((line = reader.ReadLine()) is not null)
		{
			line = line.Trim();

			if (string.IsNullOrWhiteSpace(line))
			{
				continue;
			}

			if (line.StartsWith('#'))
			{
				continue;
			}

			return line;
		}

		return null;
	}
	catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
	{
		Console.Error.WriteLine($"Cannot read '{readmePath}': {ex.Message}");
		return null;
	}
}

static void AppendChildren(IReadOnlyList<FolderNode> children, List<string> lines, string prefix)
{
	if (children.Count == 0)
	{
		return;
	}

	var maxNameLength = children.Max(x => x.Name.Length);

	for (var i = 0; i < children.Count; i++)
	{
		var child = children[i];
		var isFirst = i == 0;
		var isLast = i == children.Count - 1;

		var branch = isLast ? "└── " : "├── ";
		var childPrefix = $"{prefix}{(isLast ? "    " : "│   ")}";

		var description = new FolderDescription(child.ReadmeFirstLine);
		var everythingBeforeDescription = $"{prefix}{branch}{folderIcon} {child.Name}{" ".PadRight(Math.Max(maxNameLength-child.Name.Length+3, 0), ' ')}→ ";
		var horizontalSpacingBeforeExamples = branch.Contains('└')
			? isLast && child.Children.Count != 0
				? Regex.Replace(everythingBeforeDescription.Replace(folderIcon, "│ ").Replace("├", "│"), @"[^│]", " ")
				: Regex.Replace(everythingBeforeDescription.Replace("├", "│"), @"[^│]", " ")
			: branch.Contains('├') && child.Children.Count != 0
				? Regex.Replace(everythingBeforeDescription.Replace(folderIcon, "│ ").Replace("├", "│"), @"[^│]", " ")
				: Regex.Replace(everythingBeforeDescription.Replace("├", "│"), @"[^│]", " ");
		if (description.Examples is null)
		{
			lines.Add($"{everythingBeforeDescription}{description.Description}");
		}
		else
		{
			lines.Add($"{everythingBeforeDescription}{description.Description}");
			lines.Add($"{horizontalSpacingBeforeExamples}· {description.Examples}");
		}

		lines.Add(horizontalSpacingBeforeExamples.TrimEnd());

		AppendChildren(child.Children, lines, childPrefix);
	}
}

class FolderNode(string name, string readmeFirstNonTitleLine, bool hasReadme)
{
	public string Name { get; } = name;
	public string ReadmeFirstLine { get; } = readmeFirstNonTitleLine;
	public bool HasReadme { get; } = hasReadme;
	public List<FolderNode> Children { get; } = [];
}

class FolderDescription
{
	const string SeparatorBetweenDescriptionAndExample = ": ";
	public string Description { get; }
	public string? Examples { get; }
	public FolderDescription(string readmeFirstNonTitleLine)
	{
		var commaIndex = readmeFirstNonTitleLine.IndexOf(": ");
		if (commaIndex == -1)
		{
			Description = readmeFirstNonTitleLine;
		}
		else
		{
			Description = readmeFirstNonTitleLine[..commaIndex].TrimEnd();
			Examples = readmeFirstNonTitleLine[(commaIndex+SeparatorBetweenDescriptionAndExample.Length)..].Trim();
		}
	}
}

