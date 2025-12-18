using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using serssly.Data;
using serssly.Models;
using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;

namespace serssly.Pages.Feeds
{
    public class FeedVM
    {
        [Required]
        public FeedType Type { get; set; }

        [StringLength(200)]
        public string? Title { get; set; }

        [Required, Url, StringLength(500)]
        public string? Link { get; set; }
    }

    public class AddFeedModel : PageModel
    {
        private readonly ApplicationDbContext context;

        public AddFeedModel(ApplicationDbContext context)
        {
            this.context = context;
        }

        public IActionResult OnGet()
        {
            return this.Page();
        }

        [BindProperty]
        public FeedVM Feed { get; set; } = null!;

        public async Task<IActionResult> OnPostAsync()
        {
            Debug.WriteLine($"Request path and query: {HttpContext.Request.Path} {HttpContext.Request.QueryString}");
            Debugger.Break();

            if (!this.ModelState.IsValid)
            {
                return this.Page();
            }

            string? userId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);

            Feed? feed = this.context.Feeds.FirstOrDefault(feed => feed.Link == this.Feed.Link!);
            if (feed == null)
            {
                Uri uri = new Uri(this.Feed.Link!);
                feed = new Feed { Type = this.Feed.Type, Title = this.Feed.Title ?? uri.Host, Link = this.Feed.Link! };

                try
                {
                    using HttpClient httpClient = new HttpClient();
                    await foreach (FeedItem _ in RssAtomFunctions.GetFeedItems(httpClient,feed, DateTime.SpecifyKind(DateTime.MinValue, DateTimeKind.Utc), 1)) ;
                }
                catch
                {
                    this.ModelState.AddModelError("Feed.Link", "The link is probably invalid or the destination server is not responding.");
                    return this.Page();
                }

                this.context.Feeds.Add(feed);
                this.context.UserFeeds.Add(new UserFeed { UserId = userId, Feed = feed });
                await this.context.SaveChangesAsync();
            }
            else if (!this.context.UserFeeds.Any(uf => uf.Feed == feed))
            {
                this.context.UserFeeds.Add(new UserFeed { UserId = userId, Feed = feed });
                await this.context.SaveChangesAsync();
            }

            return this.RedirectToPage("./List");
        }
    }
}
