// Title: Generate a Purple Code128 Barcode with Custom RGB Color
// Description: Demonstrates how to generate a Code128 barcode and apply a custom purple foreground color using RGB values.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to customize barcode appearance with the BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical use cases include branding, product labeling, and visual differentiation by applying specific colors. Developers often need to adjust barcode colors to match corporate identity or design guidelines.
// Prompt: Apply a custom foreground color using RGB (128,0,128) to produce a purple barcode for branding purposes.
// Tags: code128, barcode generation, custom color, png, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Contains the entry point for the barcode generation example.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a Code128 barcode with a custom purple color and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the full path where the barcode image will be saved.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "purple_barcode.png");

        // Create a BarcodeGenerator for Code128 symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample"))
        {
            // Set the barcode's foreground (bar) color to purple using RGB (128, 0, 128).
            generator.Parameters.Barcode.BarColor = Color.FromArgb(128, 0, 128);

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}