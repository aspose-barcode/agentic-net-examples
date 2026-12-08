// Title: Decode a corrupted MaxiCode barcode with error handling
// Description: Demonstrates generating a MaxiCode barcode, intentionally corrupting the image, and handling decoding errors.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category, showcasing the use of ComplexBarcodeGenerator for MaxiCode creation and BarCodeReader for decoding. Developers often need to generate complex barcodes, simulate damage, and gracefully handle unreadable images using exception handling, typically involving BarcodeException.
// Prompt: Implement error handling that catches BarcodeException when decoding an unreadable MaxiCode image.
// Tags: maxicode, barcode generation, barcode recognition, error handling, aspose.barcode, complexbarcodegenerator, barcodereader

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates creating a MaxiCode barcode, corrupting it, and decoding with error handling.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a MaxiCode, corrupts the image, and attempts to decode it.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "MaxiCodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the path for the generated MaxiCode image
        string imagePath = Path.Combine(tempFolder, "maxicode.png");

        // Build a valid MaxiCode codetext (Mode 2) with required fields
        var secondMessage = new MaxiCodeStandardSecondMessage { Message = "Test message" };
        var codetext = new MaxiCodeCodetextMode2
        {
            PostalCode = "524032140", // 9 digits
            CountryCode = 56,
            ServiceCategory = 999,
            SecondMessage = secondMessage
        };

        // Generate the MaxiCode barcode and save it as PNG
        using (var generator = new ComplexBarcodeGenerator(codetext))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Corrupt the image file to simulate an unreadable barcode
        if (File.Exists(imagePath))
        {
            using (var fs = new FileStream(imagePath, FileMode.Open, FileAccess.ReadWrite))
            {
                // Overwrite the first few bytes with random data
                byte[] corruptBytes = new byte[] { 0xFF, 0x00, 0xFF, 0x00 };
                fs.Seek(0, SeekOrigin.Begin);
                fs.Write(corruptBytes, 0, corruptBytes.Length);
            }
        }

        // Attempt to decode the corrupted MaxiCode image with error handling
        if (File.Exists(imagePath))
        {
            try
            {
                using (var reader = new BarCodeReader(imagePath, DecodeType.MaxiCode))
                {
                    BarCodeResult[] results = reader.ReadBarCodes();

                    if (results.Length == 0)
                    {
                        Console.WriteLine("No barcode detected (image may be unreadable).");
                    }
                    else
                    {
                        foreach (var result in results)
                        {
                            Console.WriteLine($"Decoded Text: {result.CodeText}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // This catch block handles any exception that occurs during decoding,
                // including BarcodeException for unreadable barcodes.
                Console.WriteLine($"Error while decoding MaxiCode: {ex.Message}");
            }
        }
        else
        {
            Console.WriteLine("Generated image file not found.");
        }

        // Clean up temporary files (optional)
        try
        {
            if (Directory.Exists(tempFolder))
            {
                Directory.Delete(tempFolder, true);
            }
        }
        catch
        {
            // Ignore cleanup errors
        }
    }
}