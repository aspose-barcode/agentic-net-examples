// Title: Generate DotCode barcode with rectangular layout of 20 columns
// Description: Demonstrates how to configure a DotCode barcode to use a rectangular layout with 20 columns, increasing its data capacity, and saves the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to customize barcode parameters such as layout and size. It uses the BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to create and export barcodes. Developers often need to adjust symbology settings to meet specific data density or printing requirements, and this snippet illustrates a common pattern for doing so with DotCode.
// Prompt: Configure DotCode to use rectangular layout with 20 columns for increased data capacity.
// Tags: dotcode, barcode, generation, rectangular-layout, columns, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates configuring a DotCode barcode with a rectangular layout of 20 columns and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a DotCode barcode, sets the column count, and writes the image to disk.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define a temporary output directory and ensure it exists.
        string outputDir = Path.Combine(Path.GetTempPath(), "DotCodeExample");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDir, "DotCode20Columns.png");

        // Create a BarcodeGenerator for DotCode with sample data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "SampleData for DotCode"))
        {
            // Set the rectangular layout to use 20 columns, increasing data capacity.
            generator.Parameters.Barcode.DotCode.Columns = 20;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}