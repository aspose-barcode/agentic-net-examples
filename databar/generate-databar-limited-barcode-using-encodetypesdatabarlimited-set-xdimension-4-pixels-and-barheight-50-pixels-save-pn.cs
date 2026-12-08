// Title: Generate DataBar Limited barcode and save as PNG
// Description: Demonstrates how to create a DataBar Limited barcode using Aspose.BarCode, configure its X‑dimension and bar height, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical scenarios include product labeling, inventory tracking, and retail applications where DataBar Limited symbology is required. Developers often need to adjust visual parameters such as XDimension and BarHeight to meet printing specifications.
// Prompt: Generate DataBar Limited barcode using EncodeTypes.DatabarLimited, set XDimension 4 pixels and BarHeight 50 pixels, save PNG.
// Tags: databar limited, barcode generation, png output, aspose.barcode, xdimension, barheight, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a DataBar Limited barcode, configures its size, and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DatabarLimited.png");

        // The data to encode; the format follows GS1 Application Identifier syntax.
        string codeText = "(01)08888888888888";

        try
        {
            // Initialize the barcode generator with the DataBar Limited symbology and the provided text.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DatabarLimited, codeText))
            {
                // Set the X‑dimension (module width) to 4 pixels.
                generator.Parameters.Barcode.XDimension.Pixels = 4f;

                // Set the bar height to 50 pixels.
                generator.Parameters.Barcode.BarHeight.Pixels = 50f;

                // Save the generated barcode image as a PNG file.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the barcode image was saved.
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}