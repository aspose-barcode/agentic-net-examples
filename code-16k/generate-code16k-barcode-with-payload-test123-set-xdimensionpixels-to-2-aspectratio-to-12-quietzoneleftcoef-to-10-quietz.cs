// Title: Generate Code16K barcode and save as PNG
// Description: Demonstrates creating a Code16K barcode with the payload "TEST123", customizing XDimension, aspect ratio, and quiet zone coefficients, then saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Code16K. It shows typical configuration of barcode parameters such as XDimension, aspect ratio, and quiet zone settings, which developers commonly adjust when creating high‑density linear barcodes for printing or labeling. The snippet is useful for anyone needing to produce Code16K barcodes programmatically in .NET applications.
// Prompt: Generate a Code16K barcode with payload "TEST123", set XDimension.Pixels to 2, AspectRatio to 12, QuietZoneLeftCoef to 10, QuietZoneRightCoef to 10, and save PNG.
// Tags: code16k, barcode, generation, png, aspose.barcode, xdimension, aspectratio, quietzone

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code16K barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code16K.png");

        // Initialize the barcode generator with Code16K symbology and the desired text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code16K, "TEST123"))
        {
            // Set the X-dimension (module width) to 2 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Configure Code16K‑specific parameters
            generator.Parameters.Barcode.Code16K.AspectRatio = 12f;               // Height‑to‑width ratio
            generator.Parameters.Barcode.Code16K.QuietZoneLeftCoef = 10;        // Left quiet zone multiplier
            generator.Parameters.Barcode.Code16K.QuietZoneRightCoef = 10;       // Right quiet zone multiplier

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}