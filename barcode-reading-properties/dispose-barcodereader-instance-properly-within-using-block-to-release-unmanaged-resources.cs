// Title: Generate and Read a Code128 Barcode with Proper Resource Disposal
// Description: This example creates a Code128 barcode image, saves it to a temporary file, reads the barcode using BarCodeReader, and cleans up resources.
// Category-Description: Demonstrates Aspose.BarCode generation and recognition workflows. It showcases the use of BarcodeGenerator to encode data, BarCodeReader to decode barcodes, and proper disposal of unmanaged resources via using blocks. Developers working with barcode creation, scanning, or batch processing often need these patterns to ensure memory safety and file cleanup.
// Prompt: Dispose BarCodeReader instance properly within a using block to release unmanaged resources.
// Tags: barcode symbology, generation, recognition, code128, disposal, aspose.barcode, png

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates how to generate a Code128 barcode, read it, and clean up resources correctly.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode image, reads it, and deletes the temporary file.
    /// </summary>
    static void Main()
    {
        // Define a temporary file path for the generated barcode image
        string imagePath = Path.Combine(Path.GetTempPath(), "sample_barcode.png");

        // Generate a Code128 barcode and save it as a PNG file
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create the barcode image.");
            return;
        }

        // Read the barcode from the image using a using block to ensure proper disposal of BarCodeReader
        using (var reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            var results = reader.ReadBarCodes();
            foreach (var result in results)
            {
                Console.WriteLine($"Detected Type: {result.CodeTypeName}, Text: {result.CodeText}");
            }
        }

        // Attempt to delete the temporary image file; ignore any errors that occur during cleanup
        try
        {
            File.Delete(imagePath);
        }
        catch
        {
            // Suppress exceptions to avoid breaking the flow if the file cannot be deleted
        }
    }
}