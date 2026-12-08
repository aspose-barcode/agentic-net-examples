// Title: Generate DataBar Expanded Stacked barcode and save as PNG
// Description: Demonstrates how to create a GS1 DataBar Expanded Stacked barcode using Aspose.BarCode, configure columns and rows to combine up to 22 data segments into 10 strings, and export the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on GS1 DataBar symbologies. It showcases the use of BarcodeGenerator, EncodeTypes, and DataBar parameters (Columns, Rows, XDimension) to control layout and readability. Developers often need to generate compact, high‑density barcodes for retail or logistics applications, and this snippet provides a quick reference for configuring and saving such barcodes.
// Prompt: Generate DataBar Expanded Stacked barcode using EncodeTypes.DatabarExpandedStacked, combine 22 segments into 10 strings, set Columns 8, save PNG.
// Tags: databar, expanded stacked, barcode generation, png, c#, aspose.barcode, encode types, columns, rows

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a DataBar Expanded Stacked barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DatabarExpandedStacked.png");

        // GS1 application identifier string containing up to 22 data segments.
        string codeText = "(01)12345678901231(10)ABCD(21)9876543210(3103)001500";

        // Initialize the barcode generator with the desired symbology and data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DatabarExpandedStacked, codeText))
        {
            // Configure the DataBar layout: 8 columns and 10 rows (up to 22 segments combined into 10 strings).
            generator.Parameters.Barcode.DataBar.Columns = 8;
            generator.Parameters.Barcode.DataBar.Rows = 10;

            // Optional: increase X-dimension for better visual clarity.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}