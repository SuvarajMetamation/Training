// ------------------------------------------------------------------------------------------------
// Training ~ A training program for new joinee at Trumpf Metamation, Batch - July 2026.
// Copyright (c) Metamation India.
// ------------------------------------------------------------------------------------------------
// Program.cs
// A15: Priority Queue.
// ------------------------------------------------------------------------------------------------

using System.Collections;
using static System.Console;

namespace A15;

#region class Program -----------------------------------------------------------------------------
internal class Program {
   #region Methods --------------------------------------------------
   static void Main () {
      var (random, queue) = (new Random (), new PriorityQueue<int> ());
      for (int i = 1; i <= 100; i++) {
         if (random.NextDouble () < 0.75) {
            queue.Enqueue (i);
            WriteLine ($"Added  : {i}");
            continue;
         } else if (!queue.IsEmpty) WriteLine ($"Removed: {queue.Dequeue ()}");
         WriteLine ($"Queue  : {(queue.IsEmpty ? "Empty" : string.Join (',', queue))}");
      }
      WriteLine ($"Test case {(TestQ () ? "passed" : "failed")}");

      // Helper function to check if each parent node is less than its children
      bool TestQ () {
         if (!queue.IsEmpty) {
            ReadOnlySpan<int> arr = queue.ToArray ();
            int p = 0, n = arr.Length;
            while (true) {
               var (c1, c2) = (2 * p + 1, 2 * p + 2);
               if (c1 >= n) break;  // Check if left child exists
               int c = (c2 < n && arr[c2] < arr[c1]) ? c2 : c1;
               if (arr[p] > arr[c]) return false; // Validate parent-child relationship
               p = c;
            }
         }
         return true;
      }
   }
   #endregion
}
#endregion

#region class PriorityQueue<T> --------------------------------------------------------------------
public class PriorityQueue<T> (int capacity = 0) : IEnumerable<T> where T : IComparable<T> {
   #region Properties -----------------------------------------------
   public bool IsEmpty => mCount == 0;
   #endregion

   #region Interface Implementation ---------------------------------
   public IEnumerator<T> GetEnumerator () {
      for (int i = 0; i < mCount; i++) yield return mElements[i];
   }

   IEnumerator IEnumerable.GetEnumerator () => GetEnumerator ();
   #endregion

   #region Methods --------------------------------------------------
   /// <summary>Adds the element to the queue in order</summary>
   public void Enqueue (T item) {
      int n = mCount; mElements.Add (item);
      while (n > 0) {
         int p = (n - 1) / 2;
         if (mElements[n].CompareTo (mElements[p]) >= 0) break;
         (mElements[n], mElements[p]) = (mElements[p], mElements[n]);
         n = p;
      }
   }

   /// <summary>Removes and returns the smallest element and re-orders the queue</summary>
   public T Dequeue () {
      if (IsEmpty) throw new InvalidOperationException ("The priority queue is empty.");
      (var element, int last) = (mElements[0], mCount - 1);
      mElements[0] = mElements[last];
      mElements.RemoveAt (last);
      int p = 0, n = mCount;
      while (true) {
         var (left, right) = (2 * p + 1, 2 * p + 2);
         if (left >= n) break;
         int c = (right < n && mElements[right].CompareTo (mElements[left]) < 0) ? right : left;
         if (mElements[p].CompareTo (mElements[c]) <= 0) break;
         (mElements[p], mElements[c]) = (mElements[c], mElements[p]);
         p = c;
      }
      return element;
   }
   #endregion

   #region Private data ---------------------------------------------
   List<T> mElements = new (capacity);
   int mCount => mElements.Count;
   #endregion
}
#endregion