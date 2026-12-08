// Title: Generate Code128 barcode with custom border and PNG output
// Description: Demonstrates creating a Code128 barcode, applying a visible red border of 4 pixels, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to customize barcode appearance using the Border settings and export the barcode to an image file. It showcases key API classes such as BarcodeGenerator, EncodeTypes, BarCodeImageFormat, and the drawing Color struct. Developers often need to adjust visual properties like border visibility, width, and color before saving barcodes in formats like PNG for web or print use.
// Prompt: Set Border.Visible true, Border.Width 4 pixels, Border.Color to custom, and export PNG barcode.
// Tags: code128, border, png, aspose.barcode, generation, image-export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode with a custom border and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, configures border properties, and writes the PNG file.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize the barcode generator with Code128 symbology and data "123456"
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Enable border visibility
            generator.Parameters.Border.Visible = true;
            // Set border width to 4 pixels
            generator.Parameters.Border.Width.Pixels = 4f;
            // Set border color to custom red
            generator.Parameters.Border.Color = Color.FromArgb(255, 0, 0); // Red border

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}