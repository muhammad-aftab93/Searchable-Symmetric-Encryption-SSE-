using System;
using System.Diagnostics;

namespace SseScheme.DataOwner
{
	public class Insert
	{
		public Insert()
		{
		}

		public async Task Start()
		{
			Console.WriteLine("\nInserting New Files:");

			var stopwatch = new Stopwatch();
			stopwatch.Start();

			string dirPath = "DataOwner/DataFilesNew/";
			var dirInfo = new DirectoryInfo(dirPath);
			var filesInfo = dirInfo.GetFiles();
			Console.WriteLine($"Total number of files: {filesInfo.Count()}");

			var swFileEncryption = new Stopwatch();

		}
	}
}

