using NUnit.Framework;
using Moq;
using assessmentonAPI.Interfaces;
using assessmentonAPI.Models;
using assessmentonAPI.services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace APItesting_assessment
{
    [TestFixture]
    public class UserServiceTests
    {
        private Mock<IUser> mockRepo;
        private UserService service;

        [SetUp]
        public void Setup()
        {
            mockRepo = new Mock<IUser>();
            service = new UserService(mockRepo.Object);
        }

        [Test]
        public async Task GetallpgsAsync_ReturnsAllUsers()
        {
            // Arrange
            var users = new List<User>
            {
                new User { UserId = "U001", UserName = "John", Email = "john@test.com" },
                new User { UserId = "U002", UserName = "Jane", Email = "jane@test.com" }
            };

            mockRepo.Setup(r => r.getallusers()).ReturnsAsync(users);

            // Act
            var result = await service.GetallpgsAsync();

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(2, ((List<User>)result).Count);
        }

        [Test]
        public async Task GetuserbyId_ReturnsSingleUser()
        {
            // Arrange
            var user = new User { UserId = "U001", UserName = "John", Email = "john@test.com" };
            mockRepo.Setup(r => r.getuserbyid("U001")).ReturnsAsync(new ActionResult<User>(user));

            // Act
            var result = await service.getuserbyId("U001");

            // Assert
            Assert.IsNotNull(result.Value);
            Assert.AreEqual("John", result.Value.UserName);
        }

        [Test]
        public async Task AddUser_ReturnsAddedUser()
        {
            // Arrange
            var user = new User { UserId = "U001", UserName = "NewUser", Email = "new@test.com" };
            mockRepo.Setup(r => r.adduser(It.IsAny<User>())).ReturnsAsync(new ActionResult<User>(user));

            // Act
            var result = await service.adduser(user);

            // Assert
            Assert.IsNotNull(result.Value);
            Assert.AreEqual("NewUser", result.Value.UserName);
        }

        [Test]
        public async Task UpdateUser_ReturnsUpdatedUser()
        {
            // Arrange
            var user = new User { UserId = "U001", UserName = "UpdatedUser", Email = "updated@test.com" };
            mockRepo.Setup(r => r.updateuser("U001", user)).ReturnsAsync(new ActionResult<User>(user));

            // Act
            var result = await service.updateuser("U001", user);

            // Assert
            Assert.IsNotNull(result.Value);
            Assert.AreEqual("UpdatedUser", result.Value.UserName);
        }

        [Test]
        public async Task DeleteUser_ReturnsDeletedUser()
        {
            // Arrange
            var user = new User { UserId = "U001", UserName = "DeleteUser" };
            mockRepo.Setup(r => r.deleteuser("U001")).ReturnsAsync(new ActionResult<User>(user));

            // Act
            var result = await service.deleteuser("U001");

            // Assert
            Assert.IsNotNull(result.Value);
            Assert.AreEqual("DeleteUser", result.Value.UserName);
        }

        [Test]
        public async Task searchusertests()
        {
            var user = new List<User>()
            {
                new User() { UserId = "1", UserName = "yashanaht", Email = "user@gmail.com", Role = "User"},
                new User() { UserId = "2", UserName = "hbsad", Email = "Admin@gmail.com", Role = "Admin" }
            };
            mockRepo.Setup(r => r.search("1", "yashanaht", "user@gmail.com", "User")).ReturnsAsync(user);
            var res = await service.search("1", "yashanaht", "user@gmail.com", "User");

            Assert.IsNotNull(res);
            Assert.AreEqual("1", res.First().UserId);
        }
    }
}
