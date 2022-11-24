using System;
using Microsoft.EntityFrameworkCore;
using SseScheme.Database.Data;
using SseScheme.Database.Entities;

namespace SseScheme.Database.Providers
{
    public class SseKeywordsProvider
    {
        private readonly SDbContext _dbContext;

        public SseKeywordsProvider()
        {
            _dbContext = new SDbContext();
        }

        public async Task AddSseKeywordsByListAsync(List<string> sseKeywordsList)
        {
            var entitiesList = new List<SseKeywords>();
            foreach (var sseKeyword in sseKeywordsList)
            {
                var sseKeywords = sseKeyword.Split(' ');
                var entity = new SseKeywords();
                entity.SseKeyword = sseKeywords[0];
                entity.SseKeywordNumFiles = sseKeywords[1];
                entity.SseKeywordNumSearch = sseKeywords[2];
                entitiesList.Add(entity);
            }

            await _dbContext.SseKeywords.AddRangeAsync(entitiesList);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<SseKeywords>> GetSseKeywordsAsync(string keywordHash)
        {
            return await _dbContext.SseKeywords.Where(x => x.SseKeyword.Contains(keywordHash)).ToListAsync();
        }

        public async Task TruncateSseKeywordsTable()
        {
            _dbContext.Database.ExecuteSqlRaw("TRUNCATE TABLE SseKeywords");
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateSseKeywords(List<SseKeywords> sseKeywordsList)
        {
            _dbContext.UpdateRange(sseKeywordsList);
            await _dbContext.SaveChangesAsync();
        }
    }
}

