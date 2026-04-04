using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Security.Cryptography.X509Certificates;
using static System.Formats.Asn1.AsnWriter;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace G_NET_12_Adv03
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Exercise 1: Student Grade Manager: 

            /*
            List<int> Grade = new List<int>() { 85, 92, 78, 95, 88, 70, 100, 65 };

            // Print the collection

            Console.WriteLine("---Print the collection---");

            foreach (var item in Grade)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine();

            Console.WriteLine("---Count----");

            //Count
            Console.WriteLine($"Count : {Grade.Count}");

            Console.WriteLine();

            Console.WriteLine("---first and last grade---");

            // first and last grade
            Console.WriteLine($"First : { Grade [0] }");

            Console.WriteLine();

            Console.WriteLine($"Last : {Grade [Grade.Count-1] }");

            Console.WriteLine();

            // Sort 

            Console.WriteLine("---Sort---");

            Grade.Sort();

            foreach (var item in Grade)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine();

            //Get the first grade above 90

            Console.WriteLine("---Get the first grade above 90---");

            int grades = Grade.Find(g => g > 90);
            Console.WriteLine(grades);

            Console.WriteLine();

            //Get all grades below 75 (failing grades)

            Console.WriteLine("Get all grades below 75 (failing grades)");

            List<int> below = Grade.FindAll(g => g < 75);

            foreach (var item in below)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine();

            // Remove all failing grades (below 75)

            Console.WriteLine("---Remove all failing grades (below 75)---");

            Grade.RemoveAll(g => g < 75);

            foreach (var item in Grade)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine();

            //Check if any grade equals 100
            Console.WriteLine("-Check if any grade equals 100-");


            Console.WriteLine($"Is list contain 100 ? {Grade.Contains(100) } ");

            Console.WriteLine();


            //Create a List<string> where each grade becomes "Grade: X"
            Console.WriteLine("-Create a List<string> where each grade becomes Grade: X");

            List<string> StringList = new List<string>();

            foreach (var g in Grade)
            {

                StringList.Add(" Grade : " + g);

            }

            foreach (var item in StringList)
            {
                Console.WriteLine(item);
            }
            */
            #endregion

            #region Exercise 2: Leaderboard: 

            /*
            //Print all entries

            Console.WriteLine("--Print all entries--");
            SortedList<int, string> Score = new()
            {
                [500] = "Ahmed" ,
                [200] = "Sara",
                [800] = "Ali" ,
                [350] = "Mona"
            };
            foreach (var item in Score)
            {
                Console.WriteLine($"{item.Key} :: {item.Value}");
            }

            Console.WriteLine();

            // Access the first key and first value

            Console.WriteLine("Access the first key and first value ");

            Console.WriteLine( $"Key : {Score.Keys[0]} <>  Value :{Score.Values[0]}");

            Console.WriteLine();

            //Check if score 500 exists

            Console.WriteLine("Check if score 500 exists");

            Console.WriteLine( $" Is List Contain 500 ? {Score.ContainsKey(500) }");

            Console.WriteLine();

            //Safely get the player with score 999

            Console.WriteLine("--Player Score 999 --");

            if (Score.TryGetValue(999 , out string PlayerName ))
            {
                Console.WriteLine($"Found: {PlayerName}");
            }
            else
            {
                Console.WriteLine("Score 999 not found.");  
            }

            Console.WriteLine();

            //Remove the player with score 200 and print the updated list

            Console.WriteLine(" Remove Player 200 ");

            Score.Remove(200);

            foreach (var item in Score)
            {
                Console.WriteLine(item);
            }
            */

            #endregion

            #region Exercise 3: Phone Book: 

            /*
            Dictionary<string, string> phonebook = new()
            {
                //Name   // phone 

                ["Ahmed"] = "0123456",
                ["Mohamed"] = "0222345",
                ["Salma"] = "0150098",
                ["Amal"] = "0101771"

            };

            //Add a new contact using [] syntax (add or update)

            Console.WriteLine("-- add or update --");

            phonebook["Sara"] = "0134747";

            foreach (var item in phonebook)
            {
                Console.WriteLine($"{item.Key} :: {item.Value}");
            }

            Console.WriteLine();

            //Try adding a duplicate using .Add() — catch the exception and print the error

            Console.WriteLine("-Try adding a duplicate using.Add()-");

            try
            {
                phonebook.Add("Ahmed", "999999");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Found");
                Console.WriteLine($"The Message Is : {ex.Message}");
            }

            Console.WriteLine();

            //Try adding a duplicate using .TryAdd() — print whether it succeeded

            Console.WriteLine("-Try adding a duplicate using .TryAdd()-");

            bool IsAdd = phonebook.TryAdd("Ahmed", "89888");
            Console.WriteLine($"Did Is Succeed :{IsAdd}");

            Console.WriteLine();

            // Search for a contact that doesn’t exist

            Console.WriteLine($"Is Dictionary Contain Noha : {phonebook.ContainsKey("Noha")}");

            Console.WriteLine();

            //Get a contact with a fallback of "Not Found"

            string s1 = phonebook.GetValueOrDefault("Amal", "Not found");
            Console.WriteLine($"Amal IS Phone :{s1} ");

            string s2 = phonebook.GetValueOrDefault("Mena", "Not found");
            Console.WriteLine($"Mena IS Phone :{s2} ");

            Console.WriteLine();

            //Print all Keys on one line, then all Values on another line
            Console.WriteLine("--All Keys--");
            

            foreach (var name in phonebook.Keys)
            {
                Console.Write(name + " ");
            }


            Console.WriteLine();

            Console.WriteLine("--All Value--");

            foreach (var number in phonebook.Values)
            {
                Console.Write(number + " ");
            }
            Console.WriteLine();
            Console.WriteLine();

            */
            #endregion

            #region Exercise 4: Unique Email Validator:
            /*
            HashSet<string> Email = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            //Add these emails: 

            Console.WriteLine();

            Email.Add("ahmed@test.com");

            Email.Add("AHMED@test.com");

            Email.Add("sara@test.com");

            Email.Add("Sara@Test.Com");

            foreach (var item in Email)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine();

            //Print Count — how many are actually stored //

            Console.WriteLine($"Count : {Email.Count}");

            // Explain why.
            //The count is 2 instead of 4 because of two main reasons:

            //  Uniqueness: A HashSet automatically ignores any duplicate values.
            //  It only stores unique items.

            //  Case - Insensitivity: Since you used StringComparer.OrdinalIgnoreCase,
            //  the HashSet treated "Ahmed77@gmail.com" and "ahmed77@gmail.com" as the exact same string.
            //  Therefore, it only kept the first one and rejected the second.
            Console.WriteLine();

            //Create two sets: Set A = {1,2,3,4,5} and Set B = {4,5,6,7,8}

            HashSet<int> SetA = new HashSet<int>() { 1, 2, 3, 4, 5 };
            HashSet<int> SetB = new HashSet<int>() { 4, 5, 6, 7, 8 };

            //Print the result of: UnionWith, IntersectWith, ExceptWith:


            //UnionWith (الاتحاد ∪)

          //  Console.WriteLine(" UnionWith ");

           // SetA.UnionWith(SetB);

          //  foreach (var item in SetA)
          //  {
           //     Console.Write(item + " ");
           // }

            Console.WriteLine();

            //IntersectWith:

         //   Console.WriteLine(" IntersectWith: ");

         //   SetA.IntersectWith(SetB);

          //  foreach (var item in SetA)
          // {
          //   Console.Write(item + "   ");
          // }

            Console.WriteLine();

            // ExceptWith:

          //  SetA.ExceptWith(SetB);

          //  foreach (var item in SetA)
          //  {
          //      Console.Write(item + "  ");    
          //  }

            Console.WriteLine();

            //Use IsSubsetOf to check if {1,2} is a subset of Set A 

            HashSet<int> Sub = new HashSet<int>() { 1, 2 };


            Console.WriteLine($"IS 1,2 SubSetOf SetA : {Sub.IsSubsetOf(SetA)}");
            */
            #endregion

            #region Exercise 5: Print Queue Simulator:

            /*
            Queue<string> documents = new Queue<string>();

            documents.Enqueue("Report.pdf");
            documents.Enqueue("Invoice.pdf");
            documents.Enqueue("Letter.docx");
            documents.Enqueue("Resume.pdf");
            documents.Enqueue("Photo.jpg");

            foreach (var item in documents)
            {

                Console.Write(item + "   ");
            }

            Console.WriteLine();
            Console.WriteLine();

            Console.WriteLine($"Count :{documents.Count}");

            Console.WriteLine();

            Console.WriteLine($"Peek :{documents.Peek()}");

            Console.WriteLine(); 

            // Process the queue: Dequeue each document and print "Printing: [name]"
            while (documents.Count > 0)
            {
                string doc = documents.Dequeue();
                Console.WriteLine($"Printing : {doc}");
            }
            Console.WriteLine();

            Console.WriteLine($"Count : {documents.Count}");

            Console.WriteLine();


            // Try TryDequeue on the now-empty queue — what happens?

            string resultName;

            bool isSuccess = documents.TryDequeue(out resultName);

            Console.WriteLine($"IS Dequeue successful? {isSuccess}");

            Console.WriteLine($"Result Name :{resultName}");

            Console.WriteLine();

            */

            #endregion

            #region Exercise 6: Browser History (Undo):

            /*
            Stack<string> browserhistory = new();

            browserhistory.Push("google.com");
            browserhistory.Push("github.com");
            browserhistory.Push("stackoverflow.com");
            browserhistory.Push("youtube.com");
            browserhistory.Push("claude.ai");

            foreach (var item in browserhistory)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine();
            Console.WriteLine();

            Console.WriteLine($"Peek :{browserhistory.Peek()}");

            Console.WriteLine();

            // Press "back" 3 times using Pop — print each page you leave
            for (int i = 1; i <= 3; i++)
            {
                string lastPop = browserhistory.Pop();

                Console.WriteLine($"Back Button Pressed... Leaving: {lastPop}");

            }

            Console.WriteLine();

            //Print the current page after going back

            Console.WriteLine($"Peek :{browserhistory.Peek()}");
            Console.WriteLine();

            //Try TryPop on an empty stack — what happens?

            string lastUrl;

            bool success = browserhistory.TryPop(out lastUrl);

            if (success)
            {
                Console.WriteLine($"Moved back to : {lastUrl}");
            }
            else
            {
                Console.WriteLine("No more history! You are at the first page.");
            }

            */

            #endregion
        }
    }
}
