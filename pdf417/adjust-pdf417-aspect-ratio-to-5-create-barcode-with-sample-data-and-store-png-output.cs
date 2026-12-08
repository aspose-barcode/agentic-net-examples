// Title: Adjust PDF417 Aspect Ratio and Generate PNG Barcode
// Description: Demonstrates setting the PDF417 barcode aspect ratio to 5, encoding sample data, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to configure PDF417 parameters such as aspect ratio and X‑dimension using the BarcodeGenerator class. Typical use cases include creating high‑density 2‑D barcodes for documents, tickets, or packaging where specific size constraints are required. Developers often need to adjust these settings to meet scanning equipment specifications or visual design guidelines.
// Prompt: Adjust PDF417 aspect ratio to 5, create barcode with sample data, and store PNG output.
// Tags: pdf417, aspectratio, barcode generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates adjusting the PDF417 barcode aspect ratio and saving the barcode as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a PDF417 barcode with an aspect ratio of 5 and writes it to the Output folder.
    /// </summary>
    static void Main(string[] args)
    {
        // Build the output directory path relative to the current working directory
        string outputDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        // Ensure the directory exists
        Directory.CreateDirectory(outputDirectory);

        // Full path for the resulting PNG file
        string outputPath = Path.Combine(outputDirectory, "Pdf417AspectRatio5.png");

        // Create a barcode generator for PDF417 with sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Sample PDF417 Data"))
        {
            // Set the X-dimension (module width) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            // Adjust the PDF417 aspect ratio to 5
            generator.Parameters.Barcode.Pdf417.AspectRatio = 5;
            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"PDF417 barcode saved to: {outputPath}");
    }
}