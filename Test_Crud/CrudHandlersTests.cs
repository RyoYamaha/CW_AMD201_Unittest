using Xunit;
using Microsoft.EntityFrameworkCore;
using CrudCoursework.Data;
using CrudCoursework.Models;
using CrudCoursework.CQRS.Handlers;
using CrudCoursework.CQRS.Commands;
using CrudCoursework.CQRS.Queries;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace Test_Crud.Handlers
{
    public class CrudHandlersTests
    {
        // Helper tạo DbContext InMemory
        private UrlDbContext GetInMemoryDbContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<UrlDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;
            return new UrlDbContext(options);
        }

        [Fact]
        public async Task CreateUrlHandler_Should_AddUrl()
        {
            var context = GetInMemoryDbContext("CreateTestDb");
            var handler = new CreateUrlHandler(context);

            var command = new CreateUrlCommand
            {
                ShortCode = "abc123",
                OriginalUrl = "https://example.com"
            };

            var result = await handler.Handle(command);

            Assert.NotNull(result);
            Assert.Equal(command.ShortCode, result.ShortCode);
            Assert.Equal(command.OriginalUrl, result.OriginalUrl);
            Assert.Single(context.Urls);
        }

        [Fact]
        public async Task GetAllUrlsHandler_Should_ReturnAllUrls()
        {
            var context = GetInMemoryDbContext("GetAllTestDb");
            context.Urls.AddRange(
                new UrlMapping { ShortCode = "a1", OriginalUrl = "url1" },
                new UrlMapping { ShortCode = "b2", OriginalUrl = "url2" }
            );
            await context.SaveChangesAsync();

            var handler = new GetAllUrlsHandler(context);
            var query = new GetAllUrlsQuery();

            var result = await handler.Handle(query);

            Assert.Equal(2, result.Count);
            Assert.Contains(result, u => u.ShortCode == "a1");
            Assert.Contains(result, u => u.ShortCode == "b2");
        }

        [Fact]
        public async Task GetUrlByIdHandler_Should_ReturnUrl()
        {
            var context = GetInMemoryDbContext("GetByIdTestDb");
            var entity = new UrlMapping { ShortCode = "x1", OriginalUrl = "urlx" };
            context.Urls.Add(entity);
            await context.SaveChangesAsync();

            var handler = new GetUrlByIdHandler(context);
            var query = new GetUrlByIdQuery { Id = entity.Id };

            var result = await handler.Handle(query);

            Assert.NotNull(result);
            Assert.Equal(entity.ShortCode, result!.ShortCode);
        }

        [Fact]
        public async Task UpdateUrlHandler_Should_UpdateUrl()
        {
            var context = GetInMemoryDbContext("UpdateTestDb");
            var entity = new UrlMapping { ShortCode = "old", OriginalUrl = "oldurl" };
            context.Urls.Add(entity);
            await context.SaveChangesAsync();

            var handler = new UpdateUrlHandler(context);
            var command = new UpdateUrlCommand
            {
                Id = entity.Id,
                ShortCode = "new",
                OriginalUrl = "newurl"
            };

            var result = await handler.Handle(command);

            Assert.NotNull(result);
            Assert.Equal("new", result!.ShortCode);
            Assert.Equal("newurl", result.OriginalUrl);
        }

        [Fact]
        public async Task DeleteUrlHandler_Should_DeleteUrl()
        {
            var context = GetInMemoryDbContext("DeleteTestDb");
            var entity = new UrlMapping { ShortCode = "del", OriginalUrl = "urldel" };
            context.Urls.Add(entity);
            await context.SaveChangesAsync();

            var handler = new DeleteUrlHandler(context);
            var command = new DeleteUrlCommand { Id = entity.Id };

            var result = await handler.Handle(command);

            Assert.True(result);
            Assert.Empty(context.Urls);
        }

        [Fact]
        public async Task DeleteAllUrlsHandler_Should_DeleteAllUrls()
        {
            var context = GetInMemoryDbContext("DeleteAllTestDb");
            context.Urls.AddRange(
                new UrlMapping { ShortCode = "a", OriginalUrl = "urlA" },
                new UrlMapping { ShortCode = "b", OriginalUrl = "urlB" }
            );
            await context.SaveChangesAsync();

            var handler = new DeleteAllUrlsHandler(context);
            var command = new DeleteAllUrlsCommand();

            var result = await handler.Handle(command);

            Assert.True(result);
            Assert.Empty(context.Urls);
        }
    }
}
