# RenameFolderAndFileNames

## Overview

`RenameFolderAndFileNames` is a small .NET console tool that:

- Scans a directory tree and produces a JSON mapping of folders and `.cs` files (`read` mode).
- Applies renames described in that JSON mapping (`change` mode).

The main source is `Program.cs` in the repository root.

## Requirements

- .NET 10 SDK
- C# 14

## Build and run

From the project directory run (example):

- Using `dotnet run` during development:

```
dotnet run -- r "D:\RenameFolderAndFileNames\Test"
```

- Or, after publishing/compiling, run the produced executable:

```
RenameFolderAndFileNames.exe r "C:\path\to\target"
```

Arguments: `program.exe <mode> <directory>`

- `<mode>`: `r` = read mapping, `c` = apply changes
- `<directory>`: root directory to operate on

## What `r` (read) does

- Recursively enumerates subdirectories and collects for each folder:
  - `DirectoryName` (folder name)
  - `Level` (depth from the supplied root)
  - `Files` — `.cs` files found in the folder (full paths)
- Writes a pretty-printed JSON mapping file named `mapping.json` next to the target directory (see notes).

Example command to generate mapping:

```
program.exe r "C:\Projects\MyApp"
```

This creates a mapping file at `C:\Projects\MyAppmapping.json` in the current code; recommended fix is shown in "Notes".

## What `c` (change) does

- Reads the mapping file and deserializes it to `List<DirectoriesMapping>`.
- Walks the mapping and for any entry with non-empty `NewDirectoryName` or `FileMapping.NewFileName` will attempt to rename/move the directory or file accordingly.
- Logs each rename to console.

Example command to apply changes:

```
program.exe c "C:\Projects\MyApp"
```

## Mapping JSON structure

Top-level is an array of `DirectoriesMapping` objects. Each object contains:

- `DirectoryName`: string — original folder name
- `NewDirectoryName`: string — desired new folder name (optional)
- `Level`: int — depth
- `Childs`: array of nested `DirectoriesMapping`
- `Files`: array of `FileMapping` where each `FileMapping` has:
  - `FileName` (original full path)
  - `NewFileName` (new file name or path)
  - `Level`

### Example mapping (pretty-printed)

```json
[
  {
    "DirectoryName": "Src",
    "NewDirectoryName": "",
    "Level": 1,
    "Childs": [
      {
        "DirectoryName": "Controllers",
        "NewDirectoryName": "ApiControllers",
        "Level": 2,
        "Childs": [],
        "Files": [
          {
            "FileName": "C:\\Projects\\MyApp\\Src\\Controllers\\HomeController.cs",
            "NewFileName": "HomeControllerRenamed.cs",
            "Level": 2
          }
        ]
      }
    ],
    "Files": []
  }
]
```

If you set `NewDirectoryName` for `Controllers` and `NewFileName` for the file and then run in `c` mode, the program will move the file and then move the directory.

## Notes and caveats

- The code currently constructs the mapping file path as:

```csharp
outputPath = $"{directoryToScan}mapping.json";
```

If `directoryToScan` does not end with a separator this results in a broken path (for example `C:\pathmapping.json`). Prefer:

```csharp
outputPath = Path.Combine(directoryToScan, "mapping.json");
```

- `FileMapping.FileName` stores full paths. `Change` uses those values as source paths. If `NewFileName` contains a full path the destination will be constructed incorrectly. Normalize `NewFileName` values to be file names or use full destination paths consistently.

- There is no conflict handling or backup. If a destination file or directory exists, `File.Move`/`Directory.Move` will throw. Test on a copy or enable a dry-run before applying changes.

- No validation for invalid filename characters is performed.

## Recommended improvements

- Use `Path.Combine` for `outputPath`.
- Add a `--dry-run` option to print planned renames without executing them.
- Add validation and collision detection before renaming.
- Optionally add a backup/undo mechanism or log of original paths.

## Contact

Inspect and modify `Program.cs` to customize behavior or to add safety checks and extra options.