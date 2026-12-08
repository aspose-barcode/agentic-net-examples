// Title: Create GS1 DataMatrix barcode and export high‑resolution TIFF
// Description: Demonstrates generating a GS1 DataMatrix barcode with a square shape and saving it as a 300 dpi TIFF image suitable for printing.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DataMatrix symbology. It shows how to configure barcode parameters such as resolution and version, and how to export the result to a high‑resolution TIFF file. Developers working with product labeling, inventory tracking, or any application requiring GS1‑compliant DataMatrix codes can use these APIs to produce print‑ready images.
// Prompt: Create a GS1 DataMatrix barcode, specify square shape, and export as high‑resolution TIFF for printing.
// Tags: gs1datamatrix, datamatrix, barcode generation, tiff, high resolution, aspnet, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a GS1 DataMatrix barcode and saving it as a high‑resolution TIFF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures resolution and version, and writes the image to a temporary folder.
    /// </summary>
    static void Main()
    {
        // Determine a temporary output directory for the generated image
        string outputDir = Path.Combine(Path.GetTempPath(), "GS1DataMatrixExample");

        // Ensure the output directory exists
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Build the full file path for the TIFF image
        string outputPath = Path.Combine(outputDir, "GS1DataMatrix.tiff");

        // Initialize the barcode generator with GS1 DataMatrix symbology and the required data
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1DataMatrix, "(01)12345678901231"))
        {
            // Set image resolution to 300 DPI for high‑quality printing
            generator.Parameters.Resolution = 300f;

            // Choose a square DataMatrix version (32x32 modules) to enforce a square shape
            generator.Parameters.Barcode.DataMatrix.Version = DataMatrixVersion.ECC200_32x32;

            // Save the generated barcode as a TIFF image
            generator.Save(outputPath, BarCodeImageFormat.Tiff);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"GS1 DataMatrix barcode saved to: {outputPath}");
    }
}