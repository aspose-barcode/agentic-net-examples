// Title: High‑Density DataMatrix Barcode Generation
// Description: Demonstrates creating a DataMatrix barcode with reduced XDimension and enabled BarWidthReduction to increase barcode density and readability.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DataMatrix symbology. It showcases how to adjust low‑level barcode parameters such as XDimension and BarWidthReduction using the BarcodeGenerator and its Parameters API. Developers often need to fine‑tune these settings to produce compact, high‑resolution barcodes for limited‑space applications like packaging or labeling.
// Prompt: Produce a high‑density DataMatrix barcode by reducing XDimension and enabling BarWidthReduction for optimal readability.
// Tags: datamatrix, highdensity, xdimension, barwidthreduction, barcodegeneration, aspnet, aspnetcore, aspose.barcode, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a high‑density DataMatrix barcode using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates and saves the barcode image.
    /// </summary>
    static void Main(string[] args)
    {
        // Define output directory in the system temporary folder
        string outputDir = Path.Combine(Path.GetTempPath(), "DataMatrixDemo");
        // Ensure the directory exists
        Directory.CreateDirectory(outputDir);
        // Set the full path for the output PNG file
        string outputPath = Path.Combine(outputDir, "DataMatrixHighDensity.png");

        // Initialize the barcode generator with DataMatrix symbology and sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "HighDensitySample"))
        {
            // Reduce the module size (XDimension) to increase barcode density
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            // Apply bar width reduction to further compact the barcode
            generator.Parameters.Barcode.BarWidthReduction.Pixels = 4f;
            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}