
using NUnit.Framework;

public class MoneyManagerTests
{
    private class MoneyManagerStub
    {
        private int currentMoney;

        public MoneyManagerStub(int starting)
        {
            currentMoney = starting;
        }

        public bool SpendMoney(int amount)
        {
            if (currentMoney >= amount)
            {
                currentMoney -= amount;
                return true;
            }
            return false;
        }

        public void AddMoney(int amount)
        {
            currentMoney += amount;
        }

        public int GetMoney()
        {
            return currentMoney;
        }
    }

    [Test]
    public void SpendMoney_WhenEnoughMoney_ReturnsTrueAndDeducts()
    {
        var mm = new MoneyManagerStub(500);
        bool result = mm.SpendMoney(200);

        Assert.IsTrue(result);
        Assert.AreEqual(300, mm.GetMoney());
    }

    [Test]
    public void SpendMoney_WhenNotEnoughMoney_ReturnsFalse()
    {
        var mm = new MoneyManagerStub(100);
        bool result = mm.SpendMoney(200);

        Assert.IsFalse(result);
        Assert.AreEqual(100, mm.GetMoney());
    }

    [Test]
    public void AddMoney_IncreasesCurrentMoney()
    {
        var mm = new MoneyManagerStub(250);
        mm.AddMoney(150);

        Assert.AreEqual(400, mm.GetMoney());
    }
}
