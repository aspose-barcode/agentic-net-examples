// Title: Save Code128 barcode with custom XDimension to PNG
// Description: Demonstrates generating a Code128 barcode, setting its X-dimension to 3 pixels, and saving it as a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode appearance using the BarcodeGenerator class. It shows typical use cases such as customizing module size (XDimension) and exporting the result to common image formats. Developers working with barcode creation often need to adjust dimensions for scanning requirements and save the output for further processing.
// Prompt: Save the barcode with XDimension 3 pixels as "code128_x3.png" image.
// Tags: code128, xdimension, png, aspnet, aspose.barcode, barcode generation, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with a custom X-dimension and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, sets XDimension, saves the image, and writes the output path.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128_x3.png");

        // Initialize the barcode generator with Code128 symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set the X-dimension (module width) to 3 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}