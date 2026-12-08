// Title: Enable NoWrap Mode for DataMatrix Barcode Text
// Description: Demonstrates how to disable text wrapping for a DataMatrix barcode using Aspose.BarCode, ensuring long strings appear on a single line.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on text formatting options. It showcases the use of BarcodeGenerator, EncodeTypes, and CodeTextParameters to control how human‑readable text is rendered. Developers often need to adjust text wrapping, font, and alignment when embedding barcodes in documents or UI, and this snippet illustrates a common scenario of preventing line breaks in long DataMatrix code text.
// Prompt: Enable NoWrap mode for barcode text on DataMatrix barcodes to prevent line breaks in long strings.
// Tags: datamatrix, nowrap, codetext, barcode generation, aspnet, aspose.barcode, png, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an example of generating a DataMatrix barcode with NoWrap text mode using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a DataMatrix barcode where the human‑readable text does not wrap.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory and ensure it exists.
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG image.
        string outputPath = Path.Combine(outputDir, "DataMatrixNoWrap.png");

        // Long text that would normally wrap; we want it displayed on a single line.
        string longText = "This is a very long text that would normally wrap into multiple lines in the barcode display area, but we want it in a single line without wrapping.";

        // Initialize the barcode generator for DataMatrix with the specified text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, longText))
        {
            // Disable wrapping of the human‑readable text.
            generator.Parameters.Barcode.CodeTextParameters.NoWrap = true;

            // Save the barcode image as PNG.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}