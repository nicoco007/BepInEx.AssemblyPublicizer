using System.CommandLine;
using System.Diagnostics;
using Serilog;

namespace BepInEx.AssemblyPublicizer.Cli;

public sealed class PublicizeCommand : RootCommand
{
    private readonly Argument<FileSystemInfo[]> _input = new Argument<FileSystemInfo[]>("input") { Arity = ArgumentArity.OneOrMore }.AcceptExistingOnly();
    private readonly Option<string?> _output = new Option<string?>("--output", "-o").AcceptLegalFilePathsOnly();
    private readonly Option<PublicizeTarget> _target = new("--target") { Description = "Targets for publicizing", DefaultValueFactory = _ => PublicizeTarget.All };
    private readonly Option<bool> _publicizeCompilerGenerated = new("--publicize-compiler-generated") { Description = "Publicize compiler generated types and members" };
    private readonly Option<bool> _dontAddAttribute = new("--dont-add-attribute") { Description = "Skip injecting OriginalAttributes attribute" };
    private readonly Option<bool> _strip = new("--strip") { Description = "Strips all method bodies by setting them to `throw null;`" };
    private readonly Option<bool> _stripOnly = new("--strip-only") { Description = "Strips without publicizing, equivalent to `--target None --strip`" };
    private readonly Option<bool> _removeReadonly = new("--remove-readonly") { Description = "Remove `readonly` from instance fields" };
    private readonly Option<bool> _overwrite = new("--overwrite", "-f") { Description = "Overwrite existing files instead appending a postfix" };
    private readonly Option<bool> _disableParallel = new("--disable-parallel") { Description = "Don't publicize in parallel" };

    public PublicizeCommand() : base("Publicize given assemblies")
    {
        Add(_input);
        Add(_output);
        Add(_target);
        Add(_publicizeCompilerGenerated);
        Add(_dontAddAttribute);
        Add(_strip);
        Add(_stripOnly);
        Add(_removeReadonly);
        Add(_overwrite);
        Add(_disableParallel);

        SetAction(Handle);
    }

    private void Handle(ParseResult result)
    {
        var input = result.GetRequiredValue(_input);
        var output = result.GetValue(_output);
        var target = result.GetValue(_target);
        var publicizeCompilerGenerated = result.GetValue(_publicizeCompilerGenerated);
        var strip = result.GetValue(_strip);
        var stripOnly = result.GetValue(_stripOnly);
        var removeReadonly = result.GetValue(_removeReadonly);
        var overwrite = result.GetValue(_overwrite);
        var disableParallel = result.GetValue(_disableParallel);

        var assemblies = new List<FileInfo>();

        foreach (var fileSystemInfo in input)
        {
            switch (fileSystemInfo)
            {
                case DirectoryInfo directoryInfo:
                    assemblies.AddRange(directoryInfo.GetFiles("*.dll"));
                    break;
                case FileInfo fileInfo:
                    assemblies.Add(fileInfo);
                    break;
            }
        }

        Log.Information("Publicizing {Count} assemblies {Assemblies}", assemblies.Count, assemblies.Select(x => x.Name));

        var options = new AssemblyPublicizerOptions
        {
            Target = stripOnly ? PublicizeTarget.None : target,
            PublicizeCompilerGenerated = publicizeCompilerGenerated,
            IncludeOriginalAttributesAttribute = false,
            Strip = stripOnly || strip,
            RemoveReadonly = removeReadonly,
        };

        var stopwatch = Stopwatch.StartNew();

        void Publicize(FileInfo fileInfo)
        {
            var outputPath = output ?? fileInfo.DirectoryName!;

            if (Directory.Exists(outputPath) || string.IsNullOrEmpty(Path.GetExtension(outputPath)))
            {
                Directory.CreateDirectory(outputPath);
                outputPath = Path.Combine(outputPath, overwrite ? fileInfo.Name : Path.GetFileNameWithoutExtension(fileInfo.Name) + "-publicized" + Path.GetExtension(fileInfo.Name));
            }
            else if (Path.GetFullPath(outputPath) == fileInfo.FullName)
            {
                Log.Warning("Can't write to {OutputPath} without --overwrite flag", outputPath);
                return;
            }

            AssemblyPublicizer.Publicize(fileInfo.FullName, outputPath, options);
            Log.Information("Publicized {InputPath} -> {OutputPath}", fileInfo.Name, outputPath);
        }

        if (disableParallel || assemblies.Count <= 1)
        {
            assemblies.ForEach(Publicize);
        }
        else
        {
            Parallel.ForEach(assemblies, Publicize);
        }

        stopwatch.Stop();
        Log.Information("Done in {Time}", stopwatch.Elapsed);
    }
}
