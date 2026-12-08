// Title: Generate Code128 barcode with magenta caption and cyan border, saved as BMP
// Description: Demonstrates setting a visible caption with magenta text and a cyan border on a Code128 barcode, then saving the result as a BMP image.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, showcasing how to customize barcode appearance using the BarcodeGenerator class. It covers setting caption parameters, border styling, and selecting output formats—common tasks for developers who need branded or visually distinct barcodes in applications such as packaging, inventory, or marketing.
// Prompt: Set CaptionParameters.TextColor Magenta and BorderParameters.Color Cyan, generate barcode, save BMP. Use a visible border and a nonempty visible caption.
// Tags: code128, caption, border, bmp, aspose.barcode, barcodegeneration, color, imageformat

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Code128 barcode with a magenta caption and cyan border,
/// then saves it as a BMP file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, applies visual customizations, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.bmp");

        // Create a BarcodeGenerator for Code128 with the data "123456"
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Configure the top caption: make it visible, set text, and apply magenta color
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Sample Caption";
            generator.Parameters.CaptionAbove.TextColor = Color.Magenta;

            // Configure the border: make it visible, set cyan color, and define width
            generator.Parameters.Border.Visible = true;
            generator.Parameters.Border.Color = Color.Cyan;
            generator.Parameters.Border.Width.Pixels = 2f;

            // Save the generated barcode as a BMP image
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}