using System.CommandLine;
using BepInEx.AssemblyPublicizer.Cli;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .CreateLogger();

try
{
    return await new PublicizeCommand()
        .Parse(args)
        .InvokeAsync(new InvocationConfiguration { EnableDefaultExceptionHandler = false });
}
catch (Exception ex)
{
    Log.Fatal(ex, "Exception, cannot continue!");
    return -1;
}
finally
{
    Log.CloseAndFlush();
}
