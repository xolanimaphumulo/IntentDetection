using System;
namespace IntentDetection;

public class IntentData
{
    public string Intent { get; set; }
    public List<string> Keywords { get; set; }
  
    public List<string> Answers { get; set; }

    public string GetRandomAnswer()
    {
        if (Answers == null || Answers.Count == 0)
            return "No answer available.";

        Random rnd = new Random();
        int index = rnd.Next(0,Answers.Count);

        return Answers[index];
    }

    public static Dictionary<string, IntentData> LoadData()
    {
        var intents = new Dictionary<string, IntentData>();

        intents["phishing"] = new IntentData
        {
            Intent = "phishing",

            Keywords = new List<string>
            {
                "phishing",
                "phish",
                "fake website",
                "email scam",
                "login scam"
            },

            Answers = new List<string>
            {
                "Phishing is a cyber crime where a site pretends to be another site.",
                "Phishing is very dangerous."
            }
        };

        intents["malware"] = new IntentData
        {
            Intent = "malware",

            Keywords = new List<string>
            {
                "malware",
                "virus",
                "trojan",
                "computer virus",
                "spyware"
            },

            Answers = new List<string>
            {
                "Malware is software designed to damage a computer.",
                "A virus is a type of malware."
            }
        };

       
        return intents;
    }
}