// Title: Generate PNG barcode with XDimension in inches and custom DPI
// Description: Demonstrates creating a Code128 barcode, setting its XDimension to 2 inches, configuring a 96 dpi resolution, and saving the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce barcodes with precise physical dimensions and resolution. Typical use cases include printing barcodes on high‑resolution media, ensuring consistent sizing across devices, and customizing output formats. Developers often need to control XDimension units and DPI to meet printing standards and integration requirements.
// Prompt: Generate a PNG barcode using its XDimension Unit with Inches set to 2 at 96 dpi.
// Tags: barcode, code128, xdimension, inches, dpi, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a Code128 barcode, configures its physical size and resolution,
/// and saves it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize the barcode generator with Code128 symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set the XDimension (module width) to 2 inches.
            generator.Parameters.Barcode.XDimension.Inches = 2f;

            // Configure the image resolution to 96 dots per inch.
            generator.Parameters.Resolution = 96f;

            // Save the generated barcode as a PNG file at the specified location.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}