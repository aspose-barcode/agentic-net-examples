// Title: Generate DataBar Expanded Stacked barcode with 5 columns
// Description: Demonstrates how to create a GS1‑compatible DataBar Expanded Stacked barcode, configure its layout to 5 columns (10 segments) and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.DatabarExpandedStacked. It shows how to set DataBar layout properties such as Columns and Rows, adjust XDimension, and export the barcode to common image formats. Developers working with retail, logistics, or inventory systems often need to generate stacked DataBar symbols for GS1 applications.
// Prompt: Generate DataBar Expanded Stacked barcode using EncodeTypes.DatabarExpandedStacked, combine 10 segments into 5 strings, set Columns 5, save PNG.
// Tags: databar, expanded, stacked, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a DataBar Expanded Stacked barcode,
/// configures its layout, and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory relative to the current working folder.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        if (!Directory.Exists(outputDir))
        {
            // Create the directory if it does not already exist.
            Directory.CreateDirectory(outputDir);
        }

        // GS1‑compatible code text containing two Application Identifiers (AIs):
        // (01) – GTIN, (10) – Batch/Lot number.
        string codeText = "(01)12345678901231(10)ABCD";

        // Initialize the barcode generator for DataBar Expanded Stacked symbology.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DatabarExpandedStacked, codeText))
        {
            // Configure the DataBar layout:
            // - 5 columns (each column holds two segments, total 10 segments)
            // - 2 rows to achieve the stacked appearance.
            generator.Parameters.Barcode.DataBar.Columns = 5;
            generator.Parameters.Barcode.DataBar.Rows = 2;

            // Optional: increase the X‑dimension for better visual clarity.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Build the full output file path and save the barcode as a PNG image.
            string outputPath = Path.Combine(outputDir, "DatabarExpandedStacked.png");
            generator.Save(outputPath, BarCodeImageFormat.Png);

            // Inform the user where the file was saved.
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
    }
}