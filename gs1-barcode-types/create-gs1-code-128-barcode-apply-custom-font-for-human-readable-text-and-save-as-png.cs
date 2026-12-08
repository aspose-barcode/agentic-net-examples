// Title: Create GS1 Code 128 barcode with custom font and PNG output
// Description: Demonstrates generating a GS1 Code 128 barcode, applying a Helvetica font to the human‑readable text, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as X‑dimension, code‑text font, and text location using the BarcodeGenerator class. Typical use cases include creating product identification barcodes for packaging or inventory systems where GS1 standards are required. Developers often need to customize the appearance of the human‑readable text and export the barcode to common image formats.
// Prompt: Create a GS1 Code 128 barcode, apply a custom font for human‑readable text, and save as PNG.
// Tags: gs1code128, barcode generation, custom font, png, aspose.barcode, code text formatting

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Provides an entry point that generates a GS1 Code 128 barcode with a custom font and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Generates the barcode, configures visual parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1Code128.png");

        // GS1 Code 128 data: Application Identifier (01) for GTIN and (21) for serial number.
        string codeText = "(01)12345678901231(21)ASPOSE";

        // Initialize the barcode generator with GS1 Code 128 symbology and the specified data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1Code128, codeText))
        {
            // Set the X-dimension (module width) to 2 pixels for better resolution.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Configure the human‑readable text font to Helvetica, size 12 points.
            generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = "Helvetica";
            generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 12f;

            // Position the human‑readable text below the barcode.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}