using IntentDetection;

var intents = IntentData.LoadData();

string userInput = "Tell me about phishing";

string intentKey = ChatbotEngine.DetectIntent(userInput, intents);

if (intents.ContainsKey(intentKey))
{
    string answer = intents[intentKey].GetRandomAnswer();
    Console.WriteLine(answer);
}else if (intentKey == "unknown") {
    Console.WriteLine("Sorry, I don't understand.");
}
else
{
    Console.WriteLine("Sorry, I don't understand.");
}


