// Title: Generate Codablock‑F Barcode and Save as PNG
// Description: This example creates a Codablock‑F barcode with custom aspect ratio, columns, and rows, then saves it as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for the Codablock‑F symbology. It covers configuring barcode parameters such as aspect ratio, column and row count, and exporting the result to a PNG file using the BarcodeGenerator class. Useful for developers needing to produce high‑density 2‑D barcodes for packaging, inventory, or document automation.
// Prompt: Generate a Codablock‑F barcode with AspectRatio 12, Columns 5, Rows 5, and export PNG.
// Tags: codablock-f, barcode generation, png export, aspose.barcode, aspectratio, columns, rows

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Codablock‑F barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, configures its parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CodablockF.png");

        // Initialize the barcode generator with Codablock‑F symbology and sample text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.CodablockF, "Sample Text"))
        {
            // Set the X dimension (module width) in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Configure Codablock‑F specific settings.
            generator.Parameters.Barcode.Codablock.AspectRatio = 12; // Desired aspect ratio.
            generator.Parameters.Barcode.Codablock.Columns = 5;      // Number of columns.
            generator.Parameters.Barcode.Codablock.Rows = 5;         // Number of rows.

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}