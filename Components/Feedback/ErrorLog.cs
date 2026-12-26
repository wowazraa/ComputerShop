// FILE:     Components/Feedback/ErrorLog.cs
// PURPOSE:  Last safety net for errors nobody expected. Tells the user what
//           happened and writes the technical part to a file for the team:
//           %LOCALAPPDATA%\ComputerShop\errors.txt
// USED BY:  Program.cs

using System;
using System.IO;
using System.Windows.Forms;

namespace ComputerShop
{
    internal static class ErrorLog
    {
        public static void Show(Exception error)
        {
            string file = Path.Combine(Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
                "ComputerShop", "errors.txt");

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(file));
                File.AppendAllText(file, DateTime.Now + Environment.NewLine +
                    error + Environment.NewLine + Environment.NewLine);
            }
            catch (Exception ex) when (ex is IOException ||
                                       ex is UnauthorizedAccessException)
            {
                // The message below is still shown.
            }

            // The normal Windows box: our own window could be the problem.
            MessageBox.Show(DbErrors.Describe(error) +
                "\n\nDetails for the team are in " + file,
                "Computer Shop | Something went wrong",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
