// Title: Generate a Code128 barcode with transparent background saved as PNG
// Description: Demonstrates creating a Code128 barcode, setting a fully transparent background, and exporting it to a PNG file while preserving the alpha channel.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating how to customize barcode appearance using the BarcodeGenerator class. It shows how to modify background and bar colors and save the result in a format that supports transparency (PNG). Developers working with barcode rendering often need to produce images with transparent backgrounds for overlaying on UI elements or documents.
// Prompt: Produce a barcode with transparent background and export it as PNG preserving the alpha channel.
// Tags: code128, barcode, transparent background, png, alpha channel, aspose.barcode, image generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Code128 barcode with a transparent background
/// and saves it as a PNG image preserving the alpha channel.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the system temporary folder.
        string outputPath = Path.Combine(Path.GetTempPath(), "TransparentBarcode.png");

        // Ensure the target directory exists.
        string dir = Path.GetDirectoryName(outputPath);
        if (!Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }

        // Create a barcode generator for Code128 with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set the background color to fully transparent (alpha = 0).
            generator.Parameters.BackColor = Color.FromArgb(0, 0, 0, 0);

            // Set the barcode (bars) color to black.
            generator.Parameters.Barcode.BarColor = Color.Black;

            // Save the barcode as a PNG file, which retains the alpha channel.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}