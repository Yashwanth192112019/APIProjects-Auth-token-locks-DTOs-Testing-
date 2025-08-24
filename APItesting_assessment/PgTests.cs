using assessmentonAPI.Interfaces;
using assessmentonAPI.Models;
using assessmentonAPI.services;
using Moq;
using System.Security.Cryptography.Xml;

namespace APItesting_assessment;

[TestFixture]
public class pgtests
{
    private Mock<IPg> pgg;
    private PgService pgService;

    [SetUp]
    public void setup()
    {
        pgg = new Mock<IPg>();
        pgService = new PgService(pgg.Object);
    }

    [Test]
    public async Task getallpgstest()
    {
        var pgs = new List<PG>()
        {
            new PG() { PGName = "goodwillpg", Rent = 10000, Address = "kadubeesanahalli"}
        };
        pgg.Setup(r => r.getallpgs()).ReturnsAsync(pgs);

        var res = await pgService.GetallpgsAsync();

        Assert.IsNotNull(res);
        Assert.AreEqual(10000, res.First().Rent);
        Assert.AreEqual("goodwillpg", res.First().PGName);
        Assert.AreEqual("kadubeesanahalli", res.First().Address);
    }


    [Test]
    public async Task getpgbyId()
    {
        var pgs = new PG
        {
            PGId = 1,
            PGName = "ahbd",
            Address = "kadubeesanahalli"
        };
        pgg.Setup(r => r.getPgbyid(1)).ReturnsAsync(pgs);
        var res = await pgService.getpgbyId(1);

        Assert.IsNotNull(res);
        Assert.AreEqual(1, res.Value.PGId);
        Assert.AreEqual("ahbd", res.Value.PGName);
        Assert.AreEqual("kadubeesanahalli", res.Value.Address);
    }

    [Test]
    public async Task addpgs()
    {
        var pgs = new PG
        {
            PGId = 1,
            PGName = "ahbd",
            Address = "kadubeesanahalli"
        };
        pgg.Setup(r => r.addPg(pgs)).ReturnsAsync(pgs);
        var res = await pgService.addpg(pgs);

        Assert.IsNotNull(res);
        Assert.AreEqual(1, res.Value.PGId);
        Assert.AreEqual("ahbd", res.Value.PGName);
        Assert.AreEqual("kadubeesanahalli", res.Value.Address);
    }

    [Test]
    public async Task editpgs()
    {
        var pgs = new PG
        {
            PGId = 1,
            PGName = "ahbd",
            Address = "kadubeesanahalli"
        };
        pgg.Setup(r => r.updatepg(1, pgs)).ReturnsAsync(pgs);
        var res = await pgService.updatepg(1, pgs);

        Assert.IsNotNull(res);
        Assert.AreEqual(1, res.Value.PGId);
        Assert.AreEqual("ahbd", res.Value.PGName);
        Assert.AreEqual("kadubeesanahalli", res.Value.Address);
    }

    [Test]
    public async Task deletepgs()
    {
        var pgs = new PG
        {
            PGId = 1,
            PGName = " ahbd",
            Address = "kadubeesanahalli"
        };
        pgg.Setup(r => r.deletePg(1)).ReturnsAsync(pgs);
        var res = await pgService.deletepg(1);

        Assert.IsNotNull(res);
        Assert.AreEqual(1, res.Value.PGId);
    }

    [Test]
    public async Task searchpgtests()
    {
        var pg = new List<PG>
        {
            new PG() { PGId = 1, Address = "kadubehb", PGName = "jndc"}
        };
        pgg.Setup(r => r.SearchPgsAsync("jndc")).ReturnsAsync(pg);
        var res = await pgService.search("jndc");

        Assert.IsNotNull(res);
        Assert.AreEqual("jndc", res.First().PGName);
    }

}