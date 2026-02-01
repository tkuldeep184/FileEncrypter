using System;
using System.IO;
using CommandLine;
using FileEncrypter;

class Program
{
    static void Main(string[] args)
    {
        Parser.Default.ParseArguments<Options>(args)
               .WithParsed<Options>(options => RunAppLogic(options))
               .WithNotParsed(errors =>
               {
               });
    }

    static void RunAppLogic(Options options)
    {
        if(!File.Exists(options.InputFile))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error: Input file '{options.InputFile}' does not exist.");
            Console.ResetColor();
            return;
        }

        var cryptoService = new CryptoService();


        if (string.Equals(options.Mode, "encrypt", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Mode: Encrypt");
            cryptoService.EncryptFile(options.InputFile, options.OutputFile, options.Password);
            Console.WriteLine("Encryption placeholder complete.");
        }
        else if (string.Equals(options.Mode, "decrypt", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Mode: Decrypt");
            cryptoService.DecryptFile(options.InputFile, options.OutputFile, options.Password);
            Console.WriteLine("Decryption placeholder complete.");
        }
        else
        {
            Console.WriteLine($"Error: Invalid mode '{options.Mode}'. Please use 'encrypt' or 'decrypt'.");
        }
    }
}