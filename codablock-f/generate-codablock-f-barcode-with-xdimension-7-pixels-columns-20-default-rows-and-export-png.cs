// Title: Generate Codablock‑F barcode with custom dimensions and save as PNG
// Description: Demonstrates creating a Codablock‑F barcode, setting XDimension to 7 pixels and configuring 20 columns, then exporting the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with Codablock‑F symbology. It shows configuring barcode parameters such as XDimension, columns, and rows, and saving the result in a common image format. Developers working with 2‑D barcodes can reference this pattern for custom sizing and file output.
// Prompt: Generate a Codablock‑F barcode with XDimension 7 pixels, Columns 20, default rows, and export PNG.
// Tags: codablock-f, barcode generation, xdimension, columns, png, aspose.barcode, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Codablock‑F barcode with custom dimensions and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures parameters, and writes the PNG file to a temporary location.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the system temporary folder
        string outputPath = Path.Combine(Path.GetTempPath(), "CodablockF.png");

        // Initialize the barcode generator with Codablock‑F symbology and sample text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.CodablockF, "Sample text for Codablock-F barcode"))
        {
            // Set the X dimension (module width) to 7 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 7f;

            // Configure the number of columns; rows set to 0 to use the default automatic calculation
            generator.Parameters.Barcode.Codablock.Columns = 20;
            generator.Parameters.Barcode.Codablock.Rows = 0;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Codablock-F barcode saved to: {outputPath}");
    }
}