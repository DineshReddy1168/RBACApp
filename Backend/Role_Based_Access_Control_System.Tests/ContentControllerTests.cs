using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Role_Based_Access_Control_System.Controllers;
using Role_Based_Access_Control_System.Data;
using Role_Based_Access_Control_System.DTOS;
using Role_Based_Access_Control_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;

namespace Role_Based_Access_Control_System.Tests
{
    [TestClass]
    public class ContentControllerTests
    {
        private ContentController _controller;
        private ApplicationDbContext _db;

        [TestInitialize]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _db = new ApplicationDbContext(options);
            _controller = new ContentController(_db);

            // Set up a default user context for authenticated endpoints
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, "TestUser"),
                new Claim(ClaimTypes.Role, "Admin")
            };

            var identity = new ClaimsIdentity(claims, "Test");
            var user = new ClaimsPrincipal(identity);

            _controller.ControllerContext = new ControllerContext()
            {
                HttpContext = new DefaultHttpContext { User = user }
            };
        }

        [TestCleanup]
        public void Cleanup()
        {
            _db.Dispose();
        }

        [TestMethod]
        public async Task GetAll_ReturnsAllContentItems()
        {
            // Arrange
            _db.ContentItems.Add(new ContentItem { Title = "Item1", Body = "Body1", CreatedAt = DateTime.UtcNow, CreatedBy = "TestUser" });
            _db.ContentItems.Add(new ContentItem { Title = "Item2", Body = "Body2", CreatedAt = DateTime.UtcNow, CreatedBy = "TestUser" });
            await _db.SaveChangesAsync();

            // Act
            var result = await _controller.GetAll() as OkObjectResult;

            // Assert
            Assert.IsNotNull(result);
            var items = result.Value as List<ContentItem>;
            Assert.AreEqual(2, items.Count);
        }

        [TestMethod]
        public async Task Get_ReturnsItem_WhenExists()
        {
            var item = new ContentItem { Title = "TestItem", Body = "Body", CreatedAt = DateTime.UtcNow, CreatedBy = "TestUser" };
            _db.ContentItems.Add(item);
            await _db.SaveChangesAsync();

            var result = await _controller.Get(item.Id) as OkObjectResult;

            Assert.IsNotNull(result);
            var returnedItem = result.Value as ContentItem;
            Assert.AreEqual("TestItem", returnedItem.Title);
        }

        [TestMethod]
        public async Task Create_AddsNewItem()
        {
            var newItem = new ContentItem { Title = "New Title", Body = "New Body" };

            var result = await _controller.Create(newItem) as OkObjectResult;

            Assert.IsNotNull(result);
            var created = result.Value as ContentItem;
            Assert.AreEqual("New Title", created.Title);
            Assert.AreEqual("TestUser", created.CreatedBy);

            var dbItem = await _db.ContentItems.FindAsync(created.Id);
            Assert.IsNotNull(dbItem);
        }

        [TestMethod]
        public async Task Update_ChangesTitleAndBody()
        {
            var item = new ContentItem { Title = "Old", Body = "Old Body", CreatedAt = DateTime.UtcNow, CreatedBy = "TestUser" };
            _db.ContentItems.Add(item);
            await _db.SaveChangesAsync();

            var updated = new ContentItem { Title = "New", Body = "New Body" };

            var result = await _controller.Update(item.Id, updated) as OkObjectResult;

            Assert.IsNotNull(result);
            var updatedItem = result.Value as ContentItem;
            Assert.AreEqual("New", updatedItem.Title);
            Assert.AreEqual("New Body", updatedItem.Body);
        }

        [TestMethod]
        public async Task Delete_RemovesItem()
        {
            var item = new ContentItem { Title = "Delete Me", Body = "To be deleted", CreatedAt = DateTime.UtcNow, CreatedBy = "TestUser" };
            _db.ContentItems.Add(item);
            await _db.SaveChangesAsync();

            var result = await _controller.Delete(item.Id) as OkResult;

            Assert.IsNotNull(result);
            var deleted = await _db.ContentItems.FindAsync(item.Id);
            Assert.IsNull(deleted);
        }
        [TestMethod]
        public async Task Filter_ReturnsFilteredItems()
        {
            // Arrange
            _db.ContentItems.Add(new ContentItem
            {
                Title = "C# Basics",
                Body = "Learn C#",
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "Alice"
            });

            _db.ContentItems.Add(new ContentItem
            {
                Title = "Java Advanced",
                Body = "Learn Java",
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "Bob"
            });

            await _db.SaveChangesAsync();

            var filter = new ContentFilterRequest
            {
                Search = "C#",
                Page = 1,
                PageSize = 10
            };

            // Act
            var result = await _controller.Filter(filter) as OkObjectResult;

            // Assert
            Assert.IsNotNull(result);

            var json = JsonSerializer.Serialize(result.Value);
            using var doc = JsonDocument.Parse(json);

            Assert.IsTrue(doc.RootElement.TryGetProperty("items", out var itemsElement), "Property 'items' not found in response.");
            Assert.AreEqual(1, itemsElement.GetArrayLength());

            var firstItem = itemsElement[0];
            Assert.IsTrue(firstItem.TryGetProperty("Title", out var titleProperty), "Property 'Title' not found in first item.");
            Assert.AreEqual("C# Basics", titleProperty.GetString());
        }


    }
}
