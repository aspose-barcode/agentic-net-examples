// Title: Rotate DataBar barcode 90 degrees and export as PNG
// Description: Demonstrates rotating a DataBar Omni‑Directional barcode 90° before saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to configure barcode parameters such as symbology, dimensions, and rotation, and then export the result to an image file. Developers working with barcode creation often need to adjust orientation for layout constraints, integrate barcodes into PDFs or UI components, and output common image formats like PNG. The key API classes used are BarcodeGenerator, EncodeTypes, and BarCodeImageFormat.
// Prompt: Implement feature rotating generated DataBar barcodes 90 degrees before exporting PNG.
// Tags: databar, rotation, png, aspose.barcode, generation, barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a DataBar Omni‑Directional barcode, rotates it 90 degrees, and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates an output directory, configures the barcode generator,
    /// applies a 90‑degree rotation, and writes the image to disk.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Build a unique temporary folder to store the generated image.
        string outputDir = Path.Combine(Path.GetTempPath(), "DataBarRotated_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define the full path for the PNG output file.
        string outputPath = Path.Combine(outputDir, "DatabarRotated90.png");

        // Initialize the barcode generator with DataBar Omni‑Directional symbology and sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.DatabarOmniDirectional, "(01)12345678901231"))
        {
            // Set the X‑dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Rotate the barcode image by 90 degrees clockwise.
            generator.Parameters.RotationAngle = 90f;

            // Save the rotated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"Rotated DataBar barcode saved to: {outputPath}");
    }
}