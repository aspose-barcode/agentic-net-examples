// Title: Generate Code11 Barcode with Default Checksum and Save as PNG
// Description: This example creates a Code11 barcode using the default checksum setting and saves the image as a PNG file.
// Category-Description: Demonstrates basic barcode generation using Aspose.BarCode. It covers the BarcodeGenerator class, setting checksum options via EnableChecksum, and exporting the result to common image formats. Developers working with barcode creation for inventory, labeling, or tracking often need to quickly generate images with default settings.
// Prompt: Generate a Code11 barcode with default checksum (EnableChecksum.Default) and save the generated image.
// Tags: code11,barcode,generation,checksum,output,png,aspose.barcode,aspnet

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code11 barcode with the default checksum
/// and saves it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define a temporary directory to store the generated barcode image.
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        // Ensure the directory exists.
        Directory.CreateDirectory(outputDir);
        // Build the full file path for the output PNG image.
        string outputPath = Path.Combine(outputDir, "Code11.png");

        // Create a BarcodeGenerator for Code11 symbology with the data "123456".
        using (var generator = new BarcodeGenerator(EncodeTypes.Code11, "123456"))
        {
            // Enable the default checksum behavior.
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Default;
            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Code11 barcode saved to: {outputPath}");
    }
}