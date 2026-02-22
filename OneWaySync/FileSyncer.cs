namespace OneWaySync;

using System.Security.Cryptography;

public static class FileSyncer
{
    private static byte[] ComputeMd5(string filePath)
    {
        using (FileStream stream = File.OpenRead(filePath)) //open file
        using (MD5 md5 = MD5.Create())
        {
            byte[] chunk = new byte[4096]; //read in 4KB smaller portion in order to not load too much at once
            int bytesRead;
            while ((bytesRead = stream.Read(chunk, 0, chunk.Length)) > 0)
            {
                md5.TransformBlock(chunk, 0, bytesRead, null, 0);//hash calculation
            }
            md5.TransformFinalBlock(new byte[0], 0, 0); //hash finalization
            byte[] fileHashBytes = md5.Hash;

            return fileHashBytes; //return MD5 hash
        }
    }

    private static List<Tuple<string, string, string>> CreateHashList(string[] fileList)
    {
        var hashList = new List<Tuple<string, string, string>> {};
        foreach (var filePath in fileList) // iterate over file list
        {
            var hashMd5 = Convert.ToHexString(ComputeMd5(filePath)); // MD5 hash calculation
            hashList.Add(Tuple.Create(Path.GetFileName(filePath), filePath, hashMd5)); 
            // save MD5 hash in list of tuple with additional info of file name and file path
        }
        return hashList;
    }
    private static string CopyOverwriteDeleteFile(List<Tuple<string, string, string>> replicaFileListParams, 
        string [] inputFileList, string destinationDirectory)
    {
        var localLogfileData = "";
        foreach (var filePath in inputFileList)
        {
            var hashMd5 = Convert.ToHexString(ComputeMd5(filePath)); // MD5 hash calculation
            var tempTuple = Tuple.Create(Path.GetFileName(filePath), filePath, hashMd5); 
            // save MD5 hash in list of tuple with additional info of file name and file path
            var index = replicaFileListParams.FindIndex(x => x.Item1 == tempTuple.Item1);
            // check if file from source direct is already in destination directory, use filename for it
            if (index == -1) // if file do not exist in destination directory copy it and add info to log
            {
                File.Copy(filePath,Path.Combine(destinationDirectory,Path.GetFileName(filePath)), false);
                localLogfileData = localLogfileData + Path.GetFileName(filePath) + " Copied to destination directory.\n";
            }
            else if (replicaFileListParams[index].Item3 != tempTuple.Item3) // if file exist but differ overwrite and add info to log 
            {
                File.Copy(filePath,Path.Combine(destinationDirectory,Path.GetFileName(filePath)), true);
                replicaFileListParams.RemoveAt(index); // remove overwritten file from destination list used for delete
                localLogfileData = localLogfileData + Path.GetFileName(filePath) + " Overwritten in destination directory.\n";
            }
            else
            {
                replicaFileListParams.RemoveAt(index); // to avoid deletion of not changed files
            }

        }
        // delete files in destination folder which do not exist anymore in source directory
        if (replicaFileListParams.Count > 0)
        {
            foreach (var file in replicaFileListParams)
            {
                File.Delete(Path.Combine(destinationDirectory, file.Item1));
                localLogfileData = localLogfileData + file.Item1 
                                                    + " Deleted from destination directory - do not exist any more in source directory.\n";
            }
        }
        
        return localLogfileData.Length < 1 ? "Directories are identical.\n":localLogfileData;
    }

    private static void SaveInLogFileWithConsolePrint(string logfilePath, string logfileData)
    {
        Console.WriteLine(logfileData);
        File.AppendAllText(Path.Combine(logfilePath, "logfile.txt"), logfileData);
    }
    private static List<string> GetDirectoriesList(string inputPath)
    {
        // function return
        var localList = new List<string>();
        var inputDirectories = Directory.GetDirectories(inputPath, "*.*", SearchOption.AllDirectories);
        foreach (var inputDirectory in inputDirectories)
        {
            Console.Write(inputDirectory+"\n");
            localList.Add(inputDirectory.Replace(inputPath, ""));
        }
        return localList;
    }

    public static void OneWaySyncDirectory(string inputSourceDirectory, string outputDestinationDirectory, string logfilePath)
    {
        var sourceDirectoryList = GetDirectoriesList(inputSourceDirectory);
        var outputDirectoryList = GetDirectoriesList(outputDestinationDirectory);
        var deleteDir = outputDirectoryList.Except(sourceDirectoryList).ToList();
        var createDir = sourceDirectoryList.Except(outputDirectoryList).ToList();
        var updateDir = sourceDirectoryList.Except(createDir).ToList();
        deleteDir.Sort();
        createDir.Sort();
        updateDir.Sort();

        if (deleteDir.Count > 0) // directory do not exist in source path, delete them
        {
            foreach (var directory in deleteDir)
            {
                if (Directory.Exists(outputDestinationDirectory + directory))
                {
                    Directory.Delete(outputDestinationDirectory + directory, true);
                    var logfileData = 
                        DateTime.Now + " Log Starts\nDirectory: " + outputDestinationDirectory + directory 
                        + " was deleted because do not exist in source directory\nLog Ends\n";
                    SaveInLogFileWithConsolePrint(logfilePath, logfileData);
                }
            }
        }

        if (createDir.Count > 0) // create directory in destination path and sync all files
        {
            foreach (var directory in createDir)
            {
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(outputDestinationDirectory + directory);
                    OneWaySync(inputSourceDirectory + directory,
                        outputDestinationDirectory + directory, logfilePath,
                        "Directory was created in destination Path." + directory + "\n");
                }
            }
        }

        if (updateDir.Count > 0) // directory exist in destination path sync all files
        {
            foreach (var directory in updateDir)
            {
                OneWaySync(inputSourceDirectory + directory,
                    outputDestinationDirectory + directory, logfilePath);
            }
        }
        OneWaySync(inputSourceDirectory,outputDestinationDirectory,logfilePath);
        // sync files in main given directories
    }
    
    public static void OneWaySync (string inputSourceDirectory, string outputDestinationDirectory, string logFileDestinationDirectory, string optionalLog="")
    {
        var inputFileList = Directory.GetFiles (inputSourceDirectory);
        var replicaFileList = Directory.GetFiles (outputDestinationDirectory);
    
        var outputFileListParams = CreateHashList(replicaFileList);
        var logfileData = 
            DateTime.Now + " Log Starts\nSource Directory: " + inputSourceDirectory + "\nDestination Directory: " 
            + outputDestinationDirectory + "\n" 
            + CopyOverwriteDeleteFile(outputFileListParams, inputFileList, outputDestinationDirectory) 
            + optionalLog + "Log Ends\n";
        SaveInLogFileWithConsolePrint(logFileDestinationDirectory, logfileData);
    }
    
    public static bool IsDigitsOnly(string stringNumber)
    {
        // check if string contains only digits
        foreach (char x in stringNumber)
        {
            if (x < '0' || x > '9')
                return false;
        }
        return true;
    }
}