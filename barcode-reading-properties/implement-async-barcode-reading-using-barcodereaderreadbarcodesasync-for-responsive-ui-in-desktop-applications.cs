// Title: Asynchronous QR Code Generation and Reading Example
// Description: Demonstrates generating a QR code image and reading it asynchronously using Aspose.BarCode, suitable for responsive desktop UI.
// Category-Description: Shows how to use Aspose.BarCode's BarcodeGenerator and BarCodeReader classes for image-based barcode operations. Typical use cases include creating barcodes for display or printing and decoding them without blocking the UI thread. Developers often need async patterns like Task.Run to keep applications responsive while performing recognition.
// Prompt: Implement async barcode reading using BarCodeReader.ReadBarCodesAsync for responsive UI in desktop applications.
// Tags: qr code, async, barcode reading, aspose.barcode, barcode generation, desktop ui

using System;
using System.IO;
using System.Threading.Tasks;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates asynchronous barcode generation and recognition using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the sample. Generates a QR code, saves it to a temporary file,
    /// reads the barcode asynchronously, and cleans up resources.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static async Task Main(string[] args)
    {
        // Create a unique temporary folder for the sample barcode image
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeAsyncSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "sample.png");

        // Generate a QR code image and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Hello Aspose"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the image file was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Asynchronously read barcodes from the generated image
        using (var reader = new BarCodeReader(barcodePath, DecodeType.QR))
        {
            // Offload the synchronous ReadBarCodes call to a background thread
            BarCodeResult[] results = await Task.Run(() => reader.ReadBarCodes());

            if (results.Length == 0)
            {
                Console.WriteLine("No barcodes detected.");
            }
            else
            {
                // Output details of each detected barcode
                foreach (var result in results)
                {
                    Console.WriteLine($"Detected Type: {result.CodeTypeName}");
                    Console.WriteLine($"Detected Text: {result.CodeText}");
                    Console.WriteLine($"Reading Quality: {result.ReadingQuality}");
                }
            }
        }

        // Clean up temporary files and folder
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignored – cleanup failures should not affect program outcome
        }
    }
}