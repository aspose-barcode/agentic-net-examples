// Title: PDF417 barcode generation with Auto encode mode and custom columns saved as PNG
// Description: Demonstrates how to generate a PDF417 barcode, set the encode mode to Auto, configure the number of columns, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of the BarcodeGenerator class with PDF417 symbology. It shows how to adjust PDF417-specific parameters such as EncodeMode and Columns, which are common tasks when customizing 2‑D barcodes for scanning reliability and layout requirements. Developers working with barcode creation, especially PDF417, can refer to this pattern for configuring encoding options and exporting images in various formats.
// Prompt: Set PDF417 EncodeMode to Auto, set columns to 4, and save as PNG.
// Tags: pdf417, encode mode, columns, png, barcode generation, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates PDF417 barcode generation with Auto encode mode, custom column count, and PNG output.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine a temporary file path for the PNG image
        string outputPath = Path.Combine(Path.GetTempPath(), "Pdf417Auto.png");
        // Text to encode in the PDF417 barcode
        string codeText = "Sample PDF417 Text";

        // Initialize the barcode generator with PDF417 symbology and the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, codeText))
        {
            // Configure PDF417-specific settings
            // Set the encoding mode to Auto so the library chooses the optimal mode
            generator.Parameters.Barcode.Pdf417.EncodeMode = Pdf417EncodeMode.Auto;
            // Define the number of columns in the barcode matrix
            generator.Parameters.Barcode.Pdf417.Columns = 4;

            // Render and save the barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}