// Title: Generate DotCode barcode and save as PNG
// Description: Creates a DotCode barcode with the text 'SampleB', sets the column count to 7, and saves the image as a PNG file.
// Category-Description: This example demonstrates how to use Aspose.BarCode to generate 2D barcodes. It focuses on the BarcodeGenerator class with EncodeTypes.DotCode, configuring barcode parameters such as column count, and exporting the result to a PNG image. Developers working on product labeling, inventory tracking, or any scenario requiring DotCode symbols can adapt this pattern for their applications.
// Prompt: Generate a DotCode barcode with text 'SampleB', columns 7, and save PNG.
// Tags: dotcode, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DotCode barcode and saving it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a DotCode barcode with specific settings and writes it to disk.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "DotCodeSampleB.png");

        // Initialize the barcode generator with DotCode symbology and the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "SampleB"))
        {
            // Set the number of columns for the DotCode barcode to 7.
            generator.Parameters.Barcode.DotCode.Columns = 7;

            // Save the generated barcode image as a PNG file to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}