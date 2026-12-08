// Title: Generate Code 39 barcodes with checksum and save as SVG from folder
// Description: Demonstrates processing a directory of text files, creating Code 39 barcodes with checksum enabled, and exporting them as SVG images.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use BarcodeGenerator with EncodeTypes.Code39FullASCII, configure checksum, and save output in vector format. Typical use cases include batch barcode creation for inventory, shipping labels, or asset tracking where Code 39 is required. Developers often need to read source data from files, apply barcode settings, and produce scalable SVG files for web or print workflows.
// Prompt: Create a job that processes a folder, generates Code 39 barcodes with checksum enabled, and saves them as SVG.
// Tags: code39, checksum, svg, batch-processing, barcode-generation, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a temporary folder, writes sample text files,
/// reads each file, generates a Code 39 barcode with checksum enabled,
/// and saves the result as an SVG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Executes the barcode generation job.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // 1. Create a dedicated temporary folder for the job
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeJob_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // --------------------------------------------------------------------
        // 2. Write sample text files that will serve as barcode data sources
        // --------------------------------------------------------------------
        var sampleTexts = new List<string> { "ABC123", "CODE39", "HELLO7" };
        for (int i = 0; i < sampleTexts.Count; i++)
        {
            string filePath = Path.Combine(tempFolder, $"Sample{i + 1}.txt");
            File.WriteAllText(filePath, sampleTexts[i]);
        }

        // --------------------------------------------------------------------
        // 3. Process each .txt file in the temporary folder
        // --------------------------------------------------------------------
        string[] files = Directory.GetFiles(tempFolder, "*.txt");
        foreach (string file in files)
        {
            try
            {
                // Read barcode text from the file and trim whitespace
                string codeText = File.ReadAllText(file).Trim();

                // Skip empty files
                if (string.IsNullOrEmpty(codeText))
                {
                    Console.WriteLine($"File '{Path.GetFileName(file)}' is empty. Skipping.");
                    continue;
                }

                // ----------------------------------------------------------------
                // 4. Generate Code 39 barcode with checksum enabled
                // ----------------------------------------------------------------
                using (var generator = new BarcodeGenerator(EncodeTypes.Code39FullASCII, codeText))
                {
                    generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;

                    // Determine output SVG file path
                    string outputFile = Path.Combine(tempFolder, Path.GetFileNameWithoutExtension(file) + ".svg");

                    // Save the barcode as SVG
                    try
                    {
                        generator.Save(outputFile, BarCodeImageFormat.Svg);
                        Console.WriteLine($"Generated SVG: {outputFile}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Failed to save SVG for '{file}': {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing file '{file}': {ex.Message}");
            }
        }

        // --------------------------------------------------------------------
        // 5. Cleanup (optional): delete the temporary folder and its contents
        // --------------------------------------------------------------------
        // Directory.Delete(tempFolder, true);
    }
}