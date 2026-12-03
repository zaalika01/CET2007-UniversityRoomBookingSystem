using System;
using System.IO;

namespace RoomBooking.Logging
{
    // SINGLETON pattern: only one Logger object is ever made,
    // so all classes write to the same booking_log.txt file.
    public class Logger
    {
        private static Logger instance;   // the only Logger object
        private string logPath;

        // the constructor is private, so nobody can write "new Logger()"
        private Logger()
        {
            logPath = Path.Combine(AppContext.BaseDirectory, "Data", "booking_log.txt");
        }

        // everyone gets the same object from this property
        public static Logger Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new Logger();
                }
                return instance;
            }
        }

        public string LogPath
        {
            get { return logPath; }
        }

        // the tests use this so they write to a temp file and not the real log
        public void SetLogPath(string path)
        {
            logPath = path;
        }

        // writes one line with the date and time at the end of the TXT file
        public void Log(string message)
        {
            try
            {
                string folder = Path.GetDirectoryName(logPath);
                if (!string.IsNullOrEmpty(folder))
                {
                    Directory.CreateDirectory(folder);
                }
                string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " | " + message;
                File.AppendAllText(logPath, line + Environment.NewLine);
            }
            catch (IOException ex)
            {
                Console.WriteLine("Warning: the log file could not be written (" + ex.Message + ")");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine("Warning: no permission to write the log file (" + ex.Message + ")");
            }
        }
    }
}
