// Title: Generate PDF417 barcode with custom spacing and caption, save as PNG
// Description: Demonstrates creating a PDF417 barcode, adjusting the space between barcode and code text, adding a visible caption with padding, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode appearance using the BarcodeGenerator class. It covers setting CodeTextParameters, managing CaptionAbove properties, and exporting to common image formats. Developers working with barcode creation often need to customize text spacing, captions, and output files, making this a typical use case for the Aspose.BarCode API.
// Prompt: Build a barcode, set CodeTextParameters.Space to 5 pixels and CaptionAbove.Padding to 5 pixels, then save PNG. Use a nonempty visible caption.
// Tags: pdf417, barcode, generation, spacing, caption, png, aspose.barcode, code text parameters, captionabove

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a PDF417 barcode with custom text spacing and a caption,
/// then saves the image as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Creates the barcode, configures appearance, and writes the PNG file to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize the barcode generator with PDF417 symbology and sample code text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "SampleCode"))
        {
            // Set the spacing between the barcode bars and the code text to 5 pixels.
            generator.Parameters.Barcode.CodeTextParameters.Space.Pixels = 5f;

            // Enable and configure the caption that appears above the barcode.
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Sample Caption";

            // Apply uniform padding of 5 pixels on all sides of the caption.
            generator.Parameters.CaptionAbove.Padding.Left.Pixels = 5f;
            generator.Parameters.CaptionAbove.Padding.Top.Pixels = 5f;
            generator.Parameters.CaptionAbove.Padding.Right.Pixels = 5f;
            generator.Parameters.CaptionAbove.Padding.Bottom.Pixels = 5f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}