using System;
namespace SseScheme.Services
{
	public class HelperFunctions
	{
		// Not in use.
		public async Task<int> SearchWordsInFiles(string word, string directoryPath, string pattern = "*.txt")
		{
			int filesCount = 0;
			var directoryInfo = new DirectoryInfo(directoryPath);
			var files = directoryInfo.GetFiles(pattern);

			foreach(var file in files)
			{
				var content = await File.ReadAllTextAsync(file.FullName);
				if (content.Contains(word))
					filesCount++;
			}

			return filesCount;
		}
	}
}

