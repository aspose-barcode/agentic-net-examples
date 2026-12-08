// Title: Barcode Recognition with Timeout Using Aspose.BarCode
// Description: Demonstrates generating a Code128 barcode image and reading it with a 5‑second timeout to abort recognition if processing exceeds the limit.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes and BarCodeReader for decoding them. Developers often need to set a timeout on recognition to prevent long‑running operations, especially when processing large or complex images. The key API classes demonstrated are BarcodeGenerator, BarCodeReader, and related enums such as EncodeTypes and DecodeType.
// Prompt: Set TimeOut property to five seconds to abort recognition if processing exceeds the specified limit.
// Tags: barcode, code128, generation, recognition, timeout, aspose.barcode, image, decoding

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates creating a Code128 barcode and reading it with a timeout to abort long‑running recognition.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, reads it with a 5‑second timeout, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for the demo files
        string tempDir = Path.Combine(Path.GetTempPath(), "BarcodeTimeoutDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string barcodePath = Path.Combine(tempDir, "code128.png");

        // Generate a simple Code128 barcode image and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456789"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Initialize the barcode reader for Code128 and set a 5‑second timeout (5000 ms)
        using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
        {
            reader.Timeout = 5000; // Timeout in milliseconds

            try
            {
                // Attempt to read barcodes from the image
                reader.ReadBarCodes();
                Console.WriteLine($"Found {reader.FoundCount} barcode(s).");

                // Output each detected barcode's type and text
                foreach (BarCodeResult result in reader.FoundBarCodes)
                {
                    Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                }
            }
            catch (RecognitionAbortedException ex)
            {
                // Handle the case where recognition was aborted due to timeout
                Console.WriteLine($"Recognition aborted after timeout: {ex.Message}");
            }
        }

        // Clean up temporary files and directory
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempDir);
        }
        catch
        {
            // Ignored – cleanup failures should not affect program exit
        }
    }
}