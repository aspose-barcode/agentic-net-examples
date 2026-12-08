// Title: Read Dutch KIX barcode from PNG and save decoded text
// Description: Generates a Dutch KIX barcode image, reads it using BarCodeReader, and writes the decoded value to a plain‑text file.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It demonstrates how to use BarcodeGenerator (EncodeTypes) to create a barcode image and BarCodeReader (DecodeType) to extract the encoded data. Typical scenarios include automated data capture, inventory tracking, and document processing where developers need to programmatically create and read barcodes in .NET applications.
// Prompt: Read a Dutch KIX PNG via BarCodeReader and output the decoded text to a plain text file.
// Tags: dutchkix, barcode, generation, recognition, png, text file, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a Dutch KIX barcode, reading it back, and saving the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a temporary folder, generates a barcode image,
    /// reads the barcode, and writes the decoded text to a plain‑text file.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Setup temporary working directory and file paths
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "DutchKIXDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string imagePath = Path.Combine(tempFolder, "sample.png");
        string outputPath = Path.Combine(tempFolder, "DecodedText.txt");

        // --------------------------------------------------------------------
        // Generate a sample Dutch KIX barcode image
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.DutchKIX, "123456ASPOSE"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Verify that the image was created successfully
        // --------------------------------------------------------------------
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Barcode image not found: " + imagePath);
            return;
        }

        // --------------------------------------------------------------------
        // Read the barcode from the PNG file and extract the encoded text
        // --------------------------------------------------------------------
        using (var reader = new BarCodeReader(imagePath, DecodeType.DutchKIX))
        {
            BarCodeResult[] results = reader.ReadBarCodes();

            if (results.Length > 0 && !string.IsNullOrEmpty(results[0].CodeText))
            {
                string decodedText = results[0].CodeText;

                // Write the decoded text to a plain‑text file
                File.WriteAllText(outputPath, decodedText);
                Console.WriteLine("Decoded text written to: " + outputPath);
            }
            else
            {
                Console.WriteLine("No barcode detected or empty result.");
            }
        }
    }
}