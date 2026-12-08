// Title: MaxiCode barcode generation, decoding with retry mechanism
// Description: Demonstrates creating a MaxiCode barcode, saving it as PNG, and decoding it with up to three retry attempts.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator for MaxiCode creation, BarCodeReader for decoding, and handling of complex MaxiCode data via ComplexCodetextReader. Developers often need to generate barcodes, read them from images, and implement retry logic for unreliable scans.
// Prompt: Implement a retry mechanism that attempts to decode a MaxiCode barcode up to three times on failure.
// Tags: maxicode, barcode, generation, recognition, retry, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Demonstrates MaxiCode barcode generation and decoding with retry logic.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a MaxiCode barcode, attempts to decode it up to three times, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the sample files
        string tempFolder = Path.Combine(Path.GetTempPath(), "MaxiCodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "maxicode.png");

        // Generate a simple MaxiCode barcode and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, "Sample MaxiCode"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 15;
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Retry decoding up to three times
        const int maxAttempts = 3;
        bool decoded = false;
        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            Console.WriteLine($"Decoding attempt {attempt}...");
            if (TryDecodeMaxiCode(barcodePath))
            {
                Console.WriteLine($"Successfully decoded on attempt {attempt}.");
                decoded = true;
                break;
            }
            else
            {
                Console.WriteLine($"Attempt {attempt} failed.");
            }
        }

        if (!decoded)
        {
            Console.WriteLine("Failed to decode the MaxiCode barcode after maximum attempts.");
        }

        // Clean up temporary files and folder
        try
        {
            if (File.Exists(barcodePath))
                File.Delete(barcodePath);
            if (Directory.Exists(tempFolder))
                Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program exit
        }
    }

    /// <summary>
    /// Attempts to decode a MaxiCode barcode from the specified image file.
    /// </summary>
    /// <param name="imagePath">Path to the image containing the MaxiCode barcode.</param>
    /// <returns>True if decoding succeeds; otherwise, false.</returns>
    static bool TryDecodeMaxiCode(string imagePath)
    {
        try
        {
            // Initialize the reader for MaxiCode symbology
            using (var reader = new BarCodeReader(imagePath, DecodeType.MaxiCode))
            {
                // Iterate through all detected barcodes
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    // Attempt to decode complex MaxiCode data
                    MaxiCodeCodetext complex = ComplexCodetextReader.TryDecodeMaxiCode(result.Extended.MaxiCode.Mode, result.CodeText);
                    if (complex != null)
                    {
                        Console.WriteLine($"Decoded CodeText: {result.CodeText}");
                        // Additional processing of complex data can be added here
                    }
                    else
                    {
                        Console.WriteLine($"Decoded CodeText (no complex data): {result.CodeText}");
                    }
                    return true; // Decoding succeeded
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception during decoding: {ex.Message}");
        }

        return false; // No barcode found or decoding failed
    }
}