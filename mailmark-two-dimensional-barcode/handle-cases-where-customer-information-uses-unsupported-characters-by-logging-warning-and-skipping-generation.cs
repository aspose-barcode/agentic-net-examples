// Title: Generate Barcodes with Validation and Logging for Unsupported Characters
// Description: Demonstrates generating barcodes for various symbologies while handling unsupported characters by logging warnings and skipping invalid entries.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes, configure exception handling for invalid code text, and manage output files. Developers often need to validate input data, map symbology names to EncodeTypes via reflection, and gracefully handle errors during batch barcode creation.
// Prompt: Handle cases where customer information uses unsupported characters by logging a warning and skipping generation.
// Tags: barcode, symbology, generation, validation, logging, exception handling, aspose.barcode

using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Sample program that generates barcodes for a set of inputs, validates code text,
/// logs warnings for unsupported characters, and skips invalid entries.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Processes a list of barcode samples,
    /// attempts generation, and reports results.
    /// </summary>
    static void Main()
    {
        // Define sample data: each tuple contains a symbology name and the code text to encode.
        var samples = new List<(string Symbology, string CodeText)>
        {
            ("Code128", "ABC123"),               // valid
            ("Code128", "ABC@123"),              // '@' may be unsupported for Code128 depending on settings
            ("QR", "Hello World"),               // valid
            ("QR", "こんにちは"),                 // Unicode characters, may require ECI handling
            ("Postnet", "12345AB"),              // invalid characters for Postnet (letters)
            ("Planet", "1234567WRONG")           // invalid characters for Planet
        };

        // Create a unique temporary directory to store generated barcode images.
        string outputDir = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Iterate over each sample, resolve the symbology, and attempt barcode generation.
        foreach (var (symbologyName, codeText) in samples)
        {
            // Resolve symbology name to BaseEncodeType via reflection.
            FieldInfo field = typeof(EncodeTypes).GetField(symbologyName);
            if (field == null)
            {
                Console.WriteLine($"[Warning] Unknown symbology: {symbologyName}. Skipping.");
                continue;
            }

            BaseEncodeType encodeType = (BaseEncodeType)field.GetValue(null);
            string fileName = $"{symbologyName}_{Guid.NewGuid().ToString("N")}.png";
            string filePath = Path.Combine(outputDir, fileName);

            try
            {
                // Initialize the generator with the resolved encode type and code text.
                using (var generator = new BarcodeGenerator(encodeType, codeText))
                {
                    // Force an exception if the code text is invalid for the selected symbology.
                    generator.Parameters.Barcode.ThrowExceptionWhenCodeTextIncorrect = true;
                    // Save the generated barcode image as PNG.
                    generator.Save(filePath, BarCodeImageFormat.Png);
                }

                Console.WriteLine($"[Info] Generated barcode: {filePath}");
            }
            catch (Exception ex)
            {
                // Log a warning and skip this entry when generation fails.
                Console.WriteLine($"[Warning] Failed to generate {symbologyName} with text \"{codeText}\": {ex.Message}");
            }
        }

        // Final summary message indicating where any generated barcodes are stored.
        Console.WriteLine($"All processing completed. Barcodes (if any) are stored in: {outputDir}");
    }
}