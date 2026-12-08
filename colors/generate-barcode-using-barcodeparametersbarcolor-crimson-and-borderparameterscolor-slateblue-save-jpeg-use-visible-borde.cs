// Title: Generate barcode with custom colors and border saved as JPEG
// Description: Demonstrates how to create a Code128 barcode, set the bar color to Crimson, add a visible SlateBlue border, and save the image as a JPEG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, BarcodeParameters, and BorderParameters to customize barcode appearance. Typical use cases include branding, visual distinction, and preparing barcode images for web or print. Developers often need to adjust colors, borders, and output formats when integrating barcodes into applications.
// Prompt: Generate barcode using BarcodeParameters.BarColor Crimson and BorderParameters.Color SlateBlue, save JPEG. Use a visible border.
// Tags: code128, barcode generation, color customization, border, jpeg, aspose.barcode, aspnet

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Code128 barcode with custom bar and border colors,
/// then saves the result as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the output directory relative to the current working folder.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");

        // Ensure the output directory exists.
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the generated JPEG file.
        string outputPath = Path.Combine(outputDir, "barcode.jpg");

        // Initialize the barcode generator with Code128 symbology and sample data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Set the barcode bars to Crimson.
            generator.Parameters.Barcode.BarColor = Color.Crimson;

            // Enable a visible border and configure its appearance.
            generator.Parameters.Border.Visible = true;
            generator.Parameters.Border.Color = Color.SlateBlue;
            generator.Parameters.Border.Width.Pixels = 2f;
            generator.Parameters.Border.DashStyle = BorderDashStyle.Solid;

            // Save the barcode image as a JPEG file.
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}