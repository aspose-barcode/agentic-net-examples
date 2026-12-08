// Title: Generate Compact Mailmark Barcode with Reduced Module Size
// Description: Demonstrates how to create a Mailmark barcode with a smaller module size and reduced bar height, making it suitable for compact labels or small packaging.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes.Mailmark, and related parameter settings. Developers often need to adjust barcode dimensions for space‑constrained applications such as label printing, and this snippet illustrates typical API calls for customizing X‑dimension and bar height while saving the result as an image.
// Prompt: Adjust barcode module size to produce a compact Mailmark barcode suitable for small labels.
// Tags: mailmark, barcode, module size, compact, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a compact Mailmark barcode by reducing its module size and bar height,
/// then saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates an output folder, configures the barcode,
    /// and writes the generated image to disk.
    /// </summary>
    static void Main()
    {
        // Create a temporary output directory to store the generated image.
        string outputDir = Path.Combine(Path.GetTempPath(), "MailmarkSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define a valid C‑type Mailmark code (22 characters).
        string mailmarkCode = "21B2254800659JW5O9QA6Y";

        // Build the full file path for the PNG output.
        string outputPath = Path.Combine(outputDir, "MailmarkCompact.png");

        // Initialize the barcode generator for Mailmark symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.Mailmark, mailmarkCode))
        {
            // Set a smaller X‑dimension (module width) to make the barcode more compact.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Reduce the bar height to keep the overall label size small.
            generator.Parameters.Barcode.BarHeight.Pixels = 30f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the generated barcode image.
        Console.WriteLine("Mailmark barcode generated at:");
        Console.WriteLine(outputPath);
    }
}