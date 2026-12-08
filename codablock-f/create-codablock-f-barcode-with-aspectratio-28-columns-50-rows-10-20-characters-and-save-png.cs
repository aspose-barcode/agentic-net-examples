// Title: Create Codablock‑F barcode with custom dimensions and save as PNG
// Description: Demonstrates generating a Codablock‑F barcode with a specific aspect ratio, column and row count, and a 20‑character payload, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure Codablock‑F parameters such as AspectRatio, Columns, and Rows using the BarcodeGenerator class. Typical use cases include creating high‑density 2‑D barcodes for packaging, inventory, or document tracking where precise layout control is required. Developers often need to adjust these settings to meet scanner specifications or space constraints.
// Prompt: Create a Codablock‑F barcode with AspectRatio 28, Columns 50, Rows 10, 20 characters, and save PNG.
// Tags: codablock-f, barcode generation, aspectratio, columns, rows, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a Codablock‑F barcode with custom layout settings and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the data to encode (exactly 20 characters as required).
        string codeText = "12345678901234567890";

        // Prepare the output directory and file path.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "CodablockF.png");

        // Initialize the barcode generator for Codablock‑F with the specified text.
        using (var generator = new BarcodeGenerator(EncodeTypes.CodablockF, codeText))
        {
            // Set the module size (pixel dimension) for the barcode.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Configure Codablock‑F specific parameters.
            generator.Parameters.Barcode.Codablock.AspectRatio = 28; // Desired aspect ratio.
            generator.Parameters.Barcode.Codablock.Columns = 50;    // Number of columns.
            generator.Parameters.Barcode.Codablock.Rows = 10;       // Number of rows.

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Codablock‑F barcode saved to: {outputPath}");
    }
}