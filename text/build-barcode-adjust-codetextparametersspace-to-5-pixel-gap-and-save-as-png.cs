// Title: Generate Code128 barcode with custom text spacing and save as PNG
// Description: This example creates a Code128 barcode, sets a 5‑pixel gap between characters, and writes the image to a PNG file.
// Category-Description: Demonstrates Aspose.BarCode generation features, focusing on BarcodeGenerator, EncodeTypes, and CodeTextParameters. Typical use cases include customizing barcode appearance such as character spacing, then exporting to common image formats. Developers working with barcode creation often need to adjust visual parameters before saving or printing the barcode.
// Prompt: Build a barcode, adjust CodeTextParameters.Space to a 5‑pixel gap, and save as PNG.
// Tags: code128, barcode generation, spacing, png, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with a custom character spacing
/// and saves it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "barcode.png");

        // Create a BarcodeGenerator for Code128 with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set a 5‑pixel gap between characters in the barcode text.
            generator.Parameters.Barcode.CodeTextParameters.Space.Pixels = 5f;

            // Save the generated barcode image as PNG.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}