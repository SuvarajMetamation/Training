using A15;
using static Microsoft.VisualStudio.TestTools.UnitTesting.Assert;

namespace QueueTest;

#region class PriorityQueueTests ------------------------------------------------------------------
[TestClass]
public sealed class PriorityQueueTests {
   #region Test Initialization --------------------------------------
   [TestInitialize]
   public void Initialize () => mQueue = [];
   #endregion

   #region Test Methods ---------------------------------------------
   // Tests enqueue operation, IsEmpty state, and dequeue of the smallest element.
   [TestMethod]
   public void TestEnqueue () {
      IsTrue (mQueue.IsEmpty);
      mQueue.Enqueue (3);
      IsFalse (mQueue.IsEmpty);
      mQueue.Enqueue (1);
      mQueue.Enqueue (2);
      AreEqual (1, mQueue.Dequeue ());
   }

   // Tests dequeue operation and verifies the smallest element is returned.
   [TestMethod]
   public void TestDequeue () {
      mQueue.Enqueue (2);
      mQueue.Enqueue (-1);
      AreEqual (-1, mQueue.Dequeue ());
   }

   // Tests priority queue ordering with 10000 randomly generated integers.
   [TestMethod]
   public void TestRandom () {
      const int MAX = 10000;
      var (list, r) = (new List<int> (), new Random ());
      IsTrue (mQueue.IsEmpty);
      for (int i = 0; i < MAX; i++) {
         var element = r.Next (int.MinValue, int.MaxValue);
         mQueue.Enqueue (element);
         list.Add (element);
      }
      IsFalse (mQueue.IsEmpty);
      list.Sort ();
      for (int i = 0; i < MAX; i++) AreEqual (list[i], mQueue.Dequeue ());
   }

   // Tests the exception type and message when dequeue is called on an empty queue.
   [TestMethod]
   public void TestEmptyQueue () {
      var ex = Throws<InvalidOperationException> (() => mQueue.Dequeue ());
      AreEqual ("The priority queue is empty.", ex.Message);
   }
   #endregion

   #region Private data ---------------------------------------------
   PriorityQueue<int> mQueue = [];
   #endregion
}
#endregion
