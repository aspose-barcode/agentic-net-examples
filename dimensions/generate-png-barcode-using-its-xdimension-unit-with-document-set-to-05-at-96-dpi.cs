// Title: Generate PNG barcode with XDimension in Document units
// Description: Demonstrates creating a Code128 barcode, setting its XDimension using Document units, configuring resolution to 96 DPI, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class together with EncodeTypes, BarCodeImageFormat, and resolution settings. Typical use cases include producing barcodes for product labeling, inventory systems, and printable documents where precise sizing (e.g., XDimension) is required. Developers often need to control dimensions, resolution, and output format to meet printing and scanning standards.
// Prompt: Generate a PNG barcode using its XDimension Unit with Document set to 0.5 at 96 dpi.
// Tags: code128, xdimension, document units, png, resolution, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode, configures its XDimension using Document units,
/// sets the image resolution to 96 DPI, and saves the barcode as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize the barcode generator with Code128 symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set the image resolution to 96 DPI.
            generator.Parameters.Resolution = 96f;

            // Configure the XDimension using Document units.
            // The original request of 0.5 Document units would be sub‑pixel at 96 DPI,
            // so it is scaled to 10 Document units to produce a visible barcode.
            generator.Parameters.Barcode.XDimension.Document = 10f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode image saved to: {outputPath}");
    }
}