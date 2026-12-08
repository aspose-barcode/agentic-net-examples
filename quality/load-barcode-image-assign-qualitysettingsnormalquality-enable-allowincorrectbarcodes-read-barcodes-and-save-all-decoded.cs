// Title: Barcode Generation, Recognition, and Text Export Example
// Description: Demonstrates generating a Code128 barcode, reading it with normal quality settings while allowing incorrect barcodes, and exporting the decoded text to a TXT file.
// Category-Description: This example belongs to the Aspose.BarCode barcode processing category, illustrating how to use BarcodeGenerator to create barcodes, BarCodeReader with QualitySettings to recognize them, and standard .NET I/O to save decoded results. Developers working with barcode generation, recognition, and data extraction can learn typical API usage patterns such as setting QualitySettings.NormalQuality, enabling AllowIncorrectBarcodes, and handling multiple decoded values.
// Prompt: Load a barcode image, assign QualitySettings.NormalQuality, enable AllowIncorrectBarcodes, read barcodes, and save all decoded texts to TXT.
// Tags: barcode generation, barcode recognition, code128, normalquality, allowincorrectbarcodes, txt output, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates barcode generation, recognition with specific quality settings, and saving decoded texts to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, reads it, and writes decoded texts to a TXT file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the generated image and the output text file
        string imagePath = Path.Combine(tempFolder, "barcode.png");
        string txtPath = Path.Combine(tempFolder, "decoded.txt");

        // Generate a sample Code128 barcode image and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Read barcodes from the generated image using NormalQuality and allowing incorrect barcodes
        List<string> decodedTexts = new List<string>();
        using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            // Apply quality settings
            reader.QualitySettings = QualitySettings.NormalQuality;
            reader.QualitySettings.AllowIncorrectBarcodes = true;

            // Perform the recognition
            var results = reader.ReadBarCodes();
            foreach (var result in results)
            {
                // Collect non‑empty decoded texts
                if (!string.IsNullOrEmpty(result.CodeText))
                {
                    decodedTexts.Add(result.CodeText);
                }
            }
        }

        // Save all decoded texts to a TXT file, one line per entry
        File.WriteAllLines(txtPath, decodedTexts);

        // Output locations and decoded results to the console for verification
        Console.WriteLine($"Barcode image saved to: {imagePath}");
        Console.WriteLine($"Decoded texts saved to: {txtPath}");
        Console.WriteLine("Decoded texts:");
        foreach (var text in decodedTexts)
        {
            Console.WriteLine(text);
        }
    }
}