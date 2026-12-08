// Title: Generate Code128 barcode with colored text and caption, saved as TIFF
// Description: Demonstrates how to set the barcode's code text color to Chocolate and the caption text color to CornflowerBlue, enable a visible caption, and save the result as a TIFF image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and rendering parameters such as CodeTextParameters and CaptionAbove. Developers often need to customize barcode appearance—colors, fonts, captions—and export to various image formats like TIFF for printing or archival.
// Prompt: Set CodeTextParameters.Color Chocolate and CaptionParameters.TextColor CornflowerBlue, generate barcode, save TIFF. Use a nonempty visible caption.
// Tags: code128, barcode, color, caption, tiff, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Code128 barcode with custom colors and a visible caption,
/// then saves it as a TIFF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output TIFF file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.tiff");

        // Create a BarcodeGenerator for Code128 with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set the color of the barcode's code text to Chocolate.
            generator.Parameters.Barcode.CodeTextParameters.Color = Color.Chocolate;

            // Enable the caption above the barcode, set its text, and apply CornflowerBlue color.
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Sample Caption";
            generator.Parameters.CaptionAbove.TextColor = Color.CornflowerBlue;

            // Render and save the barcode as a TIFF image.
            generator.Save(outputPath, BarCodeImageFormat.Tiff);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}