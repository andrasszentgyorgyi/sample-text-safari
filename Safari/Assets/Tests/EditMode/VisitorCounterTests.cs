
using NUnit.Framework;

public class VisitorCounterTests
{
    private class VisitorCounterStub
    {
        private int count = 0;

        public int Count => count;

        public void AddVisitor()
        {
            count++;
        }

        public void RemoveVisitor()
        {
            count--;
            if (count < 0) count = 0;
        }
    }

    [Test]
    public void AddVisitor_IncreasesCount()
    {
        var vc = new VisitorCounterStub();
        vc.AddVisitor();
        vc.AddVisitor();
        Assert.AreEqual(2, vc.Count);
    }

    [Test]
    public void RemoveVisitor_DecreasesCount()
    {
        var vc = new VisitorCounterStub();
        vc.AddVisitor();
        vc.AddVisitor();
        vc.RemoveVisitor();
        Assert.AreEqual(1, vc.Count);
    }

    [Test]
    public void RemoveVisitor_DoesNotGoBelowZero()
    {
        var vc = new VisitorCounterStub();
        vc.RemoveVisitor();
        Assert.AreEqual(0, vc.Count);
    }
}
