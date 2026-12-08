// Title: Generate Code16K barcode with custom aspect ratio and quiet zone
// Description: Demonstrates creating a Code16K barcode, adjusting its aspect ratio and right quiet zone coefficient, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to configure barcode parameters such as AspectRatio and QuietZoneRightCoef using the BarcodeGenerator class. Typical use cases include customizing barcode dimensions for specific scanning requirements. Developers often need to modify these properties to meet industry standards or printer specifications.
// Prompt: Produce a Code16K barcode, set AspectRatio to 9, QuietZoneRightCoef to 9, then save as PNG.
// Tags: code16k, barcode, generation, aspectratio, quietzonerightcoef, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code16K barcode with custom aspect ratio and quiet zone, then saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, configures parameters, saves the image, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code16K.png");

        // Initialize barcode generator with Code16K symbology and sample text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code16K, "Aspose.Barcode"))
        {
            // Set basic X-dimension (pixel width of the narrowest bar)
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Adjust aspect ratio to 9 (height-to-width ratio)
            generator.Parameters.Barcode.Code16K.AspectRatio = 9f;

            // Set right quiet zone coefficient to 9 (extra space on the right side)
            generator.Parameters.Barcode.Code16K.QuietZoneRightCoef = 9;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}