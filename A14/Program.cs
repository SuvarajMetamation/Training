// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinee at Trumpf Metamation, Batch - July 2026.
// Copyright (c) Metamation India.
// ------------------------------------------------------------------------------------------------
// Program.cs
// A14: Anagrams
// Program to find all anagrams from an input text file and sort them based on count.
// ------------------------------------------------------------------------------------------------

using System.Reflection;
using static System.Console;
using static System.ConsoleKey;
using static System.StringSplitOptions;

namespace A14;

#region class Program -----------------------------------------------------------------------------
class Program {
   #region Methods --------------------------------------------------
   static void Main () {
      try {
         var assembly = Assembly.GetExecutingAssembly ();
         using var stream = assembly.GetManifestResourceStream ("A14.data.words.txt");
         using var reader = new StreamReader (stream!);
         var words = reader.ReadToEnd ().Split (Environment.NewLine, RemoveEmptyEntries);
         var groups = words.GroupBy (word => new string ([.. word.Order ()]))
            .Where (group => group.Count () > 1).Select (group => group.Order ().ToArray ())
            .OrderByDescending (group => group.Length);
         var choice = AskOutputFormat ();
         // Console output
         if (choice is D1 or NumPad1)
            foreach (var data in groups) WriteLine ($"{data.Length} {string.Join (' ', data)}");
         // Write the anagrams as a text file format
         else if (choice is D2 or NumPad2)
            File.WriteAllLines (@"..\..\..\data\anagrams.txt", // Output file
               groups.Select (group => $"{group.Length} {string.Join (" ", group)}"));
         else WriteLine ("Oops!!..Invalid choice.");
      } catch (Exception ex) { WriteLine (ex.Message); }
   }

   // Helper function for asking the output format
   static ConsoleKey AskOutputFormat () {
      WriteLine ("Enter the output format:\n(1) Console\n(2) File");
      return ReadKey (true).Key;
   }
   #endregion
}
#endregion
