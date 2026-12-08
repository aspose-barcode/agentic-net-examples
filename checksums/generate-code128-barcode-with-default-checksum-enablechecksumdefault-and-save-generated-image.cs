// Title: Generate Code128 Barcode with Default Checksum and Save as PNG
// Description: This example creates a Code128 barcode using the default checksum setting and saves it as a PNG image file.
// Category-Description: Demonstrates basic barcode generation using Aspose.BarCode. It covers the BarcodeGenerator class, setting checksum options via EnableChecksum, and exporting the barcode to common image formats. Useful for developers needing quick barcode creation for labeling, inventory, or shipping applications.
// Prompt: Generate a Code128 barcode with default checksum (EnableChecksum.Default) and save the generated image.
// Tags: code128, barcode, checksum, png, aspose.barcode, generation, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with the default checksum
/// and saves it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path where the barcode image will be saved.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "code128.png");

        // Create a BarcodeGenerator for Code128 symbology with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456789"))
        {
            // Enable the default checksum behavior for the barcode.
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Default;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}