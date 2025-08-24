using assessmentonAPI.Interfaces;
using assessmentonAPI.Models;
using assessmentonAPI.services;
using Moq;
using System.Threading.Tasks;

namespace APItesting_assessment;


[TestFixture]
public class FacilityTests
{
    private Mock<IFacility> _facility;
    private FacilityService _facilityService;

    [SetUp]
    public void Setup()
    {
        _facility = new Mock<IFacility>();
        _facilityService = new FacilityService(_facility.Object);
    }

    [Test]
    public async Task facilitieslisttest()
    {
        var fac = new List<Facility>()
        {
            new Facility() { FacilityName = "wifiu", ExtraCost = 2000, Description = "good"}
        };
        _facility.Setup(r => r.getallfacilities()).ReturnsAsync(fac);
        var obj = await _facilityService.GetallfacAsync();

        Assert.IsNotNull(obj);
        Assert.AreEqual("good", obj.First().Description);
        Assert.AreEqual("wifiu", obj.First().FacilityName);
        Assert.AreEqual(2000, obj.First().ExtraCost);
    }


    [Test]
    public async Task facilitybyId()
    {
        var fac = new Facility
        {
            FacilityName = "wifi",
            Description = "good",
            ExtraCost = 20000
        };
        _facility.Setup(r => r.getfacilitybyid(1)).ReturnsAsync(fac);
        var res = await _facilityService.getfacbyId(1);

        Assert.IsNotNull(res);
        Assert.AreEqual("wifi", res.Value.FacilityName);
        Assert.AreEqual("good", res.Value.Description);
        Assert.AreEqual(20000, res.Value.ExtraCost);
    }

    [Test]
    public async Task postfacility()
    {
        var fac = new Facility
        {
            FacilityName = "wifi",
            Description = "good",
            ExtraCost = 20000
        };
        _facility.Setup(r => r.addfacility(fac)).ReturnsAsync(fac);
        var res = await _facilityService.addfacility(fac);

        Assert.IsNotNull(res);
        Assert.AreEqual("wifi", res.Value.FacilityName);
        Assert.AreEqual("good", res.Value.Description);
        Assert.AreEqual(20000, res.Value.ExtraCost);
    }


    [Test]
    public async Task editfacility()
    {
        var fac = new Facility
        {
            FacilityName = "wifi",
            Description = "good",
            ExtraCost = 20000
        };
        _facility.Setup(r => r.updatefacility(1, fac)).ReturnsAsync(fac);
        var res = await _facilityService.updatefacility(1, fac);

        Assert.IsNotNull(res);
        Assert.AreEqual("wifi", res.Value.FacilityName);
        Assert.AreEqual("good", res.Value.Description);
        Assert.AreEqual(20000, res.Value.ExtraCost);

    }

    [Test]
    public async Task deletfac()
    {
        var fac = new Facility
        {
            FacilityId = 1,
            FacilityName = "wifi",
            Description = "good",
            ExtraCost = 20000
        };
        _facility.Setup(r => r.deletefacility(1)).ReturnsAsync(fac);
        var res = await _facilityService.deletefacility(1);

        Assert.IsNotNull(res);
        Assert.AreEqual(1, res.Value.FacilityId);
    }


    [Test]
    public async Task searchfacility()
    {
        var fac = new List<Facility>
        {
            new Facility() { Description = "bood", ExtraCost = 1022, FacilityName = "godwillpg"}
        };
        _facility.Setup(r => r.SearchFacilityAsync("1022")).ReturnsAsync(fac);
        var res = await _facilityService.search("1022");

        Assert.IsNotNull(res);
        Assert.AreEqual(1022, res.First().ExtraCost);

    }
}
