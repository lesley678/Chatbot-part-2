using System;
using System.IO;
using System.Text;
using System.Windows;

namespace Chatbox
{
    public class FileManager
    {
        private StringBuilder chatLog = new StringBuilder();

        // Add messages to log
        public void AddMessage(string sender, string message)
        {
            chatLog.AppendLine(
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {sender}: {message}"
            );
        }

        // Save chat log to text file
        public void SaveChat()
        {
            try
            {
                File.WriteAllText("chat_log.txt", chatLog.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving file: " + ex.Message);
            }
        }
    }
}
