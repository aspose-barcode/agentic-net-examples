// Title: Generate DataBar Expanded Stacked barcode with 3 rows and save as PNG
// Description: This example creates a DataBar Expanded Stacked barcode using Aspose.BarCode, configures it to have three rows, and saves the image as a PNG file.
// Category-Description: Demonstrates barcode generation with Aspose.BarCode, focusing on the EncodeTypes.DatabarExpandedStacked symbology. The example shows how to configure barcode parameters such as row count using the BarcodeGenerator and its Parameters property, then export the result to a PNG image. Ideal for developers needing to produce high‑density stacked barcodes for retail or logistics applications.
// Prompt: Generate DataBar Expanded Stacked barcode using EncodeTypes.DatabarExpandedStacked, set Rows 3, save PNG.
// Tags: databar expanded stacked, barcode generation, png output, aspose.barcode, encode types, rows

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a DataBar Expanded Stacked barcode with three rows and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file name and the barcode text (GS1-128 format).
        string outputPath = "DatabarExpandedStackedRows3.png";
        string codeText = "(01)12345678901231";

        // Initialize the barcode generator with the desired symbology and text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DatabarExpandedStacked, codeText))
        {
            // Set the number of rows for the DataBar Expanded Stacked barcode.
            generator.Parameters.Barcode.DataBar.Rows = 3;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}