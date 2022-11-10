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
// Todo - CspKeyValue.txt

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

    // Todo - Encrypting filenames in Cache/Tmp.aes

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

