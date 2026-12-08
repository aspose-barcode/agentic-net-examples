// Title: Generate Code16K barcode with custom quiet zone and aspect ratio
// Description: Demonstrates creating a Code16K barcode, setting a right quiet zone coefficient of 7, adjusting the aspect ratio to 16, and saving the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as XDimension, QuietZone, and AspectRatio using the BarcodeGenerator class. Typical use cases include customizing barcode appearance for printing or digital display, where developers need precise control over size and spacing. The snippet shows common steps: instantiate BarcodeGenerator, modify Parameters, and save the image.
// Prompt: Generate a Code16K barcode, apply QuietZoneRightCoef 7, change AspectRatio to 16, and save PNG output.
// Tags: code16k, quietzone, aspectratio, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code16K barcode with custom quiet zone and aspect ratio, then saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, configures parameters, saves the image, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Determine temporary output file path
        string outputPath = Path.Combine(Path.GetTempPath(), "Code16K.png");

        // Initialize generator with Code16K symbology and sample text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code16K, "Aspose.Barcode"))
        {
            // Set basic module size (X-dimension) to 2 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Increase right quiet zone by coefficient 7
            generator.Parameters.Barcode.Code16K.QuietZoneRightCoef = 7;

            // Set aspect ratio to 16 (width/height)
            generator.Parameters.Barcode.Code16K.AspectRatio = 16f;

            // Save generated barcode as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform user where the file was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}