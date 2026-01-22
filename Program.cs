namespace Wk2Challenge_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string userId = "caddy999";
            string pw = "Cadillac888";

            bool accepted = false;
            int attempt = 3;
            while (attempt > 0 && !accepted )
            {
                Console.WriteLine("Username: ");
                string userInput = Console.ReadLine().ToLower();

                Console.WriteLine("Password: ");
                string pwInput = Console.ReadLine();
                if (userInput == userId && pwInput == pw)
                {
                    accepted = true;
                    Console.WriteLine("Login succesful!");
                }
                else if (userInput != userId || pwInput != pw)
                {
                    attempt--;
                    Console.WriteLine($"Login UNSUCCESSFUL! You have {attempt} attempt{(attempt <= 1 ? "" : "s")} remaining" );
                    if (attempt == 0)
                    {
                        Console.WriteLine("Your account is locked for multiple unsuccessful login attempts.");
                    }
                }


            }



        }
    }
}
