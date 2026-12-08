// Title: Barcode Generation with Automatic or Custom Bar Height
// Description: Demonstrates generating Code128 barcodes using Aspose.BarCode, showing how to let the library calculate bar height automatically when BarHeight is zero, or set a custom height.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and barcode parameters such as XDimension and BarHeight. Typical scenarios include creating barcodes for labels, receipts, or inventory systems where developers may need either automatic sizing or explicit control over bar dimensions.
// Prompt: Implement fallback logic to use automatic bar height when BarHeight property is set to zero.
// Tags: barcode, code128, barheight, automatic, custom, generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an example of generating barcodes with optional custom bar height using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates two barcodes: one with automatic height and one with a custom height.
    /// </summary>
    static void Main()
    {
        // Create a temporary directory to store generated barcode images
        string tempDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define output file paths for automatic and custom height barcodes
        string pathAuto = Path.Combine(tempDir, "barcode_auto.png");
        string pathCustom = Path.Combine(tempDir, "barcode_custom.png");

        // Generate barcode with automatic height (BarHeight = 0)
        GenerateBarcode("AutoHeight", 0f, pathAuto);
        // Generate barcode with a custom height of 80 points
        GenerateBarcode("CustomHeight", 80f, pathCustom);

        // Inform the user where the images have been saved
        Console.WriteLine($"Generated barcodes saved to: {tempDir}");
    }

    static void GenerateBarcode(string codeText, float barHeight, string outputPath)
    {
        try
        {
            // Initialize the barcode generator for Code128 symbology
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                // Set the X-dimension (module width) to 2 points
                generator.Parameters.Barcode.XDimension.Point = 2f;

                // Apply custom bar height only if a positive value is provided; otherwise, let the library use automatic height
                if (barHeight > 0f)
                {
                    generator.Parameters.Barcode.BarHeight.Point = barHeight;
                }

                // Save the generated barcode image in PNG format
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }
        }
        catch (Exception ex)
        {
            // Output any errors encountered during barcode generation
            Console.WriteLine($"Error generating barcode '{codeText}': {ex.Message}");
        }
    }
}