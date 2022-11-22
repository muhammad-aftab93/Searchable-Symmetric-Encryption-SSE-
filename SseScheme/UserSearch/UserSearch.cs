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
        SseCspKeywordsService sseCspKeywordsService;
        string key = string.Empty;
        string iv = string.Empty;


		public UserSearch()
		{
			sha256Service = new Sha256Service();
			sseKeywordsService = new SseKeywordsService();
            sseCspKeywordsService = new SseCspKeywordsService();

            key = "";
            iv = "";
        }

		public async Task Start()
		{
            if (Directory.Exists("UserSearch/Data"))
                Directory.CreateDirectory("UserSearch/Data");

            Console.WriteLine("Enter your keyword for search: ");
			var keyword = Console.ReadLine();
			var keywordHash = sha256Service.ComputeHash(keyword);   // Computing hash of the keyword
			Console.WriteLine();

			// Stopwatch
			var stopwatch = new Stopwatch();
			stopwatch.Start();

			var sseKeywordsList = await sseKeywordsService.GetSseKeywordsAsync(keywordHash); // Searching sse keyword in the database against that hash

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

                var sseKeywordsIds = new List<long>();
                var hashKeywords = new List<string>();
                var numFiles = new List<string>();
                var numSearches = new List<string>();

                foreach (var item in sseKeywordsList)
				{
                    sseKeywordsIds.Add(item.SseKeywordsId);
                    hashKeywords.Add(item.SseKeyword);
                    numFiles.Add(item.SseKeywordNumFiles);
                    item.SseKeywordNumSearch = (Convert.ToInt32(item.SseKeywordNumSearch) + 1).ToString();
                    numSearches.Add((item.SseKeywordNumSearch));
                }

                if (File.Exists("DataOwner/Data/UpdatedSseKeywords.txt"))
                    File.Delete("DataOwner/Data/UpdatedSseKeywords.txt");

                using (var sw = new StreamWriter("UserSearch/Cache/UpdatedSseKeywords.txt"))
                {
                    foreach (var item in sseKeywordsList)
                        await sw.WriteLineAsync($"{item.SseKeywordsId} {item.SseKeyword} {item.SseKeywordNumFiles} {item.SseKeywordNumSearch}");

                    // Updated copy to send to CSP (data owner)
                    File.Copy("UserSearch/Cache/UpdatedSseKeywords.txt", "DataOwner/Data/UpdatedSseKeywords.txt");
                }

                ////////////////////////////////////////////////////////////////
                ////////// Calculating Kw=Sha256 (keyword + numsearch) /////////
                //////////////////////////////////////////////////////////////// 
                // Searching
                var keywordNumSearch = new List<string>();
                for (int i = 0; i < hashKeywords.Count; i++)
                    keywordNumSearch.Add($"{hashKeywords[i]} {numSearches}");

                var kw = new List<string>();
                foreach (var i in hashKeywords)
                    kw.Add(sha256Service.ComputeHash(i));
                //var kw = new List<string>();
                //foreach (var item in keywordNumSearch)
                //    kw.Add(
                //            sha256Service.ComputeHash(item)
                //        );

                // Updating
                var keywordIncNumSearch = new List<string>();
                for (int i = 0; i < hashKeywords.Count; i++)
                    keywordIncNumSearch.Add($"{hashKeywords[i]} {sseKeywordsList[i].SseKeywordNumSearch}");

                var updatedKw = new List<string>();
                for(int i = 0; i < keywordIncNumSearch.Count; i++)
                    updatedKw.Add(
                        sha256Service.ComputeHash(hashKeywords[i])
                        );

                ////////////////////////////////////////////////////////////////
                // Calculating csp_keywords_address = sha256 (Kw + numfiles) ///
                //////////////////////////////////////////////////////////////// 
                // Searching
                var kwNumFiles = new List<string>();
                for (int i = 0; i < kw.Count; i++)
                    kwNumFiles.Add($"{kw[i]} {numFiles[i]}");

                var cspKeywordsAddress = new List<string>();
                foreach (var item in kwNumFiles)
                    cspKeywordsAddress.Add(
                            sha256Service.ComputeHash(item.Split(" ")[0])
                        );

                // Updating
                var updatedKwNumFiles = new List<string>();
                for (int i = 0; i < updatedKw.Count; i++)
                    updatedKwNumFiles.Add($"{updatedKw[i]} {numFiles[i]}");

                var updatedCspKeywordsAddress = new List<string>();
                foreach(var item in updatedKwNumFiles)
                    updatedCspKeywordsAddress.Add(
                            sha256Service.ComputeHash(item)
                        );

                var searchCsp = await sseCspKeywordsService.GetSseCspKeywordsAsync(cspKeywordsAddress);

                // Line # 160
                // Decoding the filename
                // foreach (var item in searchCsp)
                // {
                //     if (!Directory.Exists("UserSearch/Tmp"))
                //         Directory.CreateDirectory("UserSearch/Tmp");

                    // list of encrypted filenames containing the searched keyword
                    // var encryptedFilenames = searchCsp.Select(x => x.CspKeywordValue);

                    // list of plaintext filenames containing the searched keyword

                // }

                if (!Directory.Exists("UserSearch/Tmp"))
                        Directory.CreateDirectory("UserSearch/Tmp");

                // list of encrypted filenames containing the searched keyword
                var encryptedFilenames = searchCsp.Select(x => x.CspKeywordValue);

                // list of plaintext filenames containing the searched keyword
                var decryptedFilenames = new List<string>();
                // foreach(var encryptedFilename in encryptedFilenames)
                //     decryptedFilenames.Add(

                //     );

            }


        }
	}
}

