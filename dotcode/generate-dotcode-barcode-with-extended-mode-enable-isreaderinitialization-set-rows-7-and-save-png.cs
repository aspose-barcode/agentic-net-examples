// Title: Generate DotCode barcode with extended mode, 7 rows, and PNG output
// Description: This example creates a DotCode barcode using the Extended encoding mode, enables reader initialization, sets the number of rows to 7, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for DotCode symbology. It showcases the use of BarcodeGenerator, EncodeTypes, and DotCode-specific parameters such as EncodeMode, IsReaderInitialization, and Rows. Typical scenarios include creating high‑density 2‑D barcodes for inventory, tracking, or authentication purposes where custom layout and reader‑friendly settings are required.
// Prompt: Generate a DotCode barcode with Extended mode, enable IsReaderInitialization, set rows 7, and save PNG.
// Tags: dotcode, barcode, generation, png, extended-mode, rows, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DotCode barcode with specific settings and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates and configures a BarcodeGenerator, then saves the barcode image.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeExtendedRows7.png");

        // Initialize the barcode generator for DotCode symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "Sample"))
        {
            // Set the encoding mode to Extended for higher data capacity.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Extended;

            // Enable reader initialization to allow the barcode to be read by standard DotCode readers.
            generator.Parameters.Barcode.DotCode.IsReaderInitialization = true;

            // Specify the number of rows in the DotCode matrix (7 rows).
            generator.Parameters.Barcode.DotCode.Rows = 7;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}