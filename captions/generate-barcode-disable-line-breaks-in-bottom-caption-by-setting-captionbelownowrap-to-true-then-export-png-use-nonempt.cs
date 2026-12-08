// Title: Generate Code128 barcode with bottom caption and no line wrap, export to PNG
// Description: Demonstrates creating a Code128 barcode, adding a visible bottom caption, disabling line wrapping, and saving the image as PNG.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as captions, text wrapping, and image output. It uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, common for developers needing custom barcode visuals in .NET applications.
// Prompt: Generate a barcode, disable line breaks in the bottom caption by setting CaptionBelow.NoWrap to true, then export PNG. Use a nonempty visible caption.
// Tags: code128, caption, nowrap, png, generation, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates barcode generation with a bottom caption and no line wrap, saved as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures caption settings, and saves the image.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file
        string outputPath = Path.Combine(Environment.CurrentDirectory, "barcode.png");

        // Initialize the barcode generator with Code128 symbology and the data to encode
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Enable the bottom caption and set its visible text
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Bottom Caption Example";

            // Disable line breaks in the caption to keep it on a single line
            generator.Parameters.CaptionBelow.NoWrap = true;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}