using System;
using SseScheme.Database.Data;

namespace SseScheme.Database.Providers
{
    public class SseKeywordsProvider
    {
        private readonly SDbContext _dbContext;

        public SseKeywordsProvider()
        {
            _dbContext = new SDbContext();
        }
    }
}

