using A15;
using static Microsoft.VisualStudio.TestTools.UnitTesting.Assert;

namespace QueueTest;

#region class PriorityQueueTests ------------------------------------------------------------------
[TestClass]
public sealed class PriorityQueueTests {
   #region Test Methods ---------------------------------------------
   // Tests enqueue operation, IsEmpty state, and dequeue of the smallest element.
   [TestMethod]
   public void TestEnqueue () {
      PriorityQueue<int> q = [];
      IsTrue (q.IsEmpty);
      q.Enqueue (3);
      IsFalse (q.IsEmpty);
      q.Enqueue (1);
      q.Enqueue (2);
      AreEqual (1, q.Dequeue ());
   }

   // Tests dequeue operation and verifies the smallest element is returned.
   [TestMethod]
   public void TestDequeue () {
      PriorityQueue<int> q = [];
      q.Enqueue (2);
      q.Enqueue (-1);
      AreEqual (-1, q.Dequeue ());
   }

   // Tests priority queue ordering with 10000 randomly generated integers.
   [TestMethod]
   public void TestRandom () {
      const int MAX = 10000;
      var (q, list, r) = (new PriorityQueue<int> (), new List<int> (), new Random ());
      IsTrue (q.IsEmpty);
      for (int i = 0; i < MAX; i++) {
         var element = r.Next (int.MinValue, int.MaxValue);
         q.Enqueue (element);
         list.Add (element);
      }
      IsFalse (q.IsEmpty);
      list.Sort ();
      for (int i = 0; i < MAX; i++) AreEqual (list[i], q.Dequeue ());
   }

   // Tests the exception type and message when dequeue is called on an empty queue.
   [TestMethod]
   public void TestEmptyQueue () {
      var queue = new PriorityQueue<int> ();
      var ex = Throws<InvalidOperationException> (() => queue.Dequeue ());
      AreEqual ("The priority queue is empty.", ex.Message);
   }
   #endregion
}
#endregion
