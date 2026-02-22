namespace OneWaySync;

public static class DisplayHelp
{
    public static void PrintHelpToConsole()
    {
        Console.WriteLine(
            "This application is used to synchronize two directories with given interval.\n" +
            "First one is source one and second one is destination. It is one way synchronization\n" +
            "Arguments have following order:\n" +
            "source directory path, destination directory path, interval [in seconds], logfile directory path\n" +
            "All directories should exist and interval should contains only digits\n" + 
            "Example app call:\n" +
            ".\\OneWaySync.exe \"C:\\Dir\\Dir2\\source\" \"C:\\Dir\\Dir2\\destination\" 10 \"C:\\Dir\\Dir2\\logDir\\" +
            "\n" +
            "to exit application type 'exit' in terminal console and press enter to confirm"    
        );
    }
}