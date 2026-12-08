// Title: Generate Code39 barcode with default checksum and save as PNG
// Description: Demonstrates creating a Code39 barcode using Aspose.BarCode, enabling the default checksum setting, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Code39FullASCII, configure checksum options via the Parameters.Barcode.IsChecksumEnabled property, and export the barcode to common image formats. Developers often need to generate barcodes for inventory, shipping, or labeling systems and require control over checksum behavior and output file types.
// Prompt: Generate a Code39 barcode with default checksum setting (EnableChecksum.Default) and save the image.
// Tags: code39, barcode, checksum, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code39 barcode with the default checksum setting
/// and saves it as a PNG image file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "Code39.png");

        // Create a BarcodeGenerator for Code39FullASCII symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39FullASCII, "CODE39"))
        {
            // Set the checksum mode to the default behavior.
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Default;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}