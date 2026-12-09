// Title: Generate Auto DotCode barcode with specific rows and save as PNG
// Description: Demonstrates creating an Auto DotCode barcode with the text "RowsOnly", configuring it to use 9 rows, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DotCode. It shows setting DotCode-specific parameters such as rows and columns, a common task when developers need to produce high‑density 2‑D barcodes for packaging or inventory systems. The snippet is useful for developers looking for quick code to generate DotCode images in .NET.
// Prompt: Generate an Auto DotCode barcode with text 'RowsOnly', rows 9, and save PNG.
// Tags: dotcode, barcode, generation, png, aspnet, aspnetcore, c#, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an Auto DotCode barcode with custom row count and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a temporary output folder, generates the barcode, and writes the file path to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Build a unique temporary directory for the output image.
        string outputDir = Path.Combine(Path.GetTempPath(), "DotCodeExample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define the full path for the PNG file to be saved.
        string outputPath = Path.Combine(outputDir, "DotCodeRows9.png");

        // Initialize the barcode generator for DotCode with the desired text.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.DotCode, "RowsOnly"))
        {
            // Set DotCode-specific parameters: 9 rows and automatic column calculation.
            gen.Parameters.Barcode.DotCode.Rows = 9;
            gen.Parameters.Barcode.DotCode.Columns = -1;

            // Save the generated barcode as a PNG image.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}