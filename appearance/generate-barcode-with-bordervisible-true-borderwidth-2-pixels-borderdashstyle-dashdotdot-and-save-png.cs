// Title: Generate Code128 barcode with custom border and save as PNG
// Description: This example creates a Code128 barcode, configures a visible border with specific width and dash style, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation with border customization. It uses BarcodeGenerator, EncodeTypes, and Border parameters to adjust visual appearance, a common requirement when integrating barcodes into printed materials or UI. Developers often need to control border visibility, thickness, and dash patterns to match branding or layout specifications.
// Prompt: Generate barcode with Border.Visible true, Border.Width 2 pixels, Border.DashStyle DashDotDot, and save PNG.
// Tags: code128, barcode generation, border, png, aspose.barcode, bordercustomization, imageformat

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode with a customized border and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, applies border settings, and writes the file to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path.
        string outputPath = "barcode.png";

        // Initialize the barcode generator with Code128 symbology and the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Enable the border around the barcode.
            generator.Parameters.Border.Visible = true;

            // Set the border width to 2 pixels.
            generator.Parameters.Border.Width.Pixels = 2f;

            // Apply a DashDotDot dash style to the border.
            generator.Parameters.Border.DashStyle = BorderDashStyle.DashDotDot;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}