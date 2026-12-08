// Title: Generate ITF‑14 barcode with no border and custom quiet zone
// Description: Demonstrates creating an ITF‑14 barcode, disabling the frame border, setting a quiet zone coefficient of 10, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure ITF‑14 specific parameters such as border style and quiet zone. It uses the BarcodeGenerator class with EncodeTypes.ITF14 and shows typical steps for customizing barcode appearance before saving to an image format. Developers often need to adjust these settings for packaging and shipping labels where precise barcode dimensions are required.
// Prompt: Generate ITF‑14 barcode with frame style ITF14BorderType.None, ITFParameters.QuietZoneCoef set to 10, and save PNG.
// Tags: itf14, barcode, generation, border, quietzone, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an ITF‑14 barcode with no border and a custom quiet zone, then saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, configures parameters, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "ITF14_None_QuietZone10.png");

        // Initialize the barcode generator for ITF‑14 symbology with the provided data
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF14, "12345678901231"))
        {
            // Set the X-dimension (module width) to 2 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Disable the border frame around the barcode
            generator.Parameters.Barcode.ITF.BorderType = ITF14BorderType.None;

            // Set quiet zone coefficient to 10 (increases surrounding whitespace)
            generator.Parameters.Barcode.ITF.QuietZoneCoef = 10;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}