// Title: Export MaxiCode barcode to lossless TIFF for high‑resolution printing
// Description: Demonstrates generating a MaxiCode barcode and saving it as a TIFF image with lossless compression, suitable for high‑resolution print output.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as resolution and module size and export the result in a lossless TIFF format. It uses the BarcodeGenerator class with EncodeTypes.MaxiCode and the BarCodeImageFormat enumeration. Developers often need to produce high‑quality printable barcodes for shipping labels, packaging, or retail, and this snippet shows the typical steps required.
// Prompt: Export MaxiCode barcode as TIFF image with lossless compression for high‑resolution printing.
// Tags: maxicode, barcode generation, tiff, lossless compression, high resolution, aspnet, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Generates a MaxiCode barcode and saves it as a lossless TIFF image suitable for high‑resolution printing.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures printing parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine a temporary file path for the output TIFF image.
        string outputPath = Path.Combine(Path.GetTempPath(), "MaxiCode.tiff");

        // Initialize the barcode generator for MaxiCode with sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, "Sample MaxiCode"))
        {
            // Set the image resolution to 300 DPI for high‑quality print output.
            generator.Parameters.Resolution = 300f;

            // Optionally adjust the module (X) dimension to control barcode size.
            generator.Parameters.Barcode.XDimension.Point = 2f;

            // Save the generated barcode as a lossless TIFF file.
            generator.Save(outputPath, BarCodeImageFormat.Tiff);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"MaxiCode barcode saved to: {outputPath}");
    }
}