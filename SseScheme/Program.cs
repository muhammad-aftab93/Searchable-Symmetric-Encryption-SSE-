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

foreach (var file in files)
{
    var filename = Path.GetFileNameWithoutExtension(file.Name);
    var plainContent = File.ReadAllText($"DataOwner/DataFiles/{file.Name}");

    // Encrypting file and copying the encrypted file into the DataOwner/DataFilesEncryped
    var encryptedContent = aesService.EncryptStringToBytes_Aes(plainContent, Convert.FromBase64String(key), Convert.FromBase64String(iv));

    var encryptedFile = $"DataOwner/DataFilesEncrypted/{filename}.aes";
    using var fs = new StreamWriter(encryptedFile);
    await fs.WriteLineAsync(Convert.ToBase64String(encryptedContent));

}