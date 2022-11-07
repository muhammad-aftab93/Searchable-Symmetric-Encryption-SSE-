using System;
using SseScheme.Database.Providers;

namespace SseScheme.Services
{
    public class SseKeywordsService
    {
        private readonly SseKeywordsProvider _provide;

        public SseKeywordsService()
        {
            _provide = new SseKeywordsProvider();
        }
    }
}

