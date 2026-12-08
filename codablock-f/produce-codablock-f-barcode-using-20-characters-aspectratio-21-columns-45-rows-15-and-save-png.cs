// Title: Generate Codablock‑F barcode and save as PNG
// Description: Demonstrates creating a Codablock‑F barcode with specific dimensions and saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure Codablock‑F parameters such as aspect ratio, columns, rows, and X‑dimension. It uses the BarcodeGenerator class and its Parameters property to customize the barcode before saving. Developers often need to generate high‑density 2‑D barcodes for packaging, inventory, or document tracking, and this snippet shows the typical steps for configuring and exporting the image.
// Prompt: Produce a Codablock‑F barcode using 20 characters, AspectRatio 21, Columns 45, Rows 15, and save PNG.
// Tags: codablock-f, barcode generation, png output, aspose.barcode, encode types, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Codablock‑F barcode with custom parameters and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its properties, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CodablockF.png");
        // 20-character string to be encoded in the barcode.
        string codeText = "12345678901234567890";

        try
        {
            // Initialize the barcode generator for Codablock‑F with the provided text.
            using (var generator = new BarcodeGenerator(EncodeTypes.CodablockF, codeText))
            {
                // Set the module (X‑dimension) size in pixels.
                generator.Parameters.Barcode.XDimension.Pixels = 2;

                // Configure Codablock‑F specific parameters.
                generator.Parameters.Barcode.Codablock.AspectRatio = 21; // Desired aspect ratio.
                generator.Parameters.Barcode.Codablock.Columns = 45;    // Number of columns.
                generator.Parameters.Barcode.Codablock.Rows = 15;       // Number of rows.

                // Save the generated barcode as a PNG image.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during generation or saving.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}