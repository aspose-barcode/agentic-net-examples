// Title: Create Codablock‑F barcode with custom rows, columns, aspect ratio and save as PNG
// Description: Demonstrates generating a Codablock‑F barcode with 22 rows, automatic column calculation, a specific aspect ratio, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure Codablock‑F parameters such as rows, columns, and aspect ratio using the BarcodeGenerator class. Typical use cases include creating high‑density 2‑D barcodes for packaging, inventory, or document tracking where precise layout control is required. Developers often need to adjust dimensions and save the barcode in common image formats like PNG.
// Prompt: Create a Codablock‑F barcode with Rows 22, Columns 0, 20 characters, AspectRatio 19, and save PNG.
// Tags: codablock-f, barcode generation, rows, columns, aspectratio, png, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a Codablock‑F barcode with specific layout settings and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path where the PNG image will be saved.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "CodablockF.png");

        // Initialize the barcode generator for Codablock‑F with the desired data string.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.CodablockF, "12345678901234567890"))
        {
            // Set the X-dimension (module width) in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Configure Codablock‑F specific parameters.
            generator.Parameters.Barcode.Codablock.Rows = 22;        // Number of rows.
            generator.Parameters.Barcode.Codablock.Columns = 0;    // Let the library calculate columns automatically.
            generator.Parameters.Barcode.Codablock.AspectRatio = 19; // Desired aspect ratio.

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}