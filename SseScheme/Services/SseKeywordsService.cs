using System;
using SseScheme.Database.Entities;
using SseScheme.Database.Providers;

namespace SseScheme.Services
{
    public class SseKeywordsService
    {
        private readonly SseKeywordsProvider _provider;

        public SseKeywordsService()
        {
            _provider = new SseKeywordsProvider();
        }

        public async Task AddSseKeywordsByListAsync(List<string> sseKeywordsList)
        {
            await _provider.AddSseKeywordsByListAsync(sseKeywordsList);
        }

        public async Task TruncateSseKeywordsTable()
        {
            await _provider.TruncateSseKeywordsTable();
        }

        public async Task<List<SseKeywords>> GetSseKeywordsAsync(string keywordHash)
        {
            return await _provider.GetSseKeywordsAsync(keywordHash);   
        }

        public async Task UpdateSseKeywords(List<SseKeywords> sseKeywordsList)
        {
            await _provider.UpdateSseKeywords(sseKeywordsList);
        }
    }
}

