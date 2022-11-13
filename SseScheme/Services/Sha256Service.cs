using System;
using System.Security.Cryptography;
using System.Text;

namespace SseScheme.Services
{
	public class Sha256Service
	{
        public string ComputeHash(string randomString)
        {
            var sha256 = SHA256.Create();
            string hash = String.Empty;
            byte[] crypto = sha256.ComputeHash(Encoding.ASCII.GetBytes(randomString));
            foreach (byte theByte in crypto)
            {
                hash += theByte.ToString("x2");
            }
            return hash;
        }
    }
}

