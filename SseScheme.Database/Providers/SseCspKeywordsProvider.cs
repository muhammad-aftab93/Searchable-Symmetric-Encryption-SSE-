using System;
using Microsoft.EntityFrameworkCore;
using SseScheme.Database.Data;
using SseScheme.Database.Entities;

namespace SseScheme.Database.Providers
{
    public class SseCspKeywordsProvider
    {
        private readonly SDbContext _dbContext;

        public SseCspKeywordsProvider()
        {
            _dbContext = new SDbContext();
        }

        public async Task AddSseCspKeywordsByListAsync(List<string> sseCspKeywordsList)
        {
            var entitiesList = new List<SseCspKeywords>();
            foreach (var sseCspKeyword in sseCspKeywordsList)
            {
                var sseCspKeywords = sseCspKeyword.Split(' ');
                var entity = new SseCspKeywords();
                entity.CspKeywordsAddress = sseCspKeywords[0];
                entity.CspKeywordValue = sseCspKeywords[1];
                entitiesList.Add(entity);
            }

            await _dbContext.SseCspKeywords.AddRangeAsync(entitiesList);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<SseCspKeywords>> GetSseCspKeywordsAsync(List<string> cspKeywordsAddress)
        {
            return await _dbContext.SseCspKeywords.Where(x => cspKeywordsAddress.Contains(x.CspKeywordsAddress)).ToListAsync();
        }

        public async Task TruncateSseCspKeywordsTable()
        {
            _dbContext.Database.ExecuteSqlRaw("TRUNCATE TABLE SseCspKeywords");
            await _dbContext.SaveChangesAsync();
        }
    }
}