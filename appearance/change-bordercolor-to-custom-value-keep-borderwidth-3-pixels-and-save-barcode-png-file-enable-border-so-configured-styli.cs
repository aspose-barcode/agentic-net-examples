// Title: Generate Code128 Barcode with Custom Border
// Description: Demonstrates creating a Code128 barcode, enabling a visible border, setting its width to 3 pixels, applying a custom blue color, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to customize barcode appearance using the Parameters.Border API. Developers often need to adjust border visibility, thickness, color, and dash style to match branding or UI requirements. The key classes shown are BarcodeGenerator, EncodeTypes, and BarCodeImageFormat, useful for generating barcodes in various formats.
// Prompt: Change Border.Color to a custom value, keep Border.Width 3 pixels, and save barcode PNG file. Enable the border so the configured styling is visible.
// Tags: code128, border, color, width, png, generation, aspose.barcode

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
    /// Entry point of the application. Creates a barcode, configures its border, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CustomBorderBarcode.png");

        // Initialize the barcode generator with Code128 symbology and the desired data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Enable the border so it will be rendered.
            generator.Parameters.Border.Visible = true;

            // Set the border thickness to 3 pixels.
            generator.Parameters.Border.Width.Pixels = 3f;

            // Apply a custom blue color to the border (ARGB: 255, 0, 120, 215).
            generator.Parameters.Border.Color = Color.FromArgb(255, 0, 120, 215);

            // Use a solid dash style for the border line.
            generator.Parameters.Border.DashStyle = BorderDashStyle.Solid;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}