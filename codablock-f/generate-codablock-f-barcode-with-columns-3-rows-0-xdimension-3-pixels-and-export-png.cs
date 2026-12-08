// Title: Generate Codablock‑F Barcode and Save as PNG
// Description: Demonstrates creating a Codablock‑F barcode with specific column, row, and X‑dimension settings, then exporting it to a PNG image file.
// Category-Description: Shows how to use Aspose.BarCode to generate 2‑D barcodes. Covers BarcodeGenerator, EncodeTypes, and barcode parameters such as Codablock columns, rows, and XDimension. Useful for developers needing to create custom Codablock‑F barcodes for labeling, packaging, or data encoding, and to save them in common image formats.
// Prompt: Generate a Codablock‑F barcode with Columns 3, Rows 0, XDimension 3 pixels, and export PNG.
// Tags: codablock-f, barcode, generation, png, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Codablock‑F barcode with custom dimensions
/// and saves it as a PNG image using the Aspose.BarCode library.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Generates the barcode, applies required parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define barcode layout parameters
        const int columns = 3;               // Number of columns (must be between 4 and 62)
        const int rows = 0;                  // Number of rows (0 lets the library calculate automatically)
        const float xDimensionPixels = 3f;   // Width of a single module in pixels

        // Validate column count to avoid runtime errors
        if (columns < 4 || columns > 62)
        {
            Console.WriteLine($"Error: Columns value {columns} is out of the allowed range (4-62).");
            return;
        }

        // Build the full output file path in the current working directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "CodablockF.png");

        // Create a barcode generator for Codablock‑F symbology with sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.CodablockF, "Aspose.BarCode"))
        {
            // Set the X‑dimension (module size) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = xDimensionPixels;

            // Configure Codablock‑F specific parameters
            generator.Parameters.Barcode.Codablock.Columns = columns;
            generator.Parameters.Barcode.Codablock.Rows = rows;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved
        Console.WriteLine($"Codablock‑F barcode saved to: {outputPath}");
    }
}