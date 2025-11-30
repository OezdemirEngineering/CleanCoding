using CleanCoding.NamingAndStructuring;
using Xunit;

namespace CleanCoding.Tests.NamingAndStructuring;

public class OpTests
{
    [Fact]
    public void Ok_ReturnsFalse_WhenNoItems()
    {
        var op = new Op();
        Assert.False(op.ok());
    }

    [Fact]
    public void Add_AccumulatesState_And_Ok_ReturnsTrue()
    {
        var op = new Op();
        op.add(new Itm { n = "A", q = 2, prc = 5.0 });
        op.add(new Itm { n = "B", q = 1, prc = 10.0 });

        Assert.True(op.ok());
        Assert.Equal("A:2;B:1;", op.go());
    }

    [Fact]
    public void Go_ReturnsErr_WhenNotOk()
    {
        var op = new Op();
        Assert.Equal("ERR", op.go());
    }

    [Fact]
    public void Go_ConcatenatesItemSummaries()
    {
        var op = new Op();
        op.add(new Itm { n = "Item1", q = 3, prc = 2.5 });
        op.add(new Itm { n = "Item2", q = 1, prc = 1.0 });

        var result = op.go();
        Assert.Equal("Item1:3;Item2:1;", result);
    }
}
