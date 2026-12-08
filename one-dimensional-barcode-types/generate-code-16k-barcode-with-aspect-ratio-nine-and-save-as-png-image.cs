// Title: Generate Code 16K barcode with aspect ratio 9 and save as PNG
// Description: Demonstrates creating a Code 16K barcode, setting its aspect ratio to nine, and saving the result as a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure symbology‑specific parameters such as aspect ratio for Code 16K barcodes. It uses the BarcodeGenerator class together with EncodeTypes and BarCodeImageFormat to produce raster images. Developers often need to customize barcode dimensions for printing or scanning requirements, and this snippet shows the typical steps for setting up and exporting a barcode.
// Prompt: Generate a Code 16K barcode with aspect ratio nine and save as PNG image.
// Tags: code16k, aspectratio, png, barcode generation, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code 16K barcode with a custom aspect ratio and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its parameters, saves it, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code16KAspectRatio9.png");

        // Initialize the barcode generator with Code16K symbology and the sample data.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.Code16K, "SampleCode"))
        {
            // Set the X-dimension (module width) to 2 pixels.
            gen.Parameters.Barcode.XDimension.Pixels = 2;

            // Configure the Code16K-specific aspect ratio to 9.
            gen.Parameters.Barcode.Code16K.AspectRatio = 9f;

            // Save the generated barcode as a PNG image to the specified path.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}