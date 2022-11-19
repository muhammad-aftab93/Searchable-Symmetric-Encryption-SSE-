using System;
using System.Diagnostics;
using SseScheme.Database.Entities;
using SseScheme.Services;

namespace SseScheme.UserSearch
{
	public class UserSearch
	{
		Sha256Service sha256Service;
		SseKeywordsService sseKeywordsService;

		public UserSearch()
		{
			sha256Service = new Sha256Service();
			sseKeywordsService = new SseKeywordsService();
        }

		public async Task Start()
		{
            if (Directory.Exists("UserSearch/Data"))
                Directory.CreateDirectory("UserSearch/Data");

            Console.WriteLine("Enter your keyword for search: ");
			var keyword = Console.ReadLine();
			var keywordHash = sha256Service.ComputeHash(keyword);
			Console.WriteLine();

			// Stopwatch
			var stopwatch = new Stopwatch();
			stopwatch.Start();

			var sseKeywordsList = await sseKeywordsService.GetSseKeywordsAsync(keywordHash);

			if (sseKeywordsList.Count == 0)
				Console.WriteLine("No record found!");
			else
			{
                if (!Directory.Exists("UserSearch/Cache"))
                    Directory.CreateDirectory("UserSearch/Cache");

                if (!Directory.Exists("UserSearch/Data"))
                    Directory.CreateDirectory("UserSearch/Data");

                   

                using (var sw = new StreamWriter("UserSearch/Cache/SearchSse.txt"))
                {
                    await sw.WriteLineAsync(string.Join("\n", sseKeywordsList));
                }

                //var sseKeywordsIds = new List<long>();
                //var hashKeywords = new List<string>();
                //var numFiles = new List<string>();
                //var numSearches = new List<string>();

                foreach (var item in sseKeywordsList)
				{
                    //sseKeywordsIds.Add(item.SseKeywordsId);
                    //hashKeywords.Add(item.SseKeyword);
                    //numFiles.Add(item.SseKeywordNumFiles);
                    //numSearches.Add((item.SseKeywordNumSearch + 1));

                    item.SseKeywordNumSearch = (Convert.ToInt32(item.SseKeywordNumSearch) + 1).ToString();
                }

                //using (var sw = new StreamWriter("UserSearch/Data/SseKeywordsId.txt"))
                //{
                //    await sw.WriteLineAsync(string.Join("\n", sseKeywordsIds));
                //}

                //using (var sw = new StreamWriter("UserSearch/Data/HashKeywords.txt"))
                //{
                //    await sw.WriteLineAsync(string.Join("\n", hashKeywords));
                //}

                //using (var sw = new StreamWriter("UserSearch/Data/NumFiles.txt"))
                //{
                //    await sw.WriteLineAsync(string.Join("\n", numFiles));
                //}

                //using (var sw = new StreamWriter("UserSearch/Data/NumSearch.txt"))
                //{
                //    await sw.WriteLineAsync(string.Join("\n", numSearches));
                //}

                if (File.Exists("DataOwner/Data/UpdatedSseKeywords.txt"))
                    File.Delete("DataOwner/Data/UpdatedSseKeywords.txt");

                using (var sw = new StreamWriter("UserSearch/Cache/UpdatedSseKeywords.txt"))
                {
                    foreach (var item in sseKeywordsList)
                        await sw.WriteLineAsync($"{item.SseKeywordsId} {item.SseKeyword} {item.SseKeywordNumFiles} {item.SseKeywordNumSearch}");

                    // Updated copy to send to CSP (data owner)
                    File.Copy("UserSearch/Cache/UpdatedSseKeywords.txt", "DataOwner/Data/UpdatedSseKeywords.txt");
                }

                // Calculating Kw=Sha256 (keyword + numsearch) - line # 80
            }


        }
	}
}

