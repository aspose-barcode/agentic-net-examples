// Title: Generate Code128 barcode with automatic font sizing and save as PNG
// Description: Demonstrates creating a Code128 barcode, enabling automatic font sizing via CodeTextParameters.FontMode, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode appearance using the BarcodeGenerator class. It shows typical use cases such as setting automatic font mode for human‑readable text and exporting the result to common image formats. Developers working with barcode creation often need to adjust text rendering, choose symbologies, and save images for integration into documents or web pages.
// Prompt: Create a barcode, enable automatic font sizing by setting CodeTextParameters.FontMode to FontMode.Auto, and save PNG.
// Tags: code128, automatic font sizing, png, barcodelabel, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode, applies automatic font sizing,
/// and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path where the barcode image will be saved.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "barcode.png");

        // Create a BarcodeGenerator for Code128 symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Enable automatic font sizing for the human‑readable text.
            generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Auto;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}