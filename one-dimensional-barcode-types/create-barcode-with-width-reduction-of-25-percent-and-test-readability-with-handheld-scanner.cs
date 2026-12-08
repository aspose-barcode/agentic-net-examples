// Title: Generate a Code128 barcode with 25% width reduction and verify readability
// Description: Demonstrates creating a Code128 barcode image with a 25 percent bar‑width reduction, saving it as PNG, and checking that a handheld scanner can read it.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It shows how to configure barcode appearance using BarcodeGenerator parameters, save the image, and then use BarCodeReader to decode the symbol. Developers working with barcode printing, label creation, or scanner validation often need to adjust visual properties like X‑dimension and bar‑width reduction while ensuring the resulting code remains readable.
// Prompt: Create a barcode with width reduction of 25 percent and test readability with a handheld scanner.
// Tags: code128, width-reduction, barcode-generation, barcode-recognition, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates barcode generation with width reduction and readability verification.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Code128 barcode with 25% width reduction, saves it, and validates readability using BarCodeReader.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to store the generated barcode image
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the text to encode and the output file path
        string barcodeText = "1234567890";
        string barcodePath = Path.Combine(tempFolder, "barcode.png");

        // Generate the barcode with a 25% bar width reduction
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, barcodeText))
        {
            // Set XDimension for better visibility of narrow bars
            generator.Parameters.Barcode.XDimension.Point = 2f;

            // Approximate a 25% width reduction (0.25 points)
            generator.Parameters.Barcode.BarWidthReduction.Point = 0.25f;

            // Save the barcode image as PNG
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Barcode image saved to: {barcodePath}");

        // Verify that the barcode file was created before attempting to read it
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Error: Barcode file was not created.");
            return;
        }

        // Set the expected decode type for the reader
        BaseDecodeType decodeType = DecodeType.Code128;

        // Use BarCodeReader to test readability of the generated barcode
        using (var reader = new BarCodeReader(barcodePath, decodeType))
        {
            var results = reader.ReadBarCodes();

            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected. The barcode may not be readable.");
            }
            else
            {
                foreach (var result in results)
                {
                    Console.WriteLine($"Read barcode: Text=\"{result.CodeText}\", Type=\"{result.CodeTypeName}\", Quality={result.ReadingQuality}");
                }
            }
        }

        // Optional cleanup: delete the temporary folder and its contents
        // Directory.Delete(tempFolder, true);
    }
}