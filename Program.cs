namespace AI_Chatbot_Imitator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] answers = //string vilket svar du kommer få som då kommer vara random 
            {
                "Fråga chatgpt",
                "Gott snack!",
                "Här är förslaget på din fråga: ",
                "Japp ska bara ladda lite",
                "Du kan tacka mig senare för hjälpen ",
                "Hör med kuntservice",

            };
            Console.WriteLine("Random Ai svar bot skriv en fråga och du får ett random svar");

            Console.WriteLine("Vad vill du fråga AI? : ");
            string ask = Console.ReadLine();

            System.Random random = new System.Random(); //skapar ett random objekt 

            int index = random.Next(answers.Length); //slumpar ett random svar 

            Console.WriteLine("Här är ditt svar: ");
            Console.WriteLine(answers[index]); //visar svaret 

        }
    }
}
