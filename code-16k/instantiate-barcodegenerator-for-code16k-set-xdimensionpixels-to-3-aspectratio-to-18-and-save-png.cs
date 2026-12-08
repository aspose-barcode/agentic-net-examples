// Title: Generate Code16K Barcode with Custom XDimension and Aspect Ratio
// Description: Demonstrates how to create a Code16K barcode, adjust its X-dimension and aspect ratio, and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and related parameter classes. Typical use cases include creating high‑density linear barcodes for packaging, inventory, or document automation where precise sizing is required. Developers often need to customize X‑dimension and aspect ratio to meet scanner specifications or visual design constraints.
// Prompt: Instantiate BarcodeGenerator for Code16K, set XDimension.Pixels to 3, AspectRatio to 18, and save PNG.
// Tags: code16k, barcode, generation, png, aspose.barcode, xdimension, aspectratio

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code16K barcode with custom dimensions and saves it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, configures parameters, and writes the image file.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code16K.png");

        // Create a BarcodeGenerator for the Code16K symbology with sample data.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.Code16K, "Sample"))
        {
            // Set the X-dimension (module width) to 3 pixels.
            gen.Parameters.Barcode.XDimension.Pixels = 3f;

            // Adjust the aspect ratio specific to Code16K to 18.
            gen.Parameters.Barcode.Code16K.AspectRatio = 18f;

            // Save the generated barcode as a PNG image.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}