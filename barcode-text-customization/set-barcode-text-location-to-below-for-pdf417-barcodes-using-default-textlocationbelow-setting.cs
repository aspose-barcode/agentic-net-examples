// Title: Set PDF417 barcode text location below
// Description: Demonstrates generating a PDF417 barcode with the human‑readable text positioned below the symbol using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure symbology‑specific settings (such as rows and X‑dimension) and control the placement of the code text. It showcases the use of BarcodeGenerator, EncodeTypes, and CodeLocation classes, which are commonly employed by developers to create customized barcodes for printing, labeling, or digital imaging scenarios.
// Prompt: Set barcode text location to below for PDF417 barcodes, using the default TextLocation.Below setting.
// Tags: pdf417, textlocation, below, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a PDF417 barcode image with the code text displayed below the barcode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a PDF417 barcode, configures its appearance,
    /// sets the text location to below (default), and saves the result as a PNG file.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Pdf417_Below.png");

        // Initialize the barcode generator for PDF417 symbology with sample text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "SampleCodeText"))
        {
            // Optional: configure PDF417‑specific parameters.
            generator.Parameters.Barcode.Pdf417.Rows = 12;          // Set the number of rows in the symbol.
            generator.Parameters.Barcode.XDimension.Pixels = 2;   // Define the module (pixel) size.

            // Set the human‑readable text location to appear below the barcode.
            // This is the default setting, but it is shown explicitly for clarity.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}