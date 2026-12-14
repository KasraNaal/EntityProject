using EntityProject.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

namespace EntityProject.Application.UserManagment;

public class ExceptionLogService(IExceptionLogDataAccess exceptionLogDataAccess) : IExceptionLogService
{
    public void LogException(Log exceptionLog)
    {
        var log = new Log
        (
            exceptionLog.ExceptionType,
            exceptionLog.Message,
            exceptionLog.StackTrace,
            DateTime.UtcNow
        );

        exceptionLogDataAccess.Create(log);
    }

    public List<Log> GetAllLogs()
    {
        return exceptionLogDataAccess.GetAll();
    }

    private readonly string _logFolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Errors");

    public int SyncFileLogToDatabase()
    {
        if (!Directory.Exists(_logFolderPath))
            return 0;

        string[] logFiles = Directory.GetFiles(_logFolderPath, "*.txt");
        int syncedCount = 0;

        foreach (string filePath in logFiles)
        {
            try
            {
                string content = File.ReadAllText(filePath);
                Log parsedLog = ParseToLog(content);

                if (parsedLog is not null)
                {
                    exceptionLogDataAccess.Create(parsedLog);

                    File.Delete(filePath);
                    syncedCount++;
                }
            }
            catch
            {
                continue;
            }
        }

        return syncedCount;
    }



    private Log ParseToLog(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return null;

        var match = Regex.Match(
            content,
            @"Date:\s*(?<date>[^\r\n]+)\s*Exception Type:\s*(?<type>[^\r\n]+)\s*Message:\s*(?<message>.*?)\s*StackTrace:\s*(?<stack>.*)",
            RegexOptions.Singleline
            );

        if (!match.Success)
            return null;

        string rawData = match.Groups["data"].Value.Trim();
        DateTime logCreateAt;

        if (!DateTime.TryParseExact(rawData, "yyyy-MM-dd_HH-mm-ss-fff", CultureInfo.InvariantCulture, DateTimeStyles.None, out logCreateAt))
        {
            logCreateAt = DateTime.Now;
        }

        string exceptionType = match.Groups["type"].Value.Trim();
        string message = match.Groups["message"].Value.Trim();
        string stackTrace = match.Groups["stach"].Value.Trim();
        DateTime createdAt = logCreateAt;

        return new Log(exceptionType, message, stackTrace, createdAt);
    }
}
