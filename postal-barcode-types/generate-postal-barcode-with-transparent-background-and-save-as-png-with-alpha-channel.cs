// Title: Generate Planet postal barcode with transparent background
// Description: Demonstrates creating a Planet postal barcode, setting a transparent background, and saving it as a PNG image that retains the alpha channel.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure visual properties such as background color and module size using the BarcodeGenerator class. Typical use cases include creating printable or digital postal barcodes with custom appearance for integration into web or desktop applications. Developers often need to generate barcodes with transparent backgrounds for overlay on UI elements or documents.
// Prompt: Generate a postal barcode with transparent background and save as PNG with alpha channel.
// Tags: planet, postal, barcode, generation, transparent, png, alpha, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Planet postal barcode with a transparent background
/// and saves it as a PNG image preserving the alpha channel.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "PostalPlanetTransparent.png");

        // Initialize the barcode generator for the Planet symbology with sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.Planet, "123456"))
        {
            // Set the background color to transparent
            generator.Parameters.BackColor = Color.Transparent;

            // Optionally adjust the module (X) dimension for better visual size
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the barcode as a PNG file; PNG format supports an alpha channel
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}