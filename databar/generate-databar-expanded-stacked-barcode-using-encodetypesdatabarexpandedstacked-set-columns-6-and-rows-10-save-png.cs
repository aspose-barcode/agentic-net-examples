// Title: Generate DataBar Expanded Stacked barcode and save as PNG
// Description: Demonstrates how to create a DataBar Expanded Stacked barcode with Aspose.BarCode, configure its columns and rows, and export the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.DatabarExpandedStacked. It shows how to adjust DataBar parameters such as Columns and Rows, a common requirement for retail and inventory applications that need high‑density stacked barcodes. Developers often need to customize these settings and save the barcode in various image formats using the BarCodeImageFormat enumeration.
// Prompt: Generate DataBar Expanded Stacked barcode using EncodeTypes.DatabarExpandedStacked, set Columns 6 and Rows 10, save PNG.
// Tags: databar, expanded stacked, barcode generation, png, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of a DataBar Expanded Stacked barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output folder, configures the barcode generator,
    /// sets DataBar dimensions, saves the image, and reports the result.
    /// </summary>
    static void Main()
    {
        // Define a temporary directory for the output image
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarCodeDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG file
        string outputPath = Path.Combine(outputDir, "DatabarExpandedStacked.png");

        try
        {
            // Initialize the generator with the desired symbology and data
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DatabarExpandedStacked, "(01)12345678901231"))
            {
                // Set DataBar specific parameters: 6 columns and 10 rows
                generator.Parameters.Barcode.DataBar.Columns = 6;
                generator.Parameters.Barcode.DataBar.Rows = 10;

                // Save the barcode image as PNG
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the file was saved
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during generation
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}