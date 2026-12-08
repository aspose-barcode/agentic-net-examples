// Title: Generate PDF417 Barcode with Aspect Ratio 4 and Save as PNG
// Description: Demonstrates how to configure the PDF417 barcode's aspect ratio to 4, generate it from sample text, and save the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and Pdf417 parameters to customize barcode appearance. Typical use cases include creating PDF417 barcodes for documents, tickets, or inventory labels where a specific aspect ratio is required. Developers often need to adjust XDimension, aspect ratio, and output format when integrating barcode generation into .NET applications.
// Prompt: Configure PDF417 aspect ratio to 4, generate barcode from sample text, and store result as PNG file.
// Tags: pdf417, aspect-ratio, barcode-generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a PDF417 barcode with a custom aspect ratio
/// and saves it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Generates a PDF417 barcode, sets its aspect ratio to 4, and writes the result to a PNG file.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Pdf417AspectRatio4.png");

        // Text to be encoded into the PDF417 barcode.
        string codeText = "Sample PDF417 Barcode";

        // Create a BarcodeGenerator for PDF417 with the specified text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Pdf417, codeText))
        {
            // Optional: set the module (X) dimension in pixels to control barcode size.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Set the PDF417 aspect ratio to 4 (valid range is 3–5).
            generator.Parameters.Barcode.Pdf417.AspectRatio = 4f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"PDF417 barcode saved to: {outputPath}");
    }
}