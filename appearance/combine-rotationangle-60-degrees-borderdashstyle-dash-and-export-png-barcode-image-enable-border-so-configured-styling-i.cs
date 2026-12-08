// Title: Rotate Barcode 60° with Dashed Border and Export as PNG
// Description: Demonstrates generating a Code128 barcode, rotating it 60 degrees, applying a visible dashed border, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to customize barcode appearance using the BarcodeGenerator class. It covers rotation, border styling (visibility, dash style, width), and image export, common tasks for developers creating branded or styled barcodes for print and web.
// Prompt: Combine RotationAngle 60 degrees, Border.DashStyle Dash, and export PNG barcode image. Enable the border so the configured styling is visible.
// Tags: code128, rotation, border, dashstyle, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Generates a Code128 barcode, rotates it, adds a dashed border, and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, applies styling, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "RotatedDashedBorder.png");

        // Initialize the barcode generator with Code128 symbology and the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "ASPOSE"))
        {
            // Set the rotation angle to 60 degrees.
            generator.Parameters.RotationAngle = 60f;

            // Enable the border and configure its appearance.
            generator.Parameters.Border.Visible = true;               // Make the border visible.
            generator.Parameters.Border.DashStyle = BorderDashStyle.Dash; // Use a dashed line style.
            generator.Parameters.Border.Width.Pixels = 5f;            // Set border thickness for better visibility.

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}