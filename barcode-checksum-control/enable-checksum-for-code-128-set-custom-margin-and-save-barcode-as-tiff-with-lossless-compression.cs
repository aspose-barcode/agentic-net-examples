// Title: Generate Code 128 barcode with checksum, custom margins, and TIFF output
// Description: Demonstrates how to enable the checksum for a Code 128 barcode, apply custom padding, and save the image as a lossless TIFF file using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating common tasks such as configuring barcode parameters (checksum, padding) and exporting to various image formats. Developers working with barcode creation often need to control symbology settings and output options, using classes like BarcodeGenerator, EncodeTypes, and BarCodeImageFormat.
// Prompt: Enable checksum for Code 128, set custom margin, and save the barcode as TIFF with lossless compression.
// Tags: code128, checksum, margin, tiff, lossless, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Code 128 barcode with checksum enabled,
/// applies custom margins, and saves the result as a lossless TIFF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the output directory and ensure it exists
        string outputDir = Path.Combine(Environment.CurrentDirectory, "output");
        Directory.CreateDirectory(outputDir);

        // Build the full file path for the generated TIFF image
        string filePath = Path.Combine(outputDir, "Code128Checksum.tiff");

        // Create a barcode generator for Code 128 with the specified data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Enable checksum (required for Code 128) and show it in the human‑readable text
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;
            generator.Parameters.Barcode.ChecksumAlwaysShow = true;

            // Apply custom padding of 10 points on all sides
            generator.Parameters.Barcode.Padding.Left.Point = 10f;
            generator.Parameters.Barcode.Padding.Top.Point = 10f;
            generator.Parameters.Barcode.Padding.Right.Point = 10f;
            generator.Parameters.Barcode.Padding.Bottom.Point = 10f;

            // Save the barcode as a TIFF image using lossless compression
            generator.Save(filePath, BarCodeImageFormat.Tiff);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {filePath}");
    }
}