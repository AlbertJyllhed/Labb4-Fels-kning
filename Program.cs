namespace Labb4_Felsökning
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Case 1
            int number = 2;

            if (number > 3)
            {
                //Här fanns inget semikolon, programmet visste inte att metoden var färdig
                Console.WriteLine("Talet är större än tre");
            }
            //Här stod det elseif, programmet kunde inte tolka det ihopskrivet
            else if (number < 3)
            { //Denna klammerparentesen hade fel indentering
                Console.WriteLine("Talet är mindre än tre");
            }


            //Case 2
            /*Koden skulle skriva ut alla siffror mellan 1-100 men skrev bara ut 1-99
            Detta är för att for loopen tar slut när i är mindre än 100
            istället för mindre eller lika med 100*/
            for (int i = 1; i <= 100; i++)
            {
                Console.WriteLine(i);
            }


            //Case 3
            for (int i = 1; i <= 5; i++) //for loopen modifierade aldrig variabeln i
            {
                for (int j = 1; j <= i; j++) //Samma sak här fast med j
                {
                    Console.Write(j + " ");
                }
                /*Här fanns inget värde inom parenteserna men programmet kraschade inte
                kanske finns det något default värde i WriteLine metoden?*/
                Console.WriteLine("");
            }


            //Case 4
            int y = 1;
            while (y <= 5)
            {
                for (int x = 1; x <= y; x++)
                {
                    //Write skrev aldrig ut något då det inte fanns någon sträng inom parenteserna
                    Console.Write(x + " ");
                }

                Console.WriteLine("");
                y++;
            }


            //Case 5
            int num = 1;

            switch (num)
            {
                /*Det fanns ingen break; i case 1 så programmet
                gav oss samma resultat både från 1 och 2*/
                case 1:
                    break;
                case 2:
                    Console.WriteLine("Two");
                    break;
                default:
                    Console.WriteLine("Other");
                    break;
            }


            //Case 6
            int n = 10;

            /*Här fanns det bara ett lika med tecken,
            detta gör att programmet försöker tilldela variabeln ett nytt värde
            istället för att jämföra den*/
            if (n == 5)
            {
                Console.WriteLine("i är 5");
            }
        }
    }
}
