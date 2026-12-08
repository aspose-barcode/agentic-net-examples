// Title: Export Code128 barcode as PNG with custom XDimension and padding
// Description: Demonstrates how to generate a Code128 barcode, set the X‑dimension to 5 pixels, adjust left and right padding to 7 pixels each, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to create barcodes. Typical scenarios include creating printable labels, inventory tags, or QR codes where precise sizing and padding are required. Developers often need to control visual parameters such as XDimension and padding to meet branding or scanning requirements.
// Prompt: Set XDimension 5 pixels, Padding.Left 7 pixels, Padding.Right 7 pixels, and export PNG barcode.
// Tags: code128, barcode generation, png, xdimension, padding, aspose.barcode

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a Code128 barcode with custom dimensions and padding, then saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures visual parameters, and writes the image to disk.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output file path for the generated PNG image.
        string outputPath = "barcode.png";

        // Initialize the BarcodeGenerator with Code128 symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set the X‑dimension (module width) to 5 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            // Adjust left and right padding to 7 pixels each.
            generator.Parameters.Barcode.Padding.Left.Pixels = 7f;
            generator.Parameters.Barcode.Padding.Right.Pixels = 7f;

            // Save the configured barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}