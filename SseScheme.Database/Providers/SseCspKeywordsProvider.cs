using System;
using SseScheme.Database.Data;

namespace SseScheme.Database.Providers
{
    public class SseCspKeywordsProvider
    {
        private readonly SDbContext _dbContext;

        public SseCspKeywordsProvider()
        {
            _dbContext = new SDbContext();
        }
    }
}

