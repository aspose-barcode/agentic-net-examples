// Title: Add quiet zone to DataMatrix HIBC LIC barcode
// Description: Demonstrates how to add a ten‑module quiet zone around a DataMatrix HIBC LIC barcode and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DataMatrix symbology and HIBC LIC formatting. It shows how to configure XDimension, padding (quiet zone), and image output using BarcodeGenerator and BarCodeImageFormat. Developers creating compliant HIBC labels often need to adjust quiet zones to meet printing standards.
// Prompt: Add a quiet zone of ten modules around a DataMatrix HIBC LIC barcode to meet printing standards.
// Tags: datamatrix, hibc, quiet zone, png, barcodegenerator, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates adding a ten‑module quiet zone to a DataMatrix HIBC LIC barcode and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Generates the barcode, applies the quiet zone, and writes the image to a temporary folder.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory for the generated image
        string outputDir = Path.Combine(Path.GetTempPath(), "HIBC_LIC_Datamatrix_QuietZone");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the PNG file
        string outputPath = Path.Combine(outputDir, "DataMatrix_HIBC_LIC.png");

        // Sample code text for HIBC LIC (placeholder value)
        string codeText = "12345";

        // Create a DataMatrix barcode generator with the specified code text
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, codeText))
        {
            // Set the module size (XDimension) to 2 points
            generator.Parameters.Barcode.XDimension.Point = 2f;

            // Calculate quiet zone size: ten modules multiplied by the XDimension
            float quietZone = 10f * generator.Parameters.Barcode.XDimension.Point;

            // Apply the quiet zone as padding on all four sides
            generator.Parameters.Barcode.Padding.Left.Point = quietZone;
            generator.Parameters.Barcode.Padding.Right.Point = quietZone;
            generator.Parameters.Barcode.Padding.Top.Point = quietZone;
            generator.Parameters.Barcode.Padding.Bottom.Point = quietZone;

            // Save the barcode image in PNG format
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}