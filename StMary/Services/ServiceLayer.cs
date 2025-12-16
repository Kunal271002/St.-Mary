using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using System.Text.Json;
using StMary.Data;
using StMary.Models;
using System;
using Newtonsoft.Json;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Linq;

namespace StMary.Services
{
    public interface IServiceLayer
    {
        IList<Article> GetContents(int? contentType);
        Task<IList<Article>?> GetArticles(Func<Article, bool> predicate);
        Task<IList<Article>> GetDetailedArticlesAsync();
        Task<Article?> GetDetailedArticlesAsync(int id);
        Task<IList<Article>?> GetDetailedArticlesAsync(Expression<Func<Article, bool>> predicate);
        Task<IList<Article>> SetArticles(List<Article> articles);
        Task<Article> SetArticles(Article article);
        Task<bool> RemoveArticleAsync(Func<Article, bool> predicate);
        Task<IList<SchoolEvent>> GetDetailedEventsAsync();
        Task<SchoolEvent> GetDetailedEventsAsync(int id);
        Task<Article?> GetDetailedSubjectsAsync(string subject);
    }

    public class ServiceLayer : IServiceLayer
    {
        private readonly ApplicationDbContext _db;
        private readonly IConfiguration _configuration;
        public ServiceLayer(ApplicationDbContext applicationDbContext, IConfiguration configuration)
        {
            _db = applicationDbContext;
            _configuration = configuration;
        }
        public IList<Article?> GetContents(int? contentType)
        {
            var c = _db.Contents.Where(a => a.Type == contentType);
            return c.Select(a => JsonConvert.DeserializeObject<Article>(a.Post)).ToList();
        }
        public async Task<IList<Article>> GetArticles(Func<Article, bool> predicate)
        {
            return await Task.Run(() => _db.Articles.Where(predicate).ToList());
        }
        public async Task<IList<Article>> SetArticles(List<Article> articles)
        {
            _db.Contents.AddRange(articles.Select(a => new Content
            {
                Type = (int)ContentType.Article,
                Post = JsonConvert.SerializeObject(a),
                Created = DateTime.Now,
                Modified = DateTime.Now
            }));
            await _db.SaveChangesAsync();
            return articles;
        }
        public async Task<Article> SetArticles(Article article)
        {
            _db.Contents.Add(new Content
            {
                Type = (int)ContentType.Article,
                Post = JsonConvert.SerializeObject(article),
                Created = DateTime.Now,
                Modified = DateTime.Now
            });
            await _db.SaveChangesAsync();
            return article;
        }
        public async Task<bool> RemoveArticleAsync(Func<Article, bool> predicate)
        {
            var article = _db.Contents.Where(a => a.Type == (int)ContentType.Article)
                                      .Select(a => JsonConvert.DeserializeObject<Article>(a.Post))
                                      .FirstOrDefault(predicate);
            if (article != null)
            {
                var content = _db.Contents.FirstOrDefault(c => c.Type == (int)ContentType.Article && JsonConvert.DeserializeObject<Article>(c.Post).Id == article.Id);
                if (content != null)
                {
                    _db.Contents.Remove(content);
                    await _db.SaveChangesAsync();
                    return true;
                }
            }
            return false;
        }
        public async Task<IList<Article>?> GetDetailedArticlesAsync(Expression<Func<Article, bool>> predicate)
        {
            try
            {
                return await _db.Articles
                    .Include(a => a.Notes)
                    .Include(a => a.Activity)
                        .ThenInclude(act => act.Benefits)
                    .Include(a => a.Activity)
                        .ThenInclude(act => act.Schedules)
                    .Where(predicate)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                // Consider adding logging here
                return null;
            }
        }

        public async Task<Article?> GetDetailedArticlesAsync(int id)
        {
            try
            {
                return await _db.Articles
                    .Include(a => a.Notes)
                    .Include(a => a.Activity)
                        .ThenInclude(act => act.Benefits)
                    .Include(a => a.Activity)
                        .ThenInclude(act => act.Schedules)
                    .FirstOrDefaultAsync(a => a.Id == id);
            }
            catch (Exception ex)
            {
                // Consider adding logging here
                return null;
            }
        }

        public async Task<IList<Article>> GetDetailedArticlesAsync()
        {
            var articles = _db.Contents.Where(a => a.Type == (int)ContentType.Article && a.IsDeleted == false)
                                       .Select(a => JsonConvert.DeserializeObject<Article>(a.Post))
                                       .ToList();
            return await Task.Run(() => articles);
        }
        public async Task<IList<SchoolEvent>> GetDetailedEventsAsync()
        {
            var events = await _db.SchoolEvents.Where(a => a.VideoThumbnail != "#")
                                  .Include(e => e.Author)
                                  .ToListAsync();
            return events;
        }
        public async Task<SchoolEvent> GetDetailedEventsAsync(int id)
        {
            var events = await _db.SchoolEvents
                .Include(e => e.Author)
                .FirstOrDefaultAsync(a => a.VideoThumbnail != "#" && a.Id.Equals(id));
            return events;
        }


        public async Task<Article?> GetDetailedSubjectsAsync(string subject)
        {
            var subjects = _db.Articles.Where(a => a.Category == subject).FirstOrDefault();
            return await Task.Run(() => subjects);
        }
    }
}
