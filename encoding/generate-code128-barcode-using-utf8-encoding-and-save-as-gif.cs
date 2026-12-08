// Title: Generate Code128 Barcode with UTF-8 Text and Save as GIF
// Description: This example creates a Code128 barcode containing Unicode characters using UTF-8 encoding and saves it as a GIF image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class with EncodeTypes.Code128. Typical scenarios include creating barcodes for product labeling, inventory tracking, and document automation where Unicode text must be encoded. Developers often need to specify text encoding, choose an image format, and persist the barcode to a file.
// Prompt: Generate a Code128 barcode using UTF-8 encoding and save as GIF.
// Tags: code128, barcode, generation, utf-8, gif, aspose.barcode

using System;
using System.Text;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with UTF-8 encoded text and saves it as a GIF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the full path for the output GIF file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.gif");

        // Create a BarcodeGenerator for the Code128 symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128))
        {
            // Set the barcode text, using UTF-8 encoding to support Unicode characters.
            generator.SetCodeText("Hello 世界", Encoding.UTF8);

            // Save the generated barcode image as a GIF file.
            generator.Save(outputPath, BarCodeImageFormat.Gif);
        }

        // Output the location of the saved barcode to the console.
        Console.WriteLine($"Code128 barcode saved to: {outputPath}");
    }
}