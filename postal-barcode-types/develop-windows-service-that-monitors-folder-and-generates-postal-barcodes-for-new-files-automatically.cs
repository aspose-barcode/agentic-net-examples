// Title: Generate Postnet Barcodes from Files in a Temporary Folder
// Description: Demonstrates creating a temporary input folder, reading text files, and generating Postnet barcodes using Aspose.BarCode. The example shows how to validate numeric file names and save barcodes as PNG images.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on postal symbologies such as Postnet. It illustrates using the BarcodeGenerator class with EncodeTypes.Postnet, configuring X‑Dimension, and saving images. Developers working with postal barcode creation, batch processing, or file‑based workflows can use this pattern as a foundation for services that monitor directories and produce barcodes automatically.
// Prompt: Develop a Windows service that monitors a folder and generates postal barcodes for new files automatically.
// Tags: postnet, barcode generation, png, aspose.barcode, file monitoring, temporary folders, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates temporary folders, writes sample text files,
/// and generates Postnet barcodes from the file names using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Sets up input/output folders, creates sample files,
    /// validates file names, generates barcodes, and optionally cleans up temporary data.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // 1. Create a unique temporary input folder and populate it with sample files
        // --------------------------------------------------------------------
        string inputFolder = Path.Combine(Path.GetTempPath(), "PostalInput_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(inputFolder);

        // Sample file base names (numeric strings required for Postnet)
        string[] sampleNames = { "12345678", "87654321", "11223344" };
        foreach (string name in sampleNames)
        {
            string filePath = Path.Combine(inputFolder, name + ".txt");
            using (var writer = new StreamWriter(filePath))
            {
                writer.WriteLine("Sample content for " + name);
            }
        }

        // --------------------------------------------------------------------
        // 2. Create a unique temporary output folder for generated barcode images
        // --------------------------------------------------------------------
        string outputFolder = Path.Combine(Path.GetTempPath(), "PostalBarcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        // --------------------------------------------------------------------
        // 3. Process each .txt file: generate a Postnet barcode using the file name
        // --------------------------------------------------------------------
        foreach (string file in Directory.GetFiles(inputFolder, "*.txt"))
        {
            string fileName = Path.GetFileNameWithoutExtension(file);

            // Validate that the code text contains only digits (Postnet requirement)
            if (string.IsNullOrEmpty(fileName) || !IsAllDigits(fileName))
            {
                Console.WriteLine($"Skipping file '{file}': code text must be numeric for Postnet.");
                continue;
            }

            string barcodePath = Path.Combine(outputFolder, fileName + ".png");
            try
            {
                // Initialize the generator with Postnet symbology and the numeric code text
                using (var generator = new BarcodeGenerator(EncodeTypes.Postnet, fileName))
                {
                    // Set the X‑dimension (module width) to 3 pixels for better readability
                    generator.Parameters.Barcode.XDimension.Pixels = 3f;

                    // Save the generated barcode as a PNG image
                    generator.Save(barcodePath, BarCodeImageFormat.Png);
                }

                Console.WriteLine($"Generated barcode for '{fileName}' at '{barcodePath}'.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error generating barcode for '{fileName}': {ex.Message}");
            }
        }

        // --------------------------------------------------------------------
        // 4. Cleanup (optional): delete temporary folders.
        //    Commented out to allow inspection of generated barcodes.
        // --------------------------------------------------------------------
        // Directory.Delete(inputFolder, true);
        // Directory.Delete(outputFolder, true);
    }

    /// <summary>
    /// Determines whether the supplied string consists solely of decimal digits.
    /// </summary>
    /// <param name="s">String to evaluate.</param>
    /// <returns>True if every character is a digit; otherwise, false.</returns>
    static bool IsAllDigits(string s)
    {
        foreach (char c in s)
        {
            if (c < '0' || c > '9')
                return false;
        }
        return true;
    }
}