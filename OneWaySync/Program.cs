using OneWaySync;

var escape = "start";

if (args.Length == 1 && (args[0] == "-h" || args[0] == "--help" || args[0] == "/?"))
{
    DisplayHelp.PrintHelpToConsole();
}
else
{
    var task = new SyncTask(args[2], args[0], args[1], args[3]);
    task.Start();
    while (escape != "exit")
    {
        escape = Console.ReadLine();
        if (escape == "exit")
        {
            await task.StopAsync();
        }
    }
}