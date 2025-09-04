using System;
using System.Collections.Generic;

namespace Lists_Mccarty_logan
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> games = new List<string>
            {
                "CS:GO",
                "Zenless zone zero",
                "mincraft",
                "Days gone",
                "marvel rivels"

            };

            string[] otherGames = new string[]
            {
                "Tiny Tinas wonderlands",
                "farcry 3"
            };

            //prinst the list of gtamesto the console
            foreach (string game in games)
            {
                Console.WriteLine(game);           
            }

            Console.WriteLine($"\nGames in list: {games.Count}");

            // adding the arry range to the list
            games.AddRange(otherGames);


            Console.WriteLine($"\nGames in list: {games.Count}");

            //if game list cantians it will prtint a messege in the console if its not there it eill simply add Halo
            if (games.Contains("Halo"))
            {
                Console.WriteLine("\nMASTER CHIEF IS IN THE HOUSE!!");
            }
            else
            {
                games.Add("Halo");
            }

            // if the game list has more then 6 it will more then remove the extar games.
            int myInt = 6;

            if (myInt > games.Count)
            { 
                games.RemoveAt(myInt);
            }
            else
            {
                Console.WriteLine("\ngame not Found!");
            }

            //all the games are listed
            Console.WriteLine("\nAll games in the list:");
            foreach (string game in games)
            {
                Console.WriteLine(game);
            }

            games.Sort();

            //sorted the game list in athabetical order
            Console.WriteLine("\nSorted games list:");
            foreach (string game in games)
            {
                Console.WriteLine(game);
            }

            //the new list is shown after all the checkpoints
            string[] newList = new string[games.Count];

            games.CopyTo(newList);

            games.Clear();

            Console.WriteLine("\nnew List:");
            foreach(string game in newList)
            {
                Console.WriteLine(game);
            }
        }
    }
}
