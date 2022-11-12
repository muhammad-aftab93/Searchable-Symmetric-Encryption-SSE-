using System.Numerics;
using System.Security.Cryptography;
using System.Diagnostics;
using SseScheme.Services;

var aesService = new AesEncryptionService();
var key = string.Empty;
var iv = string.Empty;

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
    var aes = Aes.Create();
    aes.GenerateIV();
    aes.GenerateKey();
    key = Convert.ToBase64String(aes.Key);
    File.WriteAllText("DataOwner/Keys/key.txt", key);
    File.WriteAllText("UserSearch/Keys/key.txt", key);
    iv = Convert.ToBase64String(aes.IV);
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
if (Directory.Exists("Data") && File.Exists("Data/CspKeyValue.txt"))
    File.Delete("Data/CspKeyValue.txt");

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
    plainContent = plainContent.Replace("\n", "").Replace("\r", " ");

    // Create word list of the file and removing the duplicate words
    var wordlist = plainContent.Split(" ").Distinct();

    // number of words in the wordlist
    var count = wordlist.Count();

    // Creating word list file
    if (!Directory.Exists("Cache"))
        Directory.CreateDirectory("Cache");

    using var sw = new StreamWriter($"Cache/{filename}.wl.txt");
    await sw.WriteLineAsync(string.Join("\n", wordlist));

    filenames.Add($"{filename}.txt");

    // Total number of words in file
    Console.WriteLine($"Number of words in file {filename}.wl.txt: {count}");

}

// Seperating  filenames in a seperate file
using var fn = new StreamWriter("Cache/tmp.txt");
await fn.WriteLineAsync(string.Join("\n", filenames));

// Encrypting seperated filenames
using var efn = new StreamWriter("Cache/tmp.aes");
var encryptedFilenames = aesService.EncryptStringToBytes_Aes(string.Join("\n", filenames), Convert.FromBase64String(key), Convert.FromBase64String(iv));
await efn.WriteLineAsync(Convert.ToBase64String(encryptedFilenames));

if (!Directory.Exists("Data"))
    Directory.CreateDirectory("Data");

// cspkeyvalue
using var csp = new StreamWriter("Data/CspKeyValue.txt");
var cspE = aesService.EncryptStringToBytes_Aes(string.Join("\n", filenames), Convert.FromBase64String(key), Convert.FromBase64String(iv));
await csp.WriteLineAsync(Convert.ToBase64String(cspE));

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

using (var mergedFiles = File.Create("Cache/MergedFiles.txt"))
{
    var cacheDirectory = new DirectoryInfo("Cache");   // Getting the directory information
    var wordListFiles = cacheDirectory.GetFiles("*.wl.txt"); // Getting all the text files

    foreach (var file in wordListFiles)
    {
        using var input = File.OpenRead(file.FullName);
        input.CopyTo(mergedFiles);
    }

    Console.WriteLine("Files merged successfully.");
}



// Processing and validating merged list of words
var mergedListWords = File.ReadAllText("Cache/MergedFiles.txt");

// Removes punctuation from the content
mergedListWords = new string(mergedListWords.Where(c => !char.IsPunctuation(c)).ToArray());

using var mergedFileList = new StreamWriter("Cache/WordsList.txt");
await mergedFileList.WriteLineAsync(mergedListWords);

// Removing duplicate
var mergedUniqueListWords = mergedListWords.Split("\n").Distinct();

if (File.Exists("Cache/UniqueWordList.txt"))
    File.Delete("Cache/UniqueWordList.txt");

using var uniqueWordList = new StreamWriter("Cache/UniqueWordList.txt");
await uniqueWordList.WriteLineAsync(string.Join("\n", mergedUniqueListWords));

Console.WriteLine("Wordlist created successfully.");

// Encrypting the unique file
using var encWordList = new StreamWriter("Cache/UniqueWordList.aes");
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

if (File.Exists("Data/Hash.wl.txt"))
    File.Delete("Data/Hash.wl.txt");

if (File.Exists("Data/NumFiles.txt"))
    File.Delete("Data/NumFiles.txt");

if (File.Exists("Data/NumSearch"))
    File.Delete("Data/NumSearch");

// Stopwatch for the hashing function
var stopwatchHashing = new Stopwatch();
stopwatchHashing.Start();

