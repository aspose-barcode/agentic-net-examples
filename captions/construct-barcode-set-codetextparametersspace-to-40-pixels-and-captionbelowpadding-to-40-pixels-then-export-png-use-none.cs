// Title: Create PDF417 barcode with custom code text spacing and caption padding, export as PNG
// Description: Demonstrates how to generate a PDF417 barcode, adjust the spacing between code text characters, add a visible caption below with padding, and save the result as a PNG image.
// Category-Description: This example belongs to the barcode generation and customization category of Aspose.BarCode for .NET. It showcases the use of BarcodeGenerator, EncodeTypes, and the Parameters API to modify code text layout and caption appearance, which are common tasks when creating printable barcodes with human‑readable text. Developers often need to control spacing, padding, and visibility of captions to meet branding or layout requirements.
// Prompt: Construct a barcode, set CodeTextParameters.Space to 40 pixels and CaptionBelow.Padding to 40 pixels, then export PNG. Use a nonempty visible caption.
// Tags: pdf417, barcode generation, code text spacing, caption padding, png export, aspose.barcode, .net

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a PDF417 barcode with customized code text spacing and caption padding,
/// then saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Create a BarcodeGenerator for PDF417 symbology with the initial code text "Sample123".
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Sample123"))
        {
            // Set the spacing between characters in the code text to 40 pixels.
            generator.Parameters.Barcode.CodeTextParameters.Space.Pixels = 40;

            // Enable the caption below the barcode and assign its text.
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Sample Caption";

            // Apply a uniform padding of 40 pixels on all sides of the caption.
            generator.Parameters.CaptionBelow.Padding.Left.Pixels = 40;
            generator.Parameters.CaptionBelow.Padding.Top.Pixels = 40;
            generator.Parameters.CaptionBelow.Padding.Right.Pixels = 40;
            generator.Parameters.CaptionBelow.Padding.Bottom.Pixels = 40;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}