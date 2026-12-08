// Title: Read barcodes from a PNG and report CodeText with byte length
// Description: This example creates a Code128 barcode image, reads the image back, and prints each detected barcode's text together with the length of its raw byte array.
// Category-Description: Demonstrates Aspose.BarCode generation and recognition APIs. The sample uses BarcodeGenerator to create a barcode image, then BarCodeReader with DecodeType.AllSupportedTypes to detect any barcode present. Typical scenarios include batch processing of scanned documents, validating barcode data integrity, and generating diagnostic reports. Developers often need to combine generation and reading in automated workflows, making this pattern a common reference for barcode handling in .NET.
// Prompt: Read barcodes from a PNG, generate a combined report listing CodeText and CodeBytes length on each line.
// Tags: barcode, symbology, read, png, report, aspose.barcode, generation, recognition, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that generates a barcode image, reads it, and reports each barcode's text and raw byte length.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a temporary PNG with a Code128 barcode, reads it, and outputs a simple report.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the sample files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the full path for the generated PNG image
        string imagePath = Path.Combine(tempFolder, "sample.png");

        // Generate a Code128 barcode image and save it as PNG
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Set the X-dimension (module width) to 3 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 3f;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image file was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create the barcode image.");
            return;
        }

        // Read all supported barcodes from the PNG file
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            BarCodeResult[] results = reader.ReadBarCodes();

            // If no barcodes were detected, inform the user
            if (results.Length == 0)
            {
                Console.WriteLine("No barcodes detected in the image.");
            }
            else
            {
                // Output each barcode's text and the length of its raw byte array
                foreach (BarCodeResult result in results)
                {
                    int bytesLength = result.CodeBytes != null ? result.CodeBytes.Length : 0;
                    Console.WriteLine($"CodeText: {result.CodeText}, CodeBytes Length: {bytesLength}");
                }
            }
        }

        // Attempt to clean up temporary files and folder; ignore any errors
        try
        {
            File.Delete(imagePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Cleanup failures are non‑critical; they do not affect program logic
        }
    }
}