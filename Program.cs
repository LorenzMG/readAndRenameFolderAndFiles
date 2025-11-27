using System.Text.Json;


string directoryToScan;
string outputPath;


if (args != null && args.Length == 2)
{
    directoryToScan = args[1];

    outputPath = $"{directoryToScan}mapping.json";

    if(Directory.Exists(directoryToScan))
        Console.WriteLine($"Scanning directory: {directoryToScan}");
    else
    {
        Console.WriteLine($"Directory does not exist: {directoryToScan}");
        return;
    }

    if (args[0] == "r")
        Read(directoryToScan);
    else if (args[0] == "c")
        Change(directoryToScan);
    else
        ShowMessageArgsNotValid();

}
else
    ShowMessageArgsNotValid();

void ShowMessageArgsNotValid()
{
    Console.WriteLine("Invalid argument. Use 'r' to read or 'c' to change.");
}
void Read(string pathToScan)
    {

        List<DirectoriesMapping> mapping;
        mapping = new List<DirectoriesMapping>();


        ReadFoldersNames(mapping, pathToScan);
        SaveMappingToFile(mapping);
    }

void Change(string pathToScan)
{

    TextReader reader;
    string jsonFormat;
    List<DirectoriesMapping> mappingFromFile;

    reader = File.OpenText(outputPath);
    jsonFormat = reader.ReadToEnd();
    reader.Close();
    mappingFromFile = JsonSerializer.Deserialize<List<DirectoriesMapping>>(jsonFormat)!;

    ChangeNameDirectory(mappingFromFile, pathToScan);
}
void ChangeNameDirectory(List<DirectoriesMapping> mappingFromFile, string pathToScan)
{
    string pathCurrent;
    string pathNew;

    foreach (var dirMapping in mappingFromFile)
    {
        pathCurrent = Path.Combine(pathToScan, dirMapping.DirectoryName);

        if (dirMapping.Childs.Count > 0)
            ChangeNameDirectory(dirMapping.Childs, pathCurrent);

        pathNew = Path.Combine(pathToScan, dirMapping.NewDirectoryName);

        foreach (var fileMapping in dirMapping.Files)
        {
            string fileCurrent = fileMapping.FileName;
            string fileNew = Path.Combine(pathCurrent, Path.GetFileName(fileMapping.NewFileName));
            if (File.Exists(fileCurrent) && !string.IsNullOrEmpty(fileMapping.NewFileName))
            {
                File.Move(fileCurrent, fileNew);
                Console.WriteLine($"Renamed: {fileCurrent} to {fileNew}");
            }
        }

        if (Directory.Exists(pathCurrent) && !string.IsNullOrEmpty(dirMapping.NewDirectoryName))
        {
            Directory.Move(pathCurrent, pathNew);
            Console.WriteLine($"Renamed: {pathCurrent} to {pathNew}");
        }


    }
}

void ReadFoldersNames(List<DirectoriesMapping> mapping, string path, int level = 0, string root = "root")
{

    string nameFolder;
    string[] directories;
    DirectoriesMapping currentDirectory;
    List<DirectoriesMapping> mappingChilds = new();

    directories = Directory.GetDirectories(path, "*", SearchOption.TopDirectoryOnly);
    level++;

    foreach (var dir in directories)
    {
        nameFolder = Path.GetFileName(dir);
        currentDirectory = new DirectoriesMapping() { DirectoryName = nameFolder, Level = level };

        ReadFoldersNames(mappingChilds, dir, level, nameFolder);

        currentDirectory.Childs = mappingChilds;
        currentDirectory.Files = Directory.GetFiles(dir, "*.cs", SearchOption.TopDirectoryOnly)
            .Select(f => new FileMapping() { FileName = f, Level = level }).ToList();
        mapping.Add(currentDirectory);
        mappingChilds = new();

    }

    level--;

}
void SaveMappingToFile(List<DirectoriesMapping> mapping)
{

    string jsonFormat;
    TextWriter writer;
    JsonSerializerOptions options;

    options = new JsonSerializerOptions { WriteIndented = true };
    jsonFormat = JsonSerializer.Serialize(mapping, options);

    writer = File.CreateText(outputPath);
    writer.Write(jsonFormat);
    writer.Flush();
    writer.Close();

    Console.WriteLine(jsonFormat);

}

class DirectoriesMapping
{
    public string DirectoryName { get; set; } = string.Empty;
    public string NewDirectoryName { get; set; } = string.Empty;
    public int Level { get; set; }
    public List<DirectoriesMapping> Childs { get; set; } = new List<DirectoriesMapping>();
    public List<FileMapping> Files { get; set; } = new List<FileMapping>();
}

class FileMapping
{
    public string FileName { get; set; } = string.Empty;
    public string NewFileName { get; set; } = string.Empty;
    public int Level { get; set; }
}

