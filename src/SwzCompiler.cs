using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace ConsoleAppFramework
{
    public static class SwzCompiler
    {
        public static void CompileSwz(string txtFolderPath = null, string originalSwzPath = null, string outputSwzPath = null, uint? globalKey = null, bool interactive = true)
        {
            Console.WriteLine("\n--- SWZ Compiler ---");

            if (interactive)
            {
                while (true)
                {
                    Console.Write("Enter global encryption key (globalKey): ");
                    if (uint.TryParse(Console.ReadLine(), out uint parsedKey))
                    {
                        globalKey = parsedKey;
                        break;
                    }
                    Console.WriteLine("Invalid input. The global key must be a non-negative integer.");
                }

                while (true)
                {
                    Console.Write("Enter the name of the original .swz file (ex: macaco.swz): ");
                    string originalSwzName = Console.ReadLine().Trim('"');
                    if (string.IsNullOrWhiteSpace(originalSwzName))
                    {
                        Console.WriteLine("Original .swz file name cannot be empty.");
                        continue;
                    }
                    originalSwzPath = Path.GetFullPath(originalSwzName);
                    if (File.Exists(originalSwzPath))
                    {
                        break;
                    }
                    Console.WriteLine($"Original .swz file not found at: {originalSwzPath}. Please check the name and try again.");
                }

                while (true)
                {
                    Console.Write("Enter the name of the folder containing .txt files: ");
                    string txtFolderName = Console.ReadLine().Trim('"');
                    if (string.IsNullOrWhiteSpace(txtFolderName))
                    {
                        Console.WriteLine("The folder cannot be empty.");
                        continue;
                    }
                    txtFolderPath = Path.GetFullPath(txtFolderName);
                    if (Directory.Exists(txtFolderPath))
                    {
                        break;
                    }
                    Console.WriteLine($".txt files folder not found at: {txtFolderPath}. Check the name and try again.");
                }

                Console.Write("Enter a name for the output .swz file (ex: Compiled.swz): ");
                string outputSwzName = Console.ReadLine().Trim('"');
                if (string.IsNullOrWhiteSpace(outputSwzName))
                {
                    Console.WriteLine("Invalid output name. Using 'Compiled.swz' in the current directory.");
                    outputSwzName = "Compiled.swz";
                }
                outputSwzPath = Path.GetFullPath(outputSwzName);
            }
            else
            {
                if (string.IsNullOrWhiteSpace(txtFolderPath) || string.IsNullOrWhiteSpace(originalSwzPath) || string.IsNullOrWhiteSpace(outputSwzPath))
                {
                    Console.WriteLine("Missing required arguments for --compile.");
                    return;
                }
                if (!globalKey.HasValue)
                {
                    Console.WriteLine("Global key required for non-interactive compilation.");
                    return;
                }
            }

            uint originalSeed = 0;
            try
            {
                using (FileStream fs = File.OpenRead(originalSwzPath))
                {
                    BrawlhallaSWZ.ReadUInt32BE(fs);
                    originalSeed = BrawlhallaSWZ.ReadUInt32BE(fs);
                }
                Console.WriteLine($"Original seed read from file '{Path.GetFileName(originalSwzPath)}': {originalSeed}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR reading seed from original .swz file ({originalSwzPath}): {ex.Message}");
                return;
            }

            List<string> stringEntries = new List<string>();
            try
            {
                Console.WriteLine($"Reading .txt files from: {txtFolderPath}");
                var txtFiles = Directory.GetFiles(txtFolderPath, "*.txt")
                                        .Select(path => new
                                        {
                                            Path = path,
                                            FileName = Path.GetFileNameWithoutExtension(path)
                                        })
                                        .Select(file =>
                                        {
                                            Match match = Regex.Match(file.FileName, @"(\d+)$");
                                            return new
                                            {
                                                file.Path,
                                                Order = match.Success ? int.Parse(match.Groups[1].Value) : -1,
                                                OriginalName = file.FileName
                                            };
                                        })
                                        .Where(file => file.Order != -1)
                                        .OrderBy(file => file.Order)
                                        .ToList();

                if (!txtFiles.Any())
                {
                    Console.WriteLine("No .txt files with trailing numbers (ex: name0.txt, name1.txt) found in the specified folder.");
                    return;
                }

                Console.WriteLine($".txt files found and sorted for compilation ({txtFiles.Count} files):");
                foreach (var txtFile in txtFiles)
                {
                    string content = File.ReadAllText(txtFile.Path);
                    stringEntries.Add(content);
                    Console.WriteLine($"  Read: {Path.GetFileName(txtFile.Path)} ({content.Length} characters)");
                }
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"ERROR: Invalid number format in a .txt file name");
                return;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR reading .txt files from folder {txtFolderPath}: {ex.Message}");
                return;
            }

            if (!stringEntries.Any())
            {
                Console.WriteLine("No strings were loaded from .txt files. Aborting compilation.");
                return;
            }

            try
            {
                Console.WriteLine("Encrypting and compiling .swz file...");
                byte[] outputBytes = BrawlhallaSWZ.Encrypt(originalSeed, globalKey.Value, stringEntries.ToArray());

                File.WriteAllBytes(outputSwzPath, outputBytes);
                Console.WriteLine($"New .swz file saved to: {Path.GetFullPath(outputSwzPath)} ({outputBytes.Length} bytes)");
                Console.WriteLine("Compilation completed successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR during encryption or saving the file ({outputSwzPath}): {ex.Message}");
            }
        }
    }
}
