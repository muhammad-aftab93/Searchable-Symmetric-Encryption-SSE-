using System;
using SseScheme.Database.Providers;

namespace SseScheme.Services
{
    public class SseCspKeywordsService
    {
        private readonly SseCspKeywordsProvider _provider;

        public SseCspKeywordsService()
        {
            _provider = new SseCspKeywordsProvider();
        }

        public async Task AddSseCspKeywordsByListAsync(List<string> sseCspKeywordsList)
        {
            await _provider.AddSseCspKeywordsByListAsync(sseCspKeywordsList);
        }

        public async Task TruncateSseCspKeywordsTable()
        {
            await _provider.TruncateSseCspKeywordsTable();
        }
    }
}