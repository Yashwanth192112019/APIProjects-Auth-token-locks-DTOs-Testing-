using NUnit.Framework;
using assessmentonAPI;
using assessmentonAPI.Repository;
using assessmentonAPI.services;
using NUnit.Framework.Internal;
using Moq;
using assessmentonAPI.Interfaces;
using assessmentonAPI.Models;
using System.Threading.Tasks;

namespace APItesting_assessment;


[TestFixture]
public class AreaTests
{
    private Mock<IAreas> areab;
    private areaservice areaservice;

    [SetUp]
    public void setup()
    {
        areab = new Mock<IAreas>();
        areaservice = new areaservice(areab.Object);
    }

    [Test]
    public async Task getallareastests()
    {
        var areas = new List<Area>()
        {
            new Area() { AreaId = 1, AreaName = "silkboard", City = "bangalore" }
        };

        areab.Setup(r => r.getallarareas()).ReturnsAsync(areas);
        var res = await areaservice.GetallareaAsync();

        Assert.IsNotNull(res);
        Assert.AreEqual(1, areas.Count);
        Assert.AreEqual("silkboard", res.First().AreaName);
        Assert.AreEqual("bangalore", res.First().City);
    }

    [Test]
    public async Task getareabyid()
    {
        var area = new Area
        {
            AreaId = 1,
            AreaName = "silf",
            City = "bangalore",
            State = "karnataka"
        };
        areab.Setup(r => r.getareabyid(1)).ReturnsAsync(area);
        var res = await areaservice.getareabyId(1);
        Assert.IsNotNull(res);
        Assert.AreEqual(1, res.Value.AreaId);
        Assert.AreEqual("silf", res.Value.AreaName);
        Assert.AreEqual("bangalore", res.Value.City);
        Assert.AreEqual("karnataka", res.Value.State);
    }


    [Test]
    public async Task addareatests()
    {
        var area = new Area
        {
            AreaId = 1,
            AreaName = "silkboard",
            City = "bangalore"
        };
        areab.Setup(r => r.addarea(area)).ReturnsAsync(area);
        var res = areaservice.addarea(area);

        Assert.IsNotNull(res);
        Assert.AreEqual(1, res.Result.Value.AreaId);
        Assert.AreEqual("silkboard", res.Result.Value.AreaName);
        Assert.AreEqual("bangalore", res.Result.Value.City);
    }

    [Test]
    public async Task editareatests()
    {
        var area = new Area
        {
            AreaId = 1,
            AreaName = "silkboard",
            City = "bangalore",
            State = "karnataka"
        };
        areab.Setup(r => r.updatearea(1, area)).ReturnsAsync(area);
        var res = areaservice.updatearea(1, area);

        Assert.IsNotNull(res);
        Assert.AreEqual(1, res.Result.Value.AreaId);
        Assert.AreEqual("bangalore", res.Result.Value.City);
        Assert.AreEqual("silkboard", res.Result.Value.AreaName);
        Assert.AreEqual("karnataka", res.Result.Value.State);
    }


    [Test]
    public async Task deleteareatest()
    {
        var area = new Area
        {
            AreaId = 1,
            AreaName = "silkboard",
            City = "bangalore",
            State = "karnataka"
        };
        areab.Setup(r => r.deletearea(1)).ReturnsAsync(area);
        var res = await areaservice.deletearea(1);

        Assert.IsNotNull(res);
        Assert.AreEqual(1, res.Value.AreaId);
    }


    [Test]
    public async Task searchareas()
    {
        var area = new List<Area>
        {
            new Area(){ AreaId = 1, AreaName = "kadubi", City = "bangalore"}
        };
        areab.Setup(r => r.SearchAreasAsync("1")).ReturnsAsync(area);
        var res = await areaservice.search("1");

        Assert.IsNotNull(res);
        Assert.AreEqual(1, res.First().AreaId);
    }
}
