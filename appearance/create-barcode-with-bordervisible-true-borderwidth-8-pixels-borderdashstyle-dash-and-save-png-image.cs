// Title: Generate Code128 Barcode with Custom Border and Save as PNG
// Description: This example creates a Code128 barcode, configures a visible dashed border of 8 pixels width, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation with border customization. It uses BarcodeGenerator, EncodeTypes, and Border parameters to modify visual appearance, a common requirement when integrating barcodes into printed materials or UI. Developers often need to adjust border visibility, thickness, and dash style before exporting to image formats like PNG, JPEG, or PDF.
// Prompt: Create barcode with Border.Visible true, Border.Width 8 pixels, Border.DashStyle Dash, and save PNG image.
// Tags: barcode, code128, border, dashstyle, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with a customized border and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode, applies border settings, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize the barcode generator with Code128 symbology and the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Enable the border around the barcode.
            generator.Parameters.Border.Visible = true;

            // Set the border width to 8 pixels.
            generator.Parameters.Border.Width.Pixels = 8f;

            // Apply a dashed line style to the border.
            generator.Parameters.Border.DashStyle = BorderDashStyle.Dash;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}