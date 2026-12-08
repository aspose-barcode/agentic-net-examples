// Title: Generate Compact PDF417 barcode with custom XDimension
// Description: Demonstrates creating a compact PDF417 barcode, setting the XDimension to 7 pixels, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure PDF417 parameters such as compact mode and XDimension. It uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, common for developers needing custom-sized barcodes for printing or embedding in documents.
// Prompt: Generate a Compact PDF417 barcode with XDimension set to 7 pixels, saving as CompactPdf417XDim7.png.
// Tags: pdf417, compact, xdimension, png, barcode generation, aspose.barcode

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Entry point for the Compact PDF417 barcode generation example.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a compact PDF417 barcode with XDimension of 7 pixels and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Output file name
        const string outputFile = "CompactPdf417XDim7.png";
        // Text to encode in the barcode
        const string codeText = "Aspose.BarCode";

        // Initialize the barcode generator for PDF417 symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, codeText))
        {
            // Enable compact mode (truncated PDF417)
            generator.Parameters.Barcode.Pdf417.Truncate = true;
            // Set the XDimension (module width) to 7 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 7f;

            // Save the generated barcode as a PNG image
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputFile}");
    }
}