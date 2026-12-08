// Title: Set Barcode Image Resolution to 300 DPI for Print Quality
// Description: Demonstrates how to configure the Aspose.BarCode generator to produce a 300 DPI PNG barcode, suitable for high‑resolution printing.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to adjust image properties such as resolution using the BarcodeGenerator class. Developers often need to create barcodes for printed materials (labels, invoices, tickets) where print clarity is critical. The snippet shows typical usage of EncodeTypes, generator.Parameters, and saving the result in a common image format, a pattern repeated across many barcode generation tutorials.
// Prompt: Provide sample code demonstrating how to set barcode image resolution to 300 DPI for print quality.
// Tags: code128, resolution, png, barcodegenerator, aspose.barcode, imageoutput, printing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Sample program that generates a Code128 barcode image with a resolution of 300 DPI.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a temporary folder, generates the barcode,
    /// saves it as a PNG file with 300 DPI resolution, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory for the generated barcode image.
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        // Ensure the directory exists.
        Directory.CreateDirectory(outputDir);
        // Build the full file path for the PNG image.
        string outputPath = Path.Combine(outputDir, "Barcode300DPI.png");

        // Initialize the barcode generator with Code128 symbology and sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set the image resolution to 300 DPI for high‑quality printing.
            generator.Parameters.Resolution = 300f;
            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode image saved to: {outputPath}");
    }
}