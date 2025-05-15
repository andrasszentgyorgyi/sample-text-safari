
using NUnit.Framework;
using System.Collections.Generic;

public class RangerManagerTests
{
    private class Ranger { public bool IsHunting() => false; }

    private class MoneyManagerStub
    {
        public int Money = 500;

        public int GetMoney() => Money;

        public void SpendMoney(int amount) => Money -= amount;
    }

    private class RangerManagerLogicStub
    {
        public int rangerSalary = 100;
        public List<Ranger> rangers = new List<Ranger>();
        public MoneyManagerStub moneyManager = new MoneyManagerStub();

        public void DeductSalary()
        {
            while (moneyManager.GetMoney() < rangers.Count * rangerSalary && rangers.Count > 0)
            {
                rangers.RemoveAt(0);
            }

            if (moneyManager.GetMoney() >= rangers.Count * rangerSalary)
            {
                moneyManager.SpendMoney(rangers.Count * rangerSalary);
            }
        }
    }

    [Test]
    public void DeductSalary_SufficientMoney_MoneyReducedCorrectly()
    {
        var rm = new RangerManagerLogicStub();
        rm.rangers.Add(new Ranger());
        rm.rangers.Add(new Ranger());
        rm.moneyManager.Money = 300;

        rm.DeductSalary();

        Assert.AreEqual(100, rm.moneyManager.Money);
        Assert.AreEqual(2, rm.rangers.Count);
    }

    [Test]
    public void DeductSalary_InsufficientMoney_RemovesRangersUntilAffordable()
    {
        var rm = new RangerManagerLogicStub();
        rm.rangers.Add(new Ranger());
        rm.rangers.Add(new Ranger());
        rm.rangers.Add(new Ranger());
        rm.moneyManager.Money = 150;

        rm.DeductSalary();

        Assert.AreEqual(1, rm.rangers.Count);
        Assert.AreEqual(50, rm.moneyManager.Money);
    }
}
