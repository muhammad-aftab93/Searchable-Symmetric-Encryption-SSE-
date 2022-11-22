using System.Numerics;
using System.Security.Cryptography;
using System.Diagnostics;
using SseScheme.Services;

namespace SseScheme.DataOwner {
    public class Setup {
        AesEncryptionService aesService;
        Sha256Service sha256Service;
        HelperFunctions helperFunctions;
        string key = string.Empty;
        string iv = string.Empty;
        int numSearch = 0;

        public Setup()
        {
            aesService = new AesEncryptionService();
            sha256Service = new Sha256Service();
            helperFunctions = new HelperFunctions();
        }

        public async Task Start() {
            ///////////////////////////////////////////////////////////////////////////
            ///////////////////////////// Key Generation //////////////////////////////
            ///////////////////////////////////////////////////////////////////////////
            Console.WriteLine("Symmetric Searchable Encryption");
            Console.WriteLine("Do you want to generate new key? [y/n]");
            //var choice = Console.ReadLine();
            var choice = "y";

            if(choice == "y" || choice == "Y")
            {
                // Generating the key and the initialization vector
                (key, iv) = aesService.GenerateNewKey();
                File.WriteAllText("DataOwner/Keys/key.txt", key);
                File.WriteAllText("UserSearch/Keys/key.txt", key);
                File.WriteAllText("DataOwner/Keys/iv.txt", iv);
                File.WriteAllText("UserSearch/Keys/iv.txt", iv);
            }
            else
            {
                Console.WriteLine("Using old key.");
            }

            ///////////////////////////////////////////////////////////////////////////
            //////////////////////////// Timer Starts Here ////////////////////////////
            ///////////////////////////////////////////////////////////////////////////
            // Timer starts now
            var stopWatch = new Stopwatch();
            stopWatch.Start();

            // Files Encryption Timer
            var stopWatchFileEncryption = new Stopwatch();
            stopWatchFileEncryption.Start();

            ///////////////////////////////////////////////////////////////////////////
            ////////////////////////// Data Files Encryption //////////////////////////
            ///////////////////////////////////////////////////////////////////////////
            var directory = new DirectoryInfo("DataOwner/DataFiles");   // Getting the directory information
            var files = directory.GetFiles("*.txt"); // Getting all the text files
            var numFiles = files.Count();
            Console.WriteLine(@$"Total number of files: {numFiles}");

            // Computes CspKeyValue=EncKske {filename+numFiles}
            if (Directory.Exists("Data") && File.Exists("DataOwner/Data/CspKeyValue.txt"))
                File.Delete("DataOwner/Data/CspKeyValue.txt");

            // Deleting all previously encrypted files
            if (Directory.Exists("DataOwner/DataFilesEncrypted"))
            {
                var encryptedDirectory = new DirectoryInfo("DataOwner/DataFilesEncrypted");
                var oldEncryptedFiles = encryptedDirectory.GetFiles();
                foreach (var file in oldEncryptedFiles)
                    File.Delete($"DataOwner/DataFilesEncrypted/{file.Name}");
            }
            else
            {
                Directory.CreateDirectory("DataOwner/DataFilesEncrypted");
            }

            var filenames = new List<string>();
            var encryptedFilenames = new List<string>();

            if (File.Exists("DataOwner/Data/CspKeyValue.txt"))
                File.Delete("DataOwner/Data/CspKeyValue.txt");

            var wordFilenameHash = new List<(string, string)>();

            foreach (var file in files)
            {
                var filename = Path.GetFileNameWithoutExtension(file.Name);
                var plainContent = File.ReadAllText($"DataOwner/DataFiles/{file.Name}");

                // Encrypting file and copying the encrypted file into the DataOwner/DataFilesEncryped
                var encryptedContent = aesService.EncryptStringToBytes_Aes(plainContent, Convert.FromBase64String(key), Convert.FromBase64String(iv));

                var encryptedFile = $"DataOwner/DataFilesEncrypted/{filename}.aes";
                using var fs = new StreamWriter(encryptedFile);
                await fs.WriteLineAsync(Convert.ToBase64String(encryptedContent));

                // Removes punctuation from the content
                plainContent = new string(plainContent.Where(c => !char.IsPunctuation(c)).ToArray());

                // Removes Carriage Return from the content
                plainContent = plainContent.TrimEnd('\r', '\n');

                // Removes all the new lines from the content
                plainContent = plainContent.Replace("\n", "").Replace("\r", " ").Replace("\n\n", "");

                // Create word list of the file and removing the duplicate words
                var wordlist = plainContent.Split(" ").Distinct().Where(x => x != "").ToList();

                // number of words in the wordlist
                var count = wordlist.Count();

                // Creating word list file
                if (!Directory.Exists("DataOwner/Cache"))
                    Directory.CreateDirectory("DataOwner/Cache");

                using var sw = new StreamWriter($"DataOwner/Cache/{filename}.wl.txt");
                await sw.WriteLineAsync(string.Join("\n", wordlist));

                filenames.Add($"{filename}.txt");

                var encryptedFilename = string.Empty;
                // encrypting seperated filenames
                using (var sw1 = new StreamWriter("DataOwner/Cache/tmp.aes"))
                {
                    encryptedFilename = Convert.ToBase64String(
                        aesService.EncryptStringToBytes_Aes(filename, Convert.FromBase64String(key), Convert.FromBase64String(iv))
                        );
                    await sw1.WriteLineAsync(encryptedFilename);
                }

                if (!Directory.Exists("DataOwner/Data"))
                    Directory.CreateDirectory("DataOwner/Data");

                // CspKeyValue
                //var cspKeyValueList = new List<string>();
                using (var csp = new StreamWriter("DataOwner/Data/CspKeyValue.txt", true))
                {
                    for (int i = 0; i < wordlist.Count(); i++)
                    {
                        await csp.WriteLineAsync(encryptedFilename);
                        encryptedFilenames.Add(encryptedFilename);
                        wordFilenameHash.Add((wordlist[i], encryptedFilename));
                    }
                        
                }

                // Total number of words in file
                Console.WriteLine($"Number of words in file {filename}.wl.txt: {count}");

            }

            Console.WriteLine("Files encrypted successfully.");

            ///////////////////////////////////////////////////////////////////////////
            ////////////////////// Uploads Encrypted Files to CSP /////////////////////
            ///////////////////////////////////////////////////////////////////////////
            // Copying files: In real case, encrypted files will be uploaded to the clouds
            if (!Directory.Exists("UserSearch/DataFilesEncrypted"))
                Directory.CreateDirectory("UserSearch/DataFilesEncrypted");

            var encFiles = Directory.GetFiles("DataOwner/DataFilesEncrypted");
            foreach(var f in encFiles)
            {
                var source = $"DataOwner/DataFilesEncrypted/{Path.GetFileName(f)}";
                var destination = $"UserSearch/DataFilesEncrypted/{Path.GetFileName(f)}";
                File.Copy(source, destination, true);
            }

            // Time taken to encrypt all the files
            stopWatchFileEncryption.Stop();
            Console.WriteLine("Time taken for encrypting all the files: " + stopWatchFileEncryption.ElapsedMilliseconds + " milliseconds");


            ///////////////////////////////////////////////////////////////////////////
            /////////////////////// Creating combined word lists //////////////////////
            ///////////////////////////////////////////////////////////////////////////

            var stopwatchWordList = new Stopwatch();
            stopwatchWordList.Start();

            Console.WriteLine("Merging all the word list files");

            using (var mergedFiles = File.Create("DataOwner/Cache/MergedFiles.txt"))
            {
                var cacheDirectory = new DirectoryInfo("DataOwner/Cache");   // Getting the directory information
                var wordListFiles = cacheDirectory.GetFiles("*.wl.txt"); // Getting all the text files

                foreach (var file in wordListFiles)
                {
                    using var input = File.OpenRead(file.FullName);
                    input.CopyTo(mergedFiles);
                }

                Console.WriteLine("Files merged successfully.");
            }



            // Processing and validating merged list of words
            var mergedListWords = File.ReadAllText("DataOwner/Cache/MergedFiles.txt");

            // Removes punctuation from the content
            mergedListWords = new string(mergedListWords.Where(c => !char.IsPunctuation(c)).ToArray());

            using var mergedFileList = new StreamWriter("DataOwner/Cache/WordsList.txt");
            await mergedFileList.WriteLineAsync(mergedListWords);

            // Removing duplicate
            //var mergedUniqueListWords = mergedListWords.Split("\n").Distinct();
            var mergedUniqueListWords = mergedListWords.Split("\n").Where(x => x != ""); //

            if (File.Exists("DataOwner/Cache/UniqueWordList.txt"))
                File.Delete("DataOwner/Cache/UniqueWordList.txt");

            using var uniqueWordList = new StreamWriter("DataOwner/Cache/UniqueWordList.txt");
            await uniqueWordList.WriteLineAsync(string.Join("\n", mergedUniqueListWords));

            Console.WriteLine("Wordlist created successfully.");

            // Encrypting the unique file
            using var encWordList = new StreamWriter("DataOwner/Cache/UniqueWordList.aes");
            var encryptedWordList = aesService.EncryptStringToBytes_Aes(string.Join("\n", mergedUniqueListWords), Convert.FromBase64String(key), Convert.FromBase64String(iv));
            await encWordList.WriteLineAsync(Convert.ToBase64String(encryptedWordList));

            // Time taken to merge and encrypt all files.
            stopWatchFileEncryption.Stop();
            Console.WriteLine("Time taken for merging and encrypting all the files: " + stopWatchFileEncryption.ElapsedMilliseconds + " milliseconds");

            ///////////////////////////////////////////////////////////////////////////
            //////// Calculating hash for each word - i.e, sse_keywords value /////////
            //////// Calculating number of files containing particular keyword ////////
            //////// Initializing NumSearch value for keywords ////////////////////////
            ///////////////////////////////////////////////////////////////////////////

            if (File.Exists("DataOwner/Data/Hash.wl.txt"))
                File.Delete("DataOwner/Data/Hash.wl.txt");

            if (File.Exists("DataOwner/Data/NumFiles.txt"))
                File.Delete("DataOwner/Data/NumFiles.txt");

            if (File.Exists("DataOwner/Data/NumSearch.txt"))
                File.Delete("DataOwner/Data/NumSearch.txt");

            // Stopwatch for the hashing function
            var stopwatchHashing = new Stopwatch();
            stopwatchHashing.Start();

            // Read all files from the directory
            var flInfo = new Dictionary<string, string>();
            var dirInfo = new DirectoryInfo("DataOwner/DataFiles");
            var fls = dirInfo.GetFiles("*.txt");
            foreach (var file in fls)
            {
                flInfo.Add(file.Name, File.ReadAllText(file.FullName));
            }

            // Computing hash for each word
            //var uniqueWrdslst = File.ReadAllText("DataOwner/Cache/UniqueWordList.txt").Split("\n");
            var uniqueWrdslstHash = new List<string>();
            var numFilesList = new List<int>();
            var numSearchList = new List<int>();
            foreach (var word in mergedUniqueListWords)
            {
                // hash
                uniqueWrdslstHash.Add(sha256Service.ComputeHash(word));

                // number of files
                int count = 0;
                foreach (var cal in flInfo.Values)
                    if (cal.Contains(word))
                        count++;

                // num files
                numFilesList.Add(count);

                // num Search
                numSearchList.Add(numSearch);
            }

            // Files writes
            using (var sw = new StreamWriter("DataOwner/Data/Hash.wl.txt"))
            {
                await sw.WriteLineAsync(string.Join("\n", uniqueWrdslstHash));
            }

            using (var sw = new StreamWriter("DataOwner/Data/NumFiles.txt"))
            {
                await sw.WriteLineAsync(string.Join("\n", numFilesList));
            }

            using (var sw = new StreamWriter("DataOwner/Data/NumSearch.txt"))
            {
                await sw.WriteLineAsync(string.Join("\n", numSearchList));
            }

            // stopwatch
            stopwatchHashing.Stop();
            Console.WriteLine("Time taken by hashing algorithm: " + stopwatchHashing.ElapsedMilliseconds + " milliseconds");


            // Stopwatch for Kw and Csp Function
            var stopwatchCspFunc = new Stopwatch();
            stopwatchCspFunc.Start();

            // Calculates Kw = SHA256 (keyword + NumberSearch)
            var kwList = new List<string>();
            using (var sw = new StreamWriter("DataOwner/Data/KeywordNumSearch.txt"))
            {
                for (int i = 0; i < uniqueWrdslstHash.Count; i++)
                {
                    await sw.WriteLineAsync($"{uniqueWrdslstHash[i]} {numSearchList[i]}");
                    kwList.Add(
                            sha256Service.ComputeHash($"{uniqueWrdslstHash[i]}")
                        );
                }
            }

            using (var sw = new StreamWriter("DataOwner/Data/Kw.txt"))
            {
                foreach (var i in kwList)
                    await sw.WriteLineAsync(i);
            }

            // Calculates CspKeywordsAddress = Sha256 (Kw + NumFiles)
            var kwNumFiles = new List<string>();
            using (var sw = new StreamWriter("DataOwner/Data/KwNumFiles.txt"))
            {
                for (int i = 0; i < kwList.Count; i++)
                {
                    kwNumFiles.Add($"{kwList[i]} {numSearchList[i]}");
                    await sw.WriteLineAsync($"{kwList[i]} {numFilesList[i]}");
                }
            }

            var cspKeywordsAddressList = new List<string>();
            using (var sw = new StreamWriter("DataOwner/Data/CspKeywordsAddress.txt"))
            {
                foreach (var i in kwNumFiles)
                {
                    var hash = sha256Service.ComputeHash(i.Split(" ")[0]);
                    await sw.WriteLineAsync(hash);
                    cspKeywordsAddressList.Add(hash);
                }
            }

            var sseKeywordsList = new List<string>();
            using (var sw = new StreamWriter("DataOwner/Data/SseKeywords.txt"))
            {
                for (int i = 0; i < kwNumFiles.Count; i++)
                {
                    var sseKeyword = $"{uniqueWrdslstHash[i]} {numFilesList[i]} {numSearchList[i]}";
                    await sw.WriteLineAsync(sseKeyword);
                    sseKeywordsList.Add(sseKeyword);
                }
            }

            // stopwatch
            stopwatchCspFunc.Stop();
            Console.WriteLine("Time taken for calculating Kw and CSP Address Algorithm: " + stopwatchCspFunc.ElapsedMilliseconds + " milliseconds");


            var sseCspKeywordsList = new List<string>();
            using (var sw = new StreamWriter("DataOwner/Data/SseCspKeywords.txt"))
            {
                //for (int i = 0; i < kwNumFiles.Count; i++)
                //{
                //    var sseCspKeyword = $"{cspKeywordsAddressList[i]} {encryptedFilenames[i]}";
                //    await sw.WriteLineAsync(sseCspKeyword);
                //    sseCspKeywordsList.Add(sseCspKeyword);
                //}

                foreach(var value in wordFilenameHash)
                {
                    var hash1 = sha256Service.ComputeHash(value.Item1);
                    var hash2 = sha256Service.ComputeHash(hash1);
                    var hash3 = sha256Service.ComputeHash(hash2);

                    var sseCspKeyword = $"{hash3} {value.Item2}";
                    await sw.WriteLineAsync(sseCspKeyword);
                    sseCspKeywordsList.Add(sseCspKeyword);
                }
            }


            ///////////////////////////////////////////////////////////////////////////
            /////////////// Uploading evaluated data into the database ////////////////
            ///////////////////////////////////////////////////////////////////////////

            var sseKeywordService = new SseKeywordsService();
            var sseCspKeywordsService = new SseCspKeywordsService();

            // Truncate table sse_keywords
            await sseKeywordService.TruncateSseKeywordsTable();

            // Creating entries in sse_keywords table
             await sseKeywordService.AddSseKeywordsByListAsync(sseKeywordsList);

            // Truncate table sse_csp_keywords table
            await sseCspKeywordsService.TruncateSseCspKeywordsTable();

            // Creating entries in sse_csp_keywords table
            await sseCspKeywordsService.AddSseCspKeywordsByListAsync(sseCspKeywordsList);

            // Stopwatch stops here.
            stopWatch.Stop();
            Console.WriteLine("Total Time taken by script: " + stopWatch.ElapsedMilliseconds + " milliseconds");

        }
    }
}