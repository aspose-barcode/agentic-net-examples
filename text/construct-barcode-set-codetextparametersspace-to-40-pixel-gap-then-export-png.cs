// Title: Generate a PDF417 barcode with custom code text spacing and save as PNG
// Description: Demonstrates creating a PDF417 barcode, adjusting the space between the barcode and its human‑readable text, and exporting the result to a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as X‑Dimension and CodeTextParameters. Typical use cases include customizing barcode appearance for printing or digital display. Developers often need to modify spacing, location, and image format using the BarcodeGenerator and related parameter classes.
// Prompt: Construct a barcode, set CodeTextParameters.Space to a 40‑pixel gap, then export PNG.
// Tags: pdf417, barcode generation, code text spacing, png export, aspose.barcode, x-dimension

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a PDF417 barcode with custom code text spacing and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize the barcode generator with PDF417 symbology and sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "SampleText"))
        {
            // Set the X‑Dimension (module width) to 2 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Position the human‑readable text below the barcode
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Set a 40‑pixel gap between the barcode and the text
            generator.Parameters.Barcode.CodeTextParameters.Space.Pixels = 40;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}