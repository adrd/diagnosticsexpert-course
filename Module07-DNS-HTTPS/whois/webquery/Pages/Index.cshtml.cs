using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using System;
using System.ComponentModel.DataAnnotations;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace webquery.Pages
{
    public class Query
    {
        [Required, StringLength(200)]
        public string WhoisQuery { get; set; }

        public string Result { get; set; }
    }

    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(ILogger<IndexModel> logger)
        {
            this._logger = logger;
        }

        [BindProperty]
        public Query Query { get; set; }

        public void OnGet()
        {
            this.Query = new Query();
        }

        public async Task OnPostAsync()
        {
            string path = Environment.GetEnvironmentVariable("ASPNETCORE_Kestrel__Certificates__Default__Path");
            string password = Environment.GetEnvironmentVariable("ASPNETCORE_Kestrel__Certificates__Default__Password");

            this._logger.LogInformation("Certificate path {0}", path);
            this._logger.LogInformation("Certificate password {0}", password);

            using X509Certificate2 cert2 = new X509Certificate2(path, password);

            HttpClientHandler handler = new HttpClientHandler();
            handler.ClientCertificates.Add(cert2);
            handler.ClientCertificateOptions = ClientCertificateOption.Manual;
            HttpClient httpClient = new HttpClient(handler);

            using HttpResponseMessage resp = await httpClient.GetAsync($"https://whoisit/whois/{this.Query.WhoisQuery}");
            this.Query.Result = await resp.Content.ReadAsStringAsync();
        }
    }
}
