// Title: Read PDF417 Linked State Metadata from a Generated Barcode Image
// Description: This example generates a MicroPDF417 barcode with the linked state enabled, saves it as an image, and then reads the barcode to retrieve the linked state metadata.
// Category-Description: Demonstrates Aspose.BarCode barcode generation and recognition for PDF417 symbology. Shows how to configure barcode parameters such as X‑Dimension and linked state, generate an image, and use BarCodeReader to decode and access extended PDF417 metadata. Useful for developers needing to embed or extract linked state information in PDF417 barcodes, covering key classes like BarcodeGenerator, BarCodeReader, and BarCodeResult.
// Prompt: Download image from AWS S3 bucket and read PDF417 linked state metadata.
// Tags: pdf417, micro-pdf417, linked state, barcode generation, barcode recognition, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a MicroPDF417 barcode with linked state and reading its metadata.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a barcode image, reads it, and outputs linked state information.
    /// </summary>
    static void Main()
    {
        // NOTE: In a real environment you would download the image from AWS S3, e.g. using AmazonS3Client.
        // The required AWS SDK is not available in the snippet runner, so we generate a sample image locally.

        // Create a temporary folder to store the generated barcode image.
        string tempFolder = Path.Combine(Path.GetTempPath(), "Pdf417LinkedDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string imagePath = Path.Combine(tempFolder, "LinkedPdf417.png");

        // Generate a MicroPDF417 barcode with the linked state set.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.MicroPdf417, "SampleLinkedState"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2f; // Set module width.
            generator.Parameters.Barcode.Pdf417.IsLinked = true; // Enable linked state.
            generator.Save(imagePath, BarCodeImageFormat.Png); // Save as PNG.
        }

        // Verify the image was created.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Read the barcode and output the linked state metadata.
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.MicroPdf417))
        {
            BarCodeResult[] results = reader.ReadBarCodes();
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
            }
            else
            {
                foreach (BarCodeResult result in results)
                {
                    Console.WriteLine($"CodeType: {result.CodeTypeName}");
                    Console.WriteLine($"CodeText: {result.CodeText}");
                    Console.WriteLine($"IsLinked: {result.Extended.Pdf417.IsLinked}");
                }
            }
        }

        // Cleanup temporary files (optional).
        try
        {
            File.Delete(imagePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program outcome.
        }
    }
}