// Title: Generate a OneCode barcode with 31 digits and save as PNG
// Description: Demonstrates creating a OneCode barcode containing thirty‑one numeric characters, setting a custom bar height, and exporting the result to a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.OneCode. Typical use cases include encoding numeric data for inventory, tracking, or authentication purposes where a fixed-length OneCode is required. Developers often need to adjust visual parameters such as bar height and X‑dimension before saving the barcode in common image formats like PNG.
// Prompt: Create a OneCode barcode of thirty‑one digits, set BarHeight.Pixels 90, and export PNG file.
// Tags: onecode, barcode, generation, png, barheight, xdimension, aspnet, aspnetcore, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a OneCode barcode with thirty‑one digits,
/// configures visual parameters, and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "OneCode31Digits.png");

        // The 31‑digit numeric string to encode in the OneCode barcode.
        string codeText = "1234567890123456789012345678901";

        // Create a BarcodeGenerator for the OneCode symbology with the specified text.
        using (var generator = new BarcodeGenerator(EncodeTypes.OneCode, codeText))
        {
            // Set the bar height to 90 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 90;

            // Set the X‑dimension (module width) to 4 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode as a PNG image to the output path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"OneCode barcode saved to: {outputPath}");
    }
}