// Title: Generate PDF417 barcode with custom aspect ratio and columns, export as PNG
// Description: Demonstrates setting a PDF417 barcode's aspect ratio to 3.2, configuring two columns, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Pdf417. Developers commonly adjust PDF417 parameters such as columns, rows, and aspect ratio to meet layout requirements for documents, labels, or mobile scanning. The snippet shows typical API usage for configuring barcode properties and exporting images, useful for anyone integrating barcode creation into .NET applications.
// Prompt: Set PDF417 aspect ratio to 3.2, configure 2 columns, generate barcode, and export PNG file.
// Tags: pdf417, barcode, generation, aspect-ratio, columns, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a PDF417 barcode with a custom aspect ratio and column count, then saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "Pdf417AspectRatio3_2.png");
        // Text to encode in the barcode
        string codeText = "Aspose.BarCode.Sample";

        // Initialize the barcode generator for PDF417 symbology
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Pdf417, codeText))
        {
            // Optional: set module (X) dimension in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Configure the barcode to use 2 columns
            generator.Parameters.Barcode.Pdf417.Columns = 2;

            // Set the desired aspect ratio (width/height) to 3.2
            generator.Parameters.Barcode.Pdf417.AspectRatio = 3.2f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"PDF417 barcode saved to: {outputPath}");
    }
}