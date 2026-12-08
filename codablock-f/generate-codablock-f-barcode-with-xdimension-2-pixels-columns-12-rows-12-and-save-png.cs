// Title: Generate Codablock‑F barcode with custom dimensions and save as PNG
// Description: Demonstrates creating a Codablock‑F barcode, setting XDimension, columns, and rows, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as XDimension, columns, and rows for matrix symbologies like Codablock‑F. It uses the BarcodeGenerator class and its Parameters property to customize the barcode before saving. Developers often need to generate high‑density barcodes for packaging, inventory, or document tracking, and this snippet shows the typical workflow for creating and exporting such barcodes.
// Prompt: Generate a Codablock‑F barcode with XDimension 2 pixels, Columns 12, Rows 12, and save PNG.
// Tags: codablock-f, barcode generation, xdimension, columns, rows, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Codablock‑F barcode with specific dimensions and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, configures its parameters, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CodablockF.png");

        // Initialize the barcode generator with Codablock‑F symbology and sample data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.CodablockF, "Aspose.Barcode"))
        {
            // Set the X dimension (module width) to 2 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Configure matrix size: 12 columns and 12 rows
            generator.Parameters.Barcode.Codablock.Columns = 12;
            generator.Parameters.Barcode.Codablock.Rows = 12;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Codablock-F barcode saved to: {outputPath}");
    }
}