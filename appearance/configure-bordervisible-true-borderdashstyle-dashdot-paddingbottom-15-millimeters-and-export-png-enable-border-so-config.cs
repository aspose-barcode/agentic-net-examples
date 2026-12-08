// Title: Configure barcode border, padding, and export as PNG
// Description: Demonstrates enabling a visible border, setting its dash style, adjusting bottom padding, and saving the barcode as a PNG file using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to customize barcode appearance with the BarcodeGenerator class. It covers common tasks such as configuring borders, padding, and exporting images, which developers frequently need when integrating barcodes into documents, labels, or UI components.
// Prompt: Configure Border.Visible true, Border.DashStyle DashDot, Padding.Bottom 15 millimeters, and export PNG. Enable the border so the configured styling is visible.
// Tags: barcode, code128, border, padding, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Code128 barcode, customizes its border and padding,
/// and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize the barcode generator with Code128 symbology and sample text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample"))
        {
            // Enable the border and set its dash style to DashDot.
            generator.Parameters.Border.Visible = true;
            generator.Parameters.Border.DashStyle = BorderDashStyle.DashDot;

            // Set the bottom padding of the barcode to 15 millimeters.
            generator.Parameters.Barcode.Padding.Bottom.Millimeters = 15f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}