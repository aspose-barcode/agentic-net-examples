// Title: Generate Codablock‑F barcode with custom matrix size
// Description: Demonstrates creating a Codablock‑F barcode with a 10×10 matrix and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure matrix dimensions for two‑dimensional symbologies using the BarcodeGenerator class. Typical use cases include generating high‑density data matrices for packaging, inventory, or document tracking. Developers often need to set X‑dimension and matrix size properties before saving the barcode in common image formats.
// Prompt: Generate a Codablock‑F barcode with Columns 10, Rows 10, and save the PNG image.
// Tags: codablock-f, barcode generation, png output, aspose.barcode, two-dimensional symbology

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Codablock‑F barcode with a 10×10 matrix and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output directory, configures the barcode generator, and saves the image.
    /// </summary>
    static void Main()
    {
        // Determine a temporary folder for output and ensure it exists
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodes");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting PNG file
        string outPath = Path.Combine(outputDir, "CodablockF.png");

        // Initialize the barcode generator for Codablock‑F with sample data
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.CodablockF, "SampleData"))
        {
            // Set the module size (X‑dimension) in pixels
            gen.Parameters.Barcode.XDimension.Pixels = 2;

            // Configure matrix dimensions: 10 columns and 10 rows
            gen.Parameters.Barcode.Codablock.Columns = 10;
            gen.Parameters.Barcode.Codablock.Rows = 10;

            // Save the generated barcode as a PNG image
            gen.Save(outPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Codablock‑F barcode saved to: {outPath}");
    }
}