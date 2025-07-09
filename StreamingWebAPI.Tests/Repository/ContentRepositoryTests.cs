//using Microsoft.EntityFrameworkCore;
//using StreamingWebAPI.Data;
//using StreamingWebAPI.Models;
//using StreamingWebAPI.Repository;
//using StreamingWebAPI.Repository.IRepository;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace StreamingWebAPI.Tests.Repository
//{
//    [TestFixture]
//    class ContentRepositoryTests
//    {

//        private readonly List<Content> _contentList = new List<Content>()
//        {

//             new Content
//                {
//                    Id = 1,
//                    Title = "video1",
//                    Description = "video1 description",
//                    Genre = "genre1",
//                    Language = "language1",
//                    VideoUrl = "videoUrl1",
//                    ThumbnailUrl = "thumbnailUrl1",
//                    ContentType = "contentType1",
//                    Duration = new TimeOnly(1, 20),
//                    ReleaseDate = new DateOnly(2020, 12, 10)
//                },
//                new Content
//                {
//                    Id = 2,
//                    Title = "video2",
//                    Description = "video2 description",
//                    Genre = "genre2",
//                    Language = "language2",
//                    VideoUrl = "videoUrl2",
//                    ThumbnailUrl = "thumbnailUrl2",
//                    ContentType = "contentType2",
//                    Duration = new TimeOnly(1, 40),
//                    ReleaseDate = new DateOnly(2022, 10, 25)
//                }
//        };
//        private ApplicationDbContext GetDbContext()
//        {
//            var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()).Options;
//            var context = new ApplicationDbContext(options);
//            context.Database.EnsureCreated();
//            if (context.Contents.Count() < 2)
//            {
//                context.Contents.AddRange(_contentList);
//                context.SaveChanges();
//            }
//            return context;
//        }

//        [Test]
//        public async Task contentRepository_GetAllAsync_ReturnsContentCollection()
//        {
//            var context = GetDbContext();
//            var contentRepository = new ContentRepository(context);
//            var result = await contentRepository.GetAllAsync();
//            Assert.That(result, Is.Not.Null);
//            Assert.That(result.Count() > 0, Is.True);
//        }

//        [Test]
//        public async Task contentRepository_GetAsync_ReturnsContent()
//        {
//            var id = 1;
//            var expectedGenre = _contentList[0].Genre;
//            var context = GetDbContext();
//            var contentRepository = new ContentRepository(context);
//            var result = await contentRepository.GetAsync(u => u.Id == id);
//            Assert.That(result, Is.Not.Null);
//            Assert.That(result.Genre == expectedGenre, Is.True);
//        }
        
//        [Test]
//        public async Task contentRepository_DeleteAsync_DeleteContent()
//        {
//            var id = 2;
//            var context = GetDbContext();
//            var initialLength = context.Contents.Count();
//            var contentRepository = new ContentRepository(context);
//            Content content = await contentRepository.GetAsync(c => c.Id == id);
//            await contentRepository.DeleteAsync(content);
//            var finalLength = context.Contents.Count();
//            Assert.That(finalLength < initialLength, Is.True);
//            Assert.That(context.Contents.Contains(content), Is.False);
//        }

//        [Test]
//        public async Task contentRepository_CreateAsync_CreateContent()
//        {
//            var newContent = new Content
//            {
//                Id = 3,
//                Title = "video3",
//                Description = "video3 description",
//                Genre = "genre3",
//                Language = "language3",
//                VideoUrl = "videoUrl3",
//                ThumbnailUrl = "thumbnailUrl3",
//                ContentType = "contentType3",
//                Duration = new TimeOnly(1, 20),
//                ReleaseDate = new DateOnly(2020, 12, 10)
//            };
//            var context = GetDbContext();
//            var initialLength = context.Contents.Count();
//            var contentRepository = new ContentRepository(context);
//            await contentRepository.CreateAsync(newContent);
//            var finalLength = context.Contents.Count();
//            Assert.That(finalLength > initialLength, Is.True);
//            Assert.That(context.Contents.Contains(newContent), Is.True);
//        }

//        [Test]
//        public async Task contentRepository_UpdateAsync_UpdateContent()
//        {
//            var newLanguage = "TestLanguage";
//            var context = GetDbContext();
//            var contentRepository = new ContentRepository(context);
//            var existingContent = await contentRepository.GetAsync(u => u.Id == 1, tracked:false);
//            existingContent.Language = newLanguage;
//            var result = await contentRepository.UpdateContent(existingContent);
//            Assert.That(result, Is.Not.Null);
//            Assert.That(result.Language == newLanguage, Is.True);
//        }
//    }
//}
