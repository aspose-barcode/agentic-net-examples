// Title: Generate Code39Extended Barcode and Save as PNG
// Description: Demonstrates creating a Code39Extended (Full ASCII) barcode with specific characters and saving it as a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Code39FullASCII to produce barcodes. Typical use cases include encoding alphanumeric data for inventory, shipping, or retail applications where extended ASCII characters are required. Developers often need to generate barcode images in various formats (e.g., PNG, JPEG) for integration into reports, labels, or web pages.
// Prompt: Create a Code39Extended barcode with characters "ABC-+./ $" and save as PNG.
// Tags: barcode, code39, fullascii, png, generation, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code39Extended barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code39Extended.png");

        // Create a BarcodeGenerator for the Code39FullASCII symbology with the desired data string.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39FullASCII, "ABC-+./ $"))
        {
            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}