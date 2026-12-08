// Title: Read All Detected Barcode Types from an Image Using Aspose.BarCode
// Description: This example generates a Code128 barcode image, then uses BarCodeReader to detect and list all barcode types present in the image.
// Category-Description: Demonstrates Aspose.BarCode generation and recognition workflows. It showcases the BarcodeGenerator for creating barcode images and the BarCodeReader for scanning images and retrieving all supported barcode types. Typical use cases include batch processing of scanned documents, inventory automation, and validation of printed barcodes. Developers often need to combine these APIs to generate test data and verify decoding capabilities across multiple symbologies.
// Prompt: Instantiate BarCodeReader with an image file path and read all detected barcode types.
// Tags: barcode symbology, barcode generation, barcode recognition, code128, decode all, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates how to generate a barcode image and read all detected barcode types from it using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a sample barcode, reads all detected types, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the sample barcode image
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the full path for the generated barcode image
        string barcodePath = Path.Combine(tempFolder, "sample.png");

        // Generate a Code128 barcode image and save it as PNG
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the image file was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create the barcode image.");
            return;
        }

        // Initialize BarCodeReader to detect all supported barcode types in the image
        using (BarCodeReader reader = new BarCodeReader(barcodePath, DecodeType.AllSupportedTypes))
        {
            Console.WriteLine("Detected barcodes:");
            // Iterate through all detected barcodes and output their type and value
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
            }
        }

        // Attempt to delete the temporary image file and folder; ignore any errors
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Cleanup errors are non‑critical for this example
        }
    }
}