// Title: Create PDF417 barcode with custom XDimension and save as TIFF
// Description: Demonstrates generating a PDF417 barcode, setting its XDimension to 4 pixels, and saving the result as a TIFF image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.Pdf417. Typical use cases include creating high‑density 2‑D barcodes for documents, tickets, or inventory labels. Developers often need to adjust visual parameters such as XDimension and export the barcode to common image formats like TIFF.
// Prompt: Create a PDF417 barcode with XDimension 4 pixels and save as TIFF.
// Tags: pdf417, xdimension, tiff, barcode, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a PDF417 barcode, configures its XDimension,
/// and saves the barcode image as a TIFF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output TIFF file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "pdf417.tiff");

        // Create a BarcodeGenerator for PDF417 with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Sample PDF417"))
        {
            // Set the XDimension (module width) to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the generated barcode as a TIFF image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Tiff);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"PDF417 barcode saved to {outputPath}");
    }
}