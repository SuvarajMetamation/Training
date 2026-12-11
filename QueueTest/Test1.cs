using A15;

namespace QueueTest;

#region class PriorityQueueTests ------------------------------------------------------------------
[TestClass]
public sealed class PriorityQueueTests {
   #region Test Methods ---------------------------------------------
   [TestMethod]
   public void TestEnqueue () {
      PriorityQueue<int> q = [];
      Assert.IsTrue (q.IsEmpty);
      q.Enqueue (3);
      Assert.IsFalse (q.IsEmpty);
      q.Enqueue (1);
      q.Enqueue (2);
      Assert.AreEqual (1, q.Dequeue ());
   }

   [TestMethod]
   public void TestDequeue () {
      PriorityQueue<int> q = [];
      Assert.IsTrue (q.IsEmpty);
      Assert.Throws<InvalidOperationException> (() => q.Dequeue ());
      q.Enqueue (2);
      q.Enqueue (-1);
      Assert.AreEqual (-1, q.Dequeue ());
   }

   [TestMethod]
   public void TestRandom () {
      const int MAX = 10000;
      var (q, list, r) = (new PriorityQueue<int> (), new List<int> (), new Random ());
      Assert.IsTrue (q.IsEmpty);
      for (int i = 0; i < MAX; i++) {
         var element = r.Next (int.MinValue, int.MaxValue);
         q.Enqueue (element);
         list.Add (element);
      }
      Assert.IsFalse (q.IsEmpty);
      list.Sort ();
      for (int i = 0; i < MAX; i++) Assert.AreEqual (list[i], q.Dequeue ());
   }
   #endregion
}
#endregion
