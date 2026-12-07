using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ConsoleAppFramework
{
    internal class Program
    {
        private static void DecryptSwzFiles(string[] filesToProcess, uint? globalKey = null, bool interactive = true)
        {
            Console.WriteLine("\n--- SWZ Decryptor - By mt0(nobody.php) ---");

            if (filesToProcess == null || filesToProcess.Length == 0)
            {
                if (!interactive)
                {
                    Console.WriteLine("No files provided.");
                    return;
                }
                Console.Write("Enter .swz file names separated by spaces: ");
                string line = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(line))
                {
                    filesToProcess = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                }
                else
                {
                    Console.WriteLine("No files provided.");
                    return;
                }
            }

            List<string> validFiles = new List<string>();
            foreach (string argName in filesToProcess)
            {
                if (string.IsNullOrWhiteSpace(argName)) continue;
                validFiles.Add(Path.GetFullPath(argName.Trim('"')));
            }

            if (!validFiles.Any())
            {
                Console.WriteLine("No valid file names to process.");
                return;
            }

            uint key;
            if (globalKey.HasValue)
            {
                key = globalKey.Value;
            }
            else if (interactive)
            {
                Console.Write("Enter global encryption key (globalKey) for decryption: ");
                if (!uint.TryParse(Console.ReadLine(), out key))
                {
                    Console.WriteLine("Invalid global key.");
                    return;
                }
            }
            else
            {
                Console.WriteLine("Global key required for non-interactive decryption.");
                return;
            }

            string dumpDirectory = Path.GetFullPath("Dump");
            Directory.CreateDirectory(dumpDirectory);

            foreach (string filePath in validFiles)
            {
                if (!File.Exists(filePath))
                {
                    Console.WriteLine($"File not found: {filePath}");
                    continue;
                }
                if (Path.GetExtension(filePath).ToLowerInvariant() != ".swz")
                {
                    Console.WriteLine($"File is not .swz (skipped): {filePath}");
                    continue;
                }

                Console.WriteLine($"Processing file: {filePath}...");
                string outputPattern = Path.Combine(dumpDirectory, Path.GetFileNameWithoutExtension(filePath) + "{0}.txt");

                try
                {
                    using (FileStream fileStream = File.OpenRead(filePath))
                    {
                        string[] decryptedStrings = BrawlhallaSWZ.Decrypt(fileStream, key);
                        if (decryptedStrings.Length == 0)
                        {
                            Console.WriteLine("  No strings were decrypted. Check the key or file.");
                        }
                        else
                        {
                            Console.WriteLine($"  Decrypted {decryptedStrings.Length} entries.");
                        }
                        for (int j = 0; j < decryptedStrings.Length; j++)
                        {
                            string outputPath = string.Format(outputPattern, j);
                            File.WriteAllText(outputPath, decryptedStrings[j]);
                            Console.WriteLine($"  Saved: {outputPath}");
                        }
                    }
                    Console.WriteLine($"File {Path.GetFileName(filePath)} processed.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"ERROR processing file {filePath}: {ex.Message}");
                }
            }
            Console.WriteLine($"Decryption complete. .txt files saved to: {dumpDirectory}");
        }

        private static void Main(string[] args)
        {
            Console.Title = "SWZ Tool by mt0 (nobody.php)";

            if (args.Length > 0)
            {
                string firstArg = args[0];

                if (string.Equals(firstArg, "--decompile", StringComparison.OrdinalIgnoreCase))
                {
                    if (args.Length < 2)
                    {
                        Console.WriteLine("Usage: --decompile <file.swz> [globalKey]");
                        return;
                    }
                    string[] files = new string[args.Length - 1];
                    Array.Copy(args, 1, files, 0, args.Length - 1);
                    uint? key = null;
                    if (files.Length > 0 && uint.TryParse(files[^1], out uint parsedKey))
                    {
                        key = parsedKey;
                        files = files.Take(files.Length - 1).ToArray();
                    }
                    DecryptSwzFiles(files, key, interactive: false);
                    return;
                }

                if (string.Equals(firstArg, "--compile", StringComparison.OrdinalIgnoreCase))
                {
                    if (args.Length < 4)
                    {
                        Console.WriteLine("Usage: --compile <txtFolder> <original.swz> <output.swz> [globalKey]");
                        return;
                    }
                    string txtFolderPath = Path.GetFullPath(args[1]);
                    string originalSwzPath = Path.GetFullPath(args[2]);
                    string outputSwzPath = Path.GetFullPath(args[3]);
                    uint? key = null;
                    if (args.Length >= 5 && uint.TryParse(args[4], out uint parsedKey))
                    {
                        key = parsedKey;
                    }
                    SwzCompiler.CompileSwz(txtFolderPath, originalSwzPath, outputSwzPath, key, interactive: false);
                    return;
                }
            }

            while (true)
            {
                Console.WriteLine("\nChoose an option:");
                Console.WriteLine("1. Decrypt .swz files");
                Console.WriteLine("2. Compile .txt files to .swz");
                Console.WriteLine("3. Exit");
                Console.Write("Option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        DecryptSwzFiles(new string[0], null, interactive: true);
                        break;
                    case "2":
                        SwzCompiler.CompileSwz(null, null, null, null, interactive: true);
                        break;
                    case "3":
                        Console.WriteLine("Goodbye.");
                        return;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
                Console.WriteLine("\n---------------------------------------");
                Console.WriteLine("Done. Press any key to close.");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }
}
