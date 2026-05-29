
using System;
using System.Collections.Generic;

namespace Chatbox
{
    public delegate string ResponseHandler(
        string message);

    public class ChatbotLogic
    {
        private Dictionary<string,
            List<string>> responses;

        private string userName = "";

        private string lastTopic = "";

        private Random rand =
            new Random();

        public ChatbotLogic()
        {
            responses =
                new Dictionary<string,
                List<string>>()
            {
                {
                    "password",

                    new List<string>
                    {
                        "Using strong and unique passwords is one of the best ways to secure your accounts.",

                        "Avoid reusing passwords across multiple websites or apps.",

                        "A password manager can help you generate and store secure passwords safely."
                    }
                },

                {
                    "phishing",

                    new List<string>
                    {
                        "Phishing attacks often try to create urgency or fear to trick users.",

                        "Always verify links and sender addresses before clicking.",

                        "Never share passwords or banking details through suspicious emails."
                    }
                },

                {
                    "scam",

                    new List<string>
                    {
                        "Online scams often pretend to be trusted organisations.",

                        "Never share OTP codes or sensitive information with strangers.",

                        "If an offer seems too good to be true, it is usually a scam."
                    }
                },

                {
                    "privacy",

                    new List<string>
                    {
                        "Reviewing privacy settings regularly helps protect your information.",

                        "Avoid sharing too much personal information online.",

                        "Limiting app permissions improves your online privacy."
                    }
                }
            };
        }

        public void SetUserName(string name)
        {
            userName = name;
        }

        public string Process(string input)
        {
            ResponseHandler handler =
                Analyze;

            return handler(input.ToLower());
        }

        private string Analyze(string input)
        {
            string empathy =
                DetectSentiment(input);

            // TELL ME MORE
            if (input.Contains("tell me more")
                && lastTopic != "")
            {
                return empathy +
                    GetRandom(lastTopic);
            }

            // FIND TOPIC
            foreach (var key in responses.Keys)
            {
                if (input.Contains(key))
                {
                    lastTopic = key;

                    return empathy +
                        GetRandom(key);
                }
            }

            return empathy +
                GetFallback();
        }

        private string DetectSentiment(
            string input)
        {
            input = input.ToLower();

            // WORRIED
            if (input.Contains("worried") ||
                input.Contains("anxious") ||
                input.Contains("nervous"))
            {
                return
                    "I understand your concern. Cybersecurity threats can feel overwhelming, but staying informed helps you stay protected. ";
            }

            // SCARED
            if (input.Contains("scared") ||
                input.Contains("afraid"))
            {
                return
                    "It is understandable to feel uneasy about online threats. Taking precautions can greatly improve your online safety. ";
            }

            // CONFUSED
            if (input.Contains("confused") ||
                input.Contains("unsure"))
            {
                return
                    "No problem. Cybersecurity can sometimes be confusing, but I will explain it clearly. ";
            }

            // FRUSTRATED
            if (input.Contains("frustrated") ||
                input.Contains("angry"))
            {
                return
                    "I understand this situation can be frustrating. Let’s work through it together. ";
            }

            // HAPPY
            if (input.Contains("happy") ||
                input.Contains("good"))
            {
                return
                    "I’m glad to hear that. Staying informed about cybersecurity is always a good step. ";
            }

            return "";
        }

        private string GetRandom(string topic)
        {
            var list =
                responses[topic];

            return
                (userName == ""
                ? ""
                : userName + ", ")

                + list[rand.Next(list.Count)];
        }

        private string GetFallback()
        {
            string[] fallback =
            {
                "Please ask about passwords, phishing, scams, or privacy.",

                "I can help you learn how to stay safe online.",

                "Try asking me about cybersecurity topics."
            };

            return fallback[
                rand.Next(fallback.Length)];
        }
    }
}

