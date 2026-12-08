// Title: Set DataMatrix Margin (Padding) Using Aspose.BarCode
// Description: Demonstrates how to configure the margin around a DataMatrix barcode for improved scanning and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and barcode parameter settings such as Padding and XDimension. Typical use cases include customizing barcode appearance for better readability, meeting printer requirements, or complying with scanning guidelines. Developers often need to adjust margins, module size, and output formats when integrating barcodes into documents or labels.
// Prompt: Provide configuration option to set DataMatrix margin size around the symbol for better scanning.
// Tags: datamatrix, margin, padding, barcode generation, aspose.barcode, png, encoding, image output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates setting a custom margin (padding) for a DataMatrix barcode using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a DataMatrix barcode with a 20‑point margin on all sides, adjusts the module size,
    /// and saves the result as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory and ensure it exists.
        string outputDir = Path.Combine(Path.GetTempPath(), "DataMatrixMarginExample");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the resulting PNG image.
        string outputPath = Path.Combine(outputDir, "DataMatrixWithMargin.png");

        // Create a BarcodeGenerator for DataMatrix with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "SampleData"))
        {
            // Configure a 20‑point margin (padding) on each side of the barcode.
            generator.Parameters.Barcode.Padding.Left.Point = 20f;
            generator.Parameters.Barcode.Padding.Top.Point = 20f;
            generator.Parameters.Barcode.Padding.Right.Point = 20f;
            generator.Parameters.Barcode.Padding.Bottom.Point = 20f;

            // Optional: set the module (X) dimension to 2 points for finer resolution.
            generator.Parameters.Barcode.XDimension.Point = 2f;

            // Save the barcode image in PNG format to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}