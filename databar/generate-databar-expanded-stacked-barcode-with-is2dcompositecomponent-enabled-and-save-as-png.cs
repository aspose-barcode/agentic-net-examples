// Title: Generate DataBar Expanded Stacked barcode with 2D composite component
// Description: Demonstrates creating a DataBar Expanded Stacked barcode, enabling the 2‑D composite component, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure DataBar symbologies using the BarcodeGenerator class. Typical use cases include retail product encoding and GS1‑128 composite barcodes where a 2‑D component is required. Developers often need to set X‑dimension, enable composite components, and export the result to common image formats.
// Prompt: Generate a DataBar Expanded Stacked barcode with Is2DCompositeComponent enabled and save as PNG.
// Tags: databar, expandedstacked, 2dcomposite, png, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of a DataBar Expanded Stacked barcode with a 2‑D composite component and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output directory, configures the barcode generator, and writes the image to disk.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Create a unique temporary folder for output
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Build full path for the PNG file
        string outputPath = Path.Combine(outputDir, "DatabarExpandedStacked.png");

        // Initialize generator with DataBar Expanded Stacked symbology and sample data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DatabarExpandedStacked, "(01)12345678901231"))
        {
            // Set X dimension (pixel size) for barcode modules
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Enable 2‑D composite component for the DataBar barcode
            generator.Parameters.Barcode.DataBar.Is2DCompositeComponent = true;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}