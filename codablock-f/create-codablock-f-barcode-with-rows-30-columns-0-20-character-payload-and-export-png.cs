// Title: Generate Codablock‑F Barcode and Save as PNG
// Description: This example creates a Codablock‑F barcode with a 20‑character payload, configures rows and columns, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class with EncodeTypes.CodablockF. Typical scenarios include creating high‑density 2‑D barcodes for packaging, inventory, or document tracking. Developers often need to adjust dimensions, rows, columns, and export formats such as PNG, JPEG, or PDF.
// Prompt: Create a Codablock‑F barcode with Rows 30, Columns 0, 20‑character payload, and export PNG.
// Tags: codablock-f, barcode-generation, png, aspose.barcode, aspose.barcode.generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Codablock‑F barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode, configures its parameters, and writes the output file.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting PNG file
        string outputPath = Path.Combine(outputDir, "CodablockF.png");

        // 20‑character payload for the barcode
        string codeText = "12345678901234567890";

        // Initialize the barcode generator with Codablock‑F symbology and the payload
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.CodablockF, codeText))
        {
            // Set the number of rows to 30; columns set to 0 lets the generator calculate automatically
            generator.Parameters.Barcode.Codablock.Rows = 30;
            generator.Parameters.Barcode.Codablock.Columns = 0;

            // Define the X‑dimension (module size) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Codablock-F barcode saved to: {outputPath}");
    }
}