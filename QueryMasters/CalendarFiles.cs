using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

// ============================================================================
// (c) Sandy Bultena 2018
// * Released under the GNU General Public License
// ============================================================================

namespace Calendar
{

    /// <summary>
    /// CalendarFiles class is used to manage the files used in the Calendar project.
    /// </summary>
    /// <remarks>
    /// This class does not need to be instantiated. All methods are static and are primarily 
    /// used internally by <see cref="Categories"/>, <see cref="Events"/>, and <see cref="HomeCalendar"/> 
    /// to help validate file paths.
    /// </remarks>
    public class CalendarFiles
    {
        private static String DefaultSavePath = @"Calendar\";
        private static String DefaultAppData = @"%USERPROFILE%\AppData\Local\";

        // ====================================================================
        // verify that the name of the file, or set the default file, and 
        // is it readable?
        // throws System.IO.FileNotFoundException if file does not exist
        // ====================================================================

        /// <summary>
        /// Verifies that the file exists and is readable, or uses a default file name if none is provided.
        /// </summary>
        /// <param name="FilePath">The path to the file to verify. If null, the method uses the default file name in the application's AppData
        /// directory.</param>
        /// <param name="DefaultFileName">The default file name to use if <paramref name="FilePath"/> is null.</param>
        /// <returns>The full path to the verified file.</returns>
        /// <exception cref="FileNotFoundException">Thrown if the specified file does not exist at the resolved path.</exception>
        /// <example>
        /// <code>
        /// <![CDATA[
        /// try
        /// {
        ///     string path = CalendarFiles.VerifyReadFromFileName(@"C:\MyCalendars\test.calendar", "default.calendar");
        ///     Console.WriteLine(path);
        ///     
        ///     string defaultPath = CalendarFiles.VerifyReadFromFileName(null, "default.calendar");
        ///     Console.WriteLine($"Default path: {defaultPath}");
        /// }
        /// catch (FileNotFoundException ex)
        /// {
        ///     Console.WriteLine($"File not found: {ex.Message}");
        /// }
        /// ]]>
        /// </code>
        /// </example>
        public static String VerifyReadFromFileName(String? FilePath, String DefaultFileName)
        {

            // ---------------------------------------------------------------
            // if file path is not defined, use the default one in AppData
            // ---------------------------------------------------------------
            if (FilePath == null)
            {
                FilePath = Environment.ExpandEnvironmentVariables(DefaultAppData + DefaultSavePath + DefaultFileName);
            }

            // -----------------------s----------------------------------------
            // does FilePath exist?
            // ---------------------------------------------------------------
            if (!File.Exists(FilePath))
            {
                throw new FileNotFoundException("ReadFromFileException: FilePath (" + FilePath + ") does not exist");
            }

            // ----------------------------------------------------------------
            // valid path
            // ----------------------------------------------------------------
            return FilePath;

        }

        // ====================================================================
        // verify that the name of the file, or set the default file, and 
        // is it writable
        // ====================================================================

        /// <summary>
        /// Verifies that the file path is valid and writable, or uses a default file path if none is provided.
        /// </summary>
        /// <remarks>If <paramref name="FilePath"/> is null, the method creates the necessary application
        /// data directories if they do not already exist. 
        /// </remarks>
        /// <param name="FilePath">The path of the file to verify for write access. If null, a default file path is generated in the
        /// application's data directory.</param>
        /// <param name="DefaultFileName">The default file name to use if <paramref name="FilePath"/> is null. Cannot be null.</param>
        /// <returns>A string containing a valid, writable file path. otherwise if <paramref name="FilePath"/> is null, the returned path
        /// becomes the app's data directory.</returns>
        /// <exception cref="Exception">Thrown when the specified directory does not exist</exception>
        /// <example>
        /// <code>
        /// <![CDATA[
        /// try
        /// {
        ///     string path = CalendarFiles.VerifyWriteToFileName("{PathToFile}\output.calendar", "default.calendar");
        ///     Console.WriteLine(path);
        ///     
        ///     string defaultPath = CalendarFiles.VerifyWriteToFileName(null, "default.calendar");
        ///     Console.WriteLine($"Default save path: {defaultPath}");
        /// }
        /// catch (Exception ex)
        /// {
        ///     Console.WriteLine($"Error: {ex.Message}");
        /// }
        /// ]]>
        /// </code>
        /// </example>
        public static String VerifyWriteToFileName(String? FilePath, String DefaultFileName)
        {
            // ---------------------------------------------------------------
            // if the directory for the path was not specified, then use standard application data
            // directory
            // ---------------------------------------------------------------
            if (FilePath == null)
            {
                // create the default appdata directory if it does not already exist
                String tmp = Environment.ExpandEnvironmentVariables(DefaultAppData);
                if (!Directory.Exists(tmp))
                {
                    Directory.CreateDirectory(tmp);
                }

                // create the default Calendar directory in the appdirectory if it does not already exist
                tmp = Environment.ExpandEnvironmentVariables(DefaultAppData + DefaultSavePath);
                if (!Directory.Exists(tmp))
                {
                    Directory.CreateDirectory(tmp);
                }

                FilePath = Environment.ExpandEnvironmentVariables(DefaultAppData + DefaultSavePath + DefaultFileName);
            }

            // ---------------------------------------------------------------
            // does directory where you want to save the file exist?
            // ... this is possible if the user is specifying the file path
            // ---------------------------------------------------------------
            String? folder = Path.GetDirectoryName(FilePath);
            String delme = Path.GetFullPath(FilePath);
            if (!Directory.Exists(folder))
            {
                throw new Exception("SaveToFileException: FilePath (" + FilePath + ") does not exist");
            }

            // ---------------------------------------------------------------
            // can we write to it?
            // ---------------------------------------------------------------
            if (File.Exists(FilePath))
            {
                FileAttributes fileAttr = File.GetAttributes(FilePath);
                if ((fileAttr & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
                {
                    throw new Exception("SaveToFileException:  FilePath(" + FilePath + ") is read only");
                }
            }

            // ---------------------------------------------------------------
            // valid file path
            // ---------------------------------------------------------------
            return FilePath;

        }



    }
}
