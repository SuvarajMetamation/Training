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
         foreach (var data in groups) WriteLine ($"{data.Length} {string.Join (' ', data)}");
      } catch (Exception ex) { WriteLine (ex.Message); }
   }
   #endregion
}
#endregion
