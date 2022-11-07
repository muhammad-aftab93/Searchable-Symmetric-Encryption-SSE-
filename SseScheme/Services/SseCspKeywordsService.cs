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
    }
}

