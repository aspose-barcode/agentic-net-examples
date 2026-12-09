// Title: Generate DataMatrix barcode with custom resolution and X-dimension, saved as PNG
// Description: Demonstrates how to configure barcode generation parameters such as resolution (300 dpi) and X‑dimension (1 mm) using Aspose.BarCode, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical use cases include creating high‑resolution barcodes for printing or embedding in documents, where precise sizing and image format are required. Developers often need to adjust resolution, module size, and output format to meet printing standards and quality expectations.
// Prompt: Configure Parameters.Resolution to 300 dpi, set XDimension.Millimeters to 1, and save PNG.
// Tags: datamatrix, barcode generation, resolution, x-dimension, png, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DataMatrix barcode with custom resolution and X‑dimension, saved as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures parameters, saves the image, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory and ensure it exists
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting PNG file
        string outPath = Path.Combine(outputDir, "barcode.png");

        // Initialize the barcode generator for DataMatrix with the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "ASPOSE"))
        {
            // Set image resolution to 300 DPI
            generator.Parameters.Resolution = 300f;

            // Set the X-dimension (module size) to 1 millimeter
            generator.Parameters.Barcode.XDimension.Millimeters = 1f;

            // Save the generated barcode as a PNG image
            generator.Save(outPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outPath}");
    }
}