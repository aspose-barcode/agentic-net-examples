// Title: Generate Code128 barcode with caption and no line wrap
// Description: Demonstrates creating a Code128 barcode, adding a visible caption below, disabling line wrapping, and saving the image as PNG.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes, configure caption parameters (visibility, text, NoWrap, font size), and export the result to a PNG file. Typical use cases include adding descriptive text to barcodes for labeling, inventory, or packaging where line breaks must be avoided. Developers often need to customize caption appearance and output format when integrating barcode generation into .NET applications.
// Prompt: Generate a Code128 barcode from supplied payload data, disable line breaks in bottom caption via NoWrap true, then save PNG. Set nonempty visible caption text.
// Tags: code128, barcode, caption, nowrap, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with a visible caption and no line wrapping, then saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, configures caption settings, saves the image, and writes the output path to console.
    /// </summary>
    static void Main()
    {
        // Define the data to encode and the output file location.
        string payload = "1234567890";
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");

        // Initialize the barcode generator with Code128 symbology and the payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Enable the caption below the barcode, set its text, disable line wrapping, and specify font size.
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Sample Caption";
            generator.Parameters.CaptionBelow.NoWrap = true;
            generator.Parameters.CaptionBelow.Font.Size.Point = 12f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}