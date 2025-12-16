using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StMary.Data;
using StMary.Models;
using System;
using System.Linq;

namespace StMary.Areas.Manage.Data
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
            {
                if (context == null || context.Contents == null)
                {
                    throw new ArgumentNullException("Null StMary.ManageContext");
                }

                // Look for any Contents.
                if (context.Contents.Any())
                {
                    return;   // DB has been seeded
                }

                context.Contents.AddRange(
                    new Content
                    {
                        Id = 1,
                        Post = "{}",
                        Type = (int)ContentType.Article,
                        Created = DateTime.Now,
                        Modified = DateTime.Now,
                        Url = string.Empty,
                        IsDeleted = false
                    }
                );
                context.SaveChanges();
            }
        }
    }
}
