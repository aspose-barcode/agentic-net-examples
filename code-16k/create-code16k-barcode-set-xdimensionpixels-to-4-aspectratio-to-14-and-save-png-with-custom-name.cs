// Title: Generate a Code16K barcode with custom dimensions and save as PNG
// Description: Demonstrates creating a Code16K barcode, adjusting its X-dimension and aspect ratio, and saving the image to a custom file name.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to configure barcode parameters such as XDimension and aspect ratio using the BarcodeGenerator class. Typical use cases include generating high‑density barcodes for inventory or shipping labels where precise sizing is required. Developers often need to customize dimensions and export formats, making this pattern a common reference for barcode creation tasks.
// Prompt: Create a Code16K barcode, set XDimension.Pixels to 4, AspectRatio to 14, and save PNG with a custom name.
// Tags: code16k, barcode generation, xdimension, aspectratio, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a Code16K barcode with custom X-dimension and aspect ratio, then saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the output file path in the current directory with a custom file name.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MyCode16K.png");

        // Initialize the barcode generator for Code16K symbology with sample text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code16K, "SampleText"))
        {
            // Set the X-dimension (module width) to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Adjust the aspect ratio specific to Code16K to 14.
            generator.Parameters.Barcode.Code16K.AspectRatio = 14f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}