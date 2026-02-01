using CommandLine;

namespace FileEncrypter
{
    public class Options
    {
        // 'm' is the short name, so the user can type '-m encrypt'.
        // "mode" is the long name, so the user can type '--mode encrypt'.
        // Required = true means parsing will fail if this option is not provided.
        // HelpText provides a description used in the auto-generated help screen (--help).

        [Option('m', "mode", Required = true, HelpText = "Operation mode: encrypt or decrypt.")]
        public string Mode { get; set; } // auto implemented property
        [Option('i', "input", Required = true, HelpText = "Input file path.")]
        public string InputFile { get; set; }
        [Option('o', "output", Required = true, HelpText = "Output file path.")]
        public string OutputFile { get; set; }
        [Option('p', "password", Required = true, HelpText = "Password for encryption/decryption.")]
        public string Password { get; set; }
    }
}