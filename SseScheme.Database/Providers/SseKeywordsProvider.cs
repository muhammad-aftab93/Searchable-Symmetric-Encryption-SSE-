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

        public async Task InsertUpdateSseKeywordsByListAsync(List<string> sseKeywordsList)
        {
            var entitiesList = new List<SseKeywords>();
            foreach (var sseKeyword in sseKeywordsList)
            {
                var sseKeywords = sseKeyword.Split(' ');
                var entity = new SseKeywords();

                // checks if keyword already exists in entities list
                if (!entitiesList.Any(x => x.SseKeyword == sseKeywords[0]))
                {
                    var dbEntity = _dbContext.SseKeywords.Where(x => x.SseKeyword == sseKeywords[0]).FirstOrDefault();

                    if (dbEntity is not null)
                    {
                        dbEntity.SseKeywordNumFiles = Convert.ToString(Convert.ToInt32(dbEntity.SseKeywordNumFiles) + Convert.ToInt32(sseKeywords[1]));
                        dbEntity.SseKeywordNumSearch = sseKeywords[2];
                        entitiesList.Add(dbEntity);
                    }
                    else
                    {
                        entity.SseKeyword = sseKeywords[0];
                        entity.SseKeywordNumFiles = sseKeywords[1];
                        entity.SseKeywordNumSearch = sseKeywords[2];
                        entitiesList.Add(entity);
                    }
                }
            }

            _dbContext.SseKeywords.UpdateRange(entitiesList);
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

