namespace OneWaySync;

public class SyncTask
{
    
    private Task? _timerTask;
    private readonly PeriodicTimer _timer;
    private readonly CancellationTokenSource _cancelToken = new();
    private readonly string _inPath;
    private readonly string _outPath;
    private readonly string _logPath;

    public SyncTask(string interval, string inputPath, string outputPath, string logFilePath)
    {
        _inPath = inputPath;
        _outPath = outputPath;
        _logPath = logFilePath;
        if (!Directory.Exists(_inPath) || !Directory.Exists(_outPath) || !Directory.Exists(_logPath) || !FileSyncer.IsDigitsOnly(interval))
        {
            // check if arguments are ok
            Console.WriteLine("Input arguments are not OK look in help");
            Environment.Exit(1);
        }
        _timer = new PeriodicTimer(TimeSpan.FromSeconds(Convert.ToInt32(interval)));
    }

    public void Start()
    {
        _timerTask = CopyFileAsync();
    }

    private async Task CopyFileAsync()
    {
        do
        {
            FileSyncer.OneWaySync(_inPath, _outPath, _logPath);
            // function above sync only files without subdirectories to sync also subdirectories use commented function below 
            // and comment out function above.
            //FileSyncer.OneWaySyncDirectory(_inPath, _outPath, _logPath);
        } while (await _timer.WaitForNextTickAsync(_cancelToken.Token));

    }

    public async Task StopAsync()
    {
        // cancel token
        if (_timerTask is null)
        {
            return;
        }
        await _cancelToken.CancelAsync();
        _cancelToken.Dispose();
    }
}