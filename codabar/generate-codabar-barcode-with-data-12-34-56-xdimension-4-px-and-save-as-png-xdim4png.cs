// Title: Generate Codabar barcode with custom XDimension
// Description: Demonstrates creating a Codabar barcode with data "12$34$56", setting the X‑dimension to 4 px, and saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as XDimension using the BarcodeGenerator class. Typical use cases include generating machine‑readable labels for inventory, shipping, or point‑of‑sale systems where Codabar symbology is required. Developers often need to adjust module size to meet printer or scanner specifications, and this snippet shows the essential steps.
// Prompt: Generate a Codabar barcode with data '12$34$56', XDimension 4 px, and save as PNG 'xdim4.png'.
// Tags: codabar, barcode generation, xdimension, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Codabar barcode with a custom XDimension and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures XDimension, saves the image, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        string outputPath = "xdim4.png";

        // Initialize the generator with Codabar symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, "12$34$56"))
        {
            // Set the XDimension (module width) to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Write the full path of the saved barcode image to the console.
        Console.WriteLine($"Barcode saved to {Path.GetFullPath(outputPath)}");
    }
}