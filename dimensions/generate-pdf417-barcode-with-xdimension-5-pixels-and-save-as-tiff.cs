// Title: Generate PDF417 barcode with custom XDimension and save as TIFF
// Description: Demonstrates creating a PDF417 barcode, setting its X-dimension to 5 pixels, and saving the result as a TIFF image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as XDimension for PDF417 symbology and export the barcode to common image formats. It uses the BarcodeGenerator class together with EncodeTypes and BarCodeImageFormat enums, which are typical for developers needing to produce printable or displayable barcodes in .NET applications.
// Prompt: Generate a PDF417 barcode with XDimension 5 pixels and save as TIFF.
// Tags: pdf417, xdimension, tiff, barcode generation, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a PDF417 barcode with a specific X-dimension and saving it as a TIFF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures its dimensions, saves it, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output TIFF file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "pdf417.tiff");

        // Initialize the barcode generator with PDF417 symbology and the desired data string
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Sample123"))
        {
            // Set the X-dimension (module width) to 5 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            // Save the generated barcode as a TIFF image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Tiff);
        }

        // Output the location where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}