using System;
using SseScheme.Database.Entities;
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

        public async Task<List<SseCspKeywords>> GetSseCspKeywordsAsync(List<string> cspKeywordsAddress)
        {
            return await _provider.GetSseCspKeywordsAsync(cspKeywordsAddress);
        }
    }
}