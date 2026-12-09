// Title: Generate Auto DotCode Barcode and Save as PNG
// Description: Creates an Auto DotCode barcode with the payload 'Seq002', configures rows, columns, and aspect ratio, then saves it as a PNG image.
// Category-Description: This example demonstrates how to use Aspose.BarCode's BarcodeGenerator to produce DotCode symbology. It covers setting DotCode-specific parameters such as rows, columns, and aspect ratio, and saving the result in PNG format. Developers working with 2‑dimensional barcodes can refer to this pattern for customizing DotCode output using the EncodeTypes.DotCode and BarCodeImageFormat classes.
// Prompt: Generate an Auto DotCode barcode with payload 'Seq002', rows 41, columns 80, aspect ratio 2.0, and save PNG.
// Tags: dotcode, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DotCode barcode with custom dimensions and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and handles any errors.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCode_Seq002.png");

        try
        {
            // Initialize the barcode generator with DotCode symbology and the desired payload.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "Seq002"))
            {
                // Set DotCode-specific parameters: number of rows, columns, and aspect ratio.
                generator.Parameters.Barcode.DotCode.Rows = 41;
                generator.Parameters.Barcode.DotCode.Columns = 80;
                generator.Parameters.Barcode.DotCode.AspectRatio = 2.0f;

                // Save the generated barcode image as a PNG file.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user that the barcode was saved successfully.
            Console.WriteLine($"DotCode barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occurred during barcode generation.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}