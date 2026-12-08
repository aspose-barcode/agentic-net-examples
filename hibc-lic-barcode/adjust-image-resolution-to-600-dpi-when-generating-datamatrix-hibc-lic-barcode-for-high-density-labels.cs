// Title: Generate DataMatrix HIBC LIC barcode at 600 DPI
// Description: Demonstrates how to create a DataMatrix HIBC LIC barcode image with a 600 DPI resolution, suitable for high‑density label printing.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and resolution settings. Developers often need to produce high‑resolution barcodes for small‑format labels, packaging, or medical devices, and typically adjust image DPI, X‑dimension, and output format using the Parameters property.
// Prompt: Adjust the image resolution to 600 DPI when generating a DataMatrix HIBC LIC barcode for high‑density labels.
// Tags: datamatrix, hibc, lic, barcode generation, highdpi, resolution, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DataMatrix HIBC LIC barcode image at 600 DPI.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, saves it as PNG, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for the output file
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeOutput_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define the full path for the generated PNG image
        string outPath = Path.Combine(outputDir, "DataMatrix_HIBCLIC_600dpi.png");

        // Sample HIBC LIC code text (example format)
        string codeText = "+A123B456C789D0";

        // Initialize the barcode generator for DataMatrix with the provided code text
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, codeText))
        {
            // Set the image resolution to 600 DPI for high‑density label printing
            generator.Parameters.Resolution = 600f;

            // Optionally reduce the X‑dimension to increase barcode density
            generator.Parameters.Barcode.XDimension.Millimeters = 0.2f;

            // Save the generated barcode as a PNG file
            generator.Save(outPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine("Barcode saved to: " + outPath);
    }
}