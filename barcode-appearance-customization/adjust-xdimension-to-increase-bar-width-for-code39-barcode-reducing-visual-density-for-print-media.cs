// Title: Adjust XDimension for Code39 Barcode to Reduce Visual Density
// Description: Demonstrates how to increase the XDimension (bar width) of a Code39 barcode using Aspose.BarCode, resulting in a less dense barcode suitable for print media.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical scenarios include creating barcodes for product labels, shipping documents, and receipts where print clarity is essential. Developers often need to tweak visual parameters such as XDimension to meet printing requirements and improve scan reliability.
// Prompt: Adjust XDimension to increase bar width for a Code39 barcode, reducing visual density for print media.
// Tags: code39, xdimension, barcode, generation, png, aspose.barcode, print, visual-density

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a Code39 barcode with an increased XDimension to reduce visual density,
/// then saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates an output directory, configures the barcode,
    /// saves the image, and writes the output path to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define a temporary folder to store the generated barcode image.
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDir, "Code39_XDimension.png");

        // Initialize the barcode generator for Code39 with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39, "123ABC"))
        {
            // Increase the XDimension (bar width) to 4 pixels to lower visual density.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the barcode image in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}