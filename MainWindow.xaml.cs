
using System;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using NAudio.Wave;

namespace Chatbox
{
    public partial class MainWindow : Window
    {
        ChatbotLogic bot = new ChatbotLogic();

        StringBuilder chatLog = new StringBuilder();

        private bool waitingForName = true;

        public MainWindow()
        {
            InitializeComponent();

            PlayGreeting();

            ShowLogo();

            AppendToChat("Bot: Hello ");
            AppendToChat("Bot: What is your name?");
        }

        private void ShowLogo()
        {
            string logo = @"
   __      _               __        _
  / _|   | |_   _ _ _| _ )  _ | |_
 | |  | | | | '_ \ / _ \ '_|  _ \ / _ \| _|
 | |_| || | |_) |  __/ |  | |_) | (_) | |_
  \__, ||_.__/ \___|_|  |____/ \___/ \__|
     |_|
";

            AppendToChat(logo);

            AppendToChat("Welcome to Cybersecurity Awareness Bot");
        }

        private void PlayGreeting()
        {
            try
            {
                string audioPath =
                    @"C:\Users\Student\source\repos\Chatbot part 2\Chatbot part 2\bin\Debug\net10.0-windows\welcome.wav";

                AudioFileReader audio =
                    new AudioFileReader(audioPath);

                WaveOutEvent output =
                    new WaveOutEvent();

                output.Init(audio);

                output.Play();
            }
            catch
            {
                MessageBox.Show(
                    "Audio file could not be played.");
            }
        }

        private void btnSend_Click(
            object sender,
            RoutedEventArgs e)
        {
            TextRange textRange =
                new TextRange(
                    rtbInput.Document.ContentStart,
                    rtbInput.Document.ContentEnd);

            string userMessage =
                textRange.Text.Trim();

            if (string.IsNullOrEmpty(userMessage))
                return;

            AppendToChat("You: " + userMessage);

            // SAVE AND EXIT
            if (userMessage.ToLower() == "exit" ||
                userMessage.ToLower() == "quit")
            {
                AppendToChat(
                    "Bot: It was nice chatting with you ");

                MessageBoxResult result =
                    MessageBox.Show(
                        "Would you like to save your chat before exiting?",
                        "Save Chat",
                        MessageBoxButton.YesNoCancel,
                        MessageBoxImage.Question);

                // YES
                if (result == MessageBoxResult.Yes)
                {
                    File.WriteAllText(
                        "chat_log.txt",
                        chatLog.ToString());

                    MessageBox.Show(
                        "Chat saved successfully.\n\nIt was nice chatting with you ",
                        "Goodbye",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    Application.Current.Shutdown();
                }

                // NO
                else if (result == MessageBoxResult.No)
                {
                    MessageBox.Show(
                        "It was nice chatting with you !",
                        "Goodbye",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    Application.Current.Shutdown();
                }

                // CANCEL
                return;
            }

            // FIRST MESSAGE = USER NAME
            if (waitingForName)
            {
                bot.SetUserName(userMessage);

                AppendToChat(
                    $"Bot: Nice to meet you, {userMessage} !");

                AppendToChat(
                    "Bot: You can ask me about:");

                AppendToChat(
                    "• Password safety");

                AppendToChat(
                    "• Phishing scams");

                AppendToChat(
                    "• Online privacy");

                AppendToChat(
                    "• Cyber scams");

                AppendToChat(
                    "• Internet safety tips");

                waitingForName = false;
            }
            else
            {
                string botResponse =
                    bot.Process(userMessage);

                AppendToChat(
                    "Bot: " + botResponse);

                // SAVE TO CHAT LOG
                chatLog.AppendLine(
                    "You: " + userMessage);

                chatLog.AppendLine(
                    "Bot: " + botResponse);
            }

            // CLEAR INPUT
            rtbInput.Document.Blocks.Clear();
        }

        private void AppendToChat(string message)
        {
            Paragraph paragraph =
                new Paragraph();

            Run run =
                new Run(message);

            // USER COLOR
            if (message.StartsWith("You:"))
            {
                run.Foreground =
                    Brushes.LightBlue;
            }
            else
            {
                run.Foreground =
                    Brushes.White;
            }

            paragraph.Inlines.Add(run);

            paragraph.Margin =
                new Thickness(0, 5, 0, 5);

            paragraph.FontSize = 16;

            rtbChat.Document.Blocks.Add(
                paragraph);

            // SEPARATOR LINE
            Paragraph line =
                new Paragraph(
                    new Run(
                        "────────────────────────────────────────"));

            line.Foreground =
                Brushes.Gray;

            line.FontSize = 12;

            line.Margin =
                new Thickness(0, 0, 0, 5);

            rtbChat.Document.Blocks.Add(
                line);

            // AUTO SCROLL
            rtbChat.ScrollToEnd();
        }

        private void btnSave_Click(
            object sender,
            RoutedEventArgs e)
        {
            File.WriteAllText(
                "chat_log.txt",
                chatLog.ToString());

            MessageBox.Show(
                "Chat saved successfully.",
                "Saved",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        // PRESS ENTER TO SEND
        private void rtbInput_KeyDown(
            object sender,
            KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                btnSend_Click(sender, e);
            }
        }
    }
}

