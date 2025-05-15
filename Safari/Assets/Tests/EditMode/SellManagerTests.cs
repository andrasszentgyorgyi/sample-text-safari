
using NUnit.Framework;

public class SellManagerTests
{
    private class SellManagerLogicStub
    {
        private bool sellMode = false;

        public void ActivateSellMode()
        {
            sellMode = true;
        }

        public void CancelSellMode()
        {
            sellMode = false;
        }

        public bool IsSellModeActive()
        {
            return sellMode;
        }
    }

    [Test]
    public void ActivateSellMode_SetsFlagToTrue()
    {
        var sm = new SellManagerLogicStub();
        sm.ActivateSellMode();
        Assert.IsTrue(sm.IsSellModeActive());
    }

    [Test]
    public void CancelSellMode_SetsFlagToFalse()
    {
        var sm = new SellManagerLogicStub();
        sm.ActivateSellMode();
        sm.CancelSellMode();
        Assert.IsFalse(sm.IsSellModeActive());
    }

    [Test]
    public void SellMode_DefaultIsFalse()
    {
        var sm = new SellManagerLogicStub();
        Assert.IsFalse(sm.IsSellModeActive());
    }
}
