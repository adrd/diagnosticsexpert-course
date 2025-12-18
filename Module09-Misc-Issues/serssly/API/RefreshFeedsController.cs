using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.SyndicationFeed;
using Microsoft.SyndicationFeed.Atom;
using Microsoft.SyndicationFeed.Rss;
using serssly.Data;
using serssly.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;

namespace serssly.API
{
    public class FeedUpdate
    {
        public string FeedName { get; set; } = "";
    }

    [Route("api/refresh-feeds")]
    [AllowAnonymous]
    [ApiController]
    public class RefreshFeedsController : ControllerBase
    {
        private readonly ApplicationDbContext context;

        public RefreshFeedsController(ApplicationDbContext context) => this.context = context;

        public async Task<ActionResult<IEnumerable<FeedUpdate>>> GetAsync(CancellationToken ct)
        {
            Feed[] feeds = context.Feeds.Where(f => f.Id == 1 || f.Id == 2 || f.Id == 4 || f.Id == 5).ToArray();
            List<Task<FeedUpdate>> tasks = new List<Task<FeedUpdate>>(feeds.Length);
            foreach (Feed? f in feeds)
            {
                CancellationTokenSource lcts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                tasks.Add(UpdateFeed(f, lcts.Token));
            }

            // FIXME check the lastrefreshtime
            List<FeedUpdate> result = new List<FeedUpdate>(tasks.Count);
            while (tasks.Count > 0)
            {
                Task<FeedUpdate> t = await Task.WhenAny(tasks);
                tasks.Remove(t);
                result.Add(t.Result);
            }

            await context.SaveChangesAsync();

            return result;
        }

        private async Task<FeedUpdate> UpdateFeed(Feed feed, CancellationToken ct)
        {
            FeedItem? lastFeedItem = context.Entry(feed).Collection(f => f.FeedItems).Query()
                                      .OrderByDescending(fi => fi.PublishDateUtc).FirstOrDefault();
            DateTime lastFeedItemPublishDate = DateTime.SpecifyKind(lastFeedItem?.PublishDateUtc ?? DateTime.MinValue, DateTimeKind.Utc);

            using HttpClient httpClient = new HttpClient();

            await foreach (FeedItem item in RssAtomFunctions.GetFeedItems(httpClient, feed, lastFeedItemPublishDate.AddSeconds(1.0)))
            {
                context.FeedItems.Add(item);
            }

            feed.LastRefreshTimeUtc = DateTime.UtcNow;

            return new FeedUpdate { FeedName = feed.Link };
        }
    }
}
