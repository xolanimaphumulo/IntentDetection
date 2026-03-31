using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace IntentDetection;

public static class ChatbotEngine
{
    private static readonly List<string> StopWords = new List<string>
    {
        "is","an","in","he","she","the","tell","more","about","me","a","to","can","you"
    };

    public static string DetectIntent(string input, Dictionary<string, IntentData> intents)
    {
        input = input.ToLower();
        input = Regex.Replace(input, @"[^a-z\s]", "");

        var words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                         .Where(w => !StopWords.Contains(w))
                         .ToList();

        string cleanText = string.Join(" ", words);

        foreach (var intent in intents.Values)
        {
            foreach (var keyword in intent.Keywords)
            {
                if (cleanText.Contains(keyword))
                    return intent.Intent;
            }
        }

        return "unknown";
    }
}

