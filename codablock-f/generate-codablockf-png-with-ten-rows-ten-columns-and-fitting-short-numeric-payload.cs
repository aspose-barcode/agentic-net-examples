// Title: Generate Codablock-F PNG with 10x10 matrix
// Description: Demonstrates creating a Codablock-F barcode image with ten rows and ten columns using a short numeric payload, and saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure Codablock-F parameters such as rows, columns, and X‑dimension. It shows the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce a bitmap image. Developers working with 2‑D barcodes often need to customize matrix size and payload for packaging, inventory, or tracking solutions.
// Prompt: Generate a Codablock-F PNG with ten rows, ten columns and a fitting short numeric payload.
// Tags: codablock-f, barcode generation, png, aspnet, aspose.barcode, 2d barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Codablock-F barcode image with a 10x10 matrix and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures dimensions, and writes the image to a temporary folder.
    /// </summary>
    static void Main()
    {
        // Determine a unique temporary output directory
        string outputDir = Path.Combine(Path.GetTempPath(), "CodablockF_" + Guid.NewGuid().ToString("N"));
        // Ensure the directory exists
        Directory.CreateDirectory(outputDir);
        // Build the full path for the output PNG file
        string outPath = Path.Combine(outputDir, "CodablockF_10x10.png");

        // Initialize the barcode generator with Codablock-F type and a short numeric payload
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.CodablockF, "1234567890"))
        {
            // Set the module (X) dimension in pixels
            gen.Parameters.Barcode.XDimension.Pixels = 2;
            // Configure the matrix size: 10 columns and 10 rows
            gen.Parameters.Barcode.Codablock.Columns = 10;
            gen.Parameters.Barcode.Codablock.Rows = 10;
            // Save the generated barcode as a PNG image
            gen.Save(outPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine("Codablock-F barcode saved to: " + outPath);
    }
}