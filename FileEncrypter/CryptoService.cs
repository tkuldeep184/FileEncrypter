

using System;
using System.Security.Cryptography;
using System.Text;

public class CryptoService
{
    private const int SaltSize = 16; // Size of the salt in bytes
    private const int Iterations = 50000; // Number of iterations for the key derivation
    private const int KeySize = 32; // Size of the key in bytes (256 bits for AES-256)

    public void EncryptFile(string inputFile, string outputFile, string password)
    {
        byte[] salt = new byte[SaltSize];

        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(salt);
        }
        byte[] passwordBytes = Encoding.UTF8.GetBytes(password);

        using (var pbkdf2 = new Rfc2898DeriveBytes(passwordBytes, salt, Iterations, HashAlgorithmName.SHA256))
        {
            byte[] key = pbkdf2.GetBytes(KeySize);
        }
        Console.WriteLine("CryptService: Preparing to encrypt file...");
    }

    public void DecryptFile(string inputFile, string outputFile, string password)
    {
        Console.WriteLine("CryptService: Preparing to decrypt file...");

    }
}