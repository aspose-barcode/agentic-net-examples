// Title: Generate DataBar Expanded Stacked barcode and save as PNG
// Description: Demonstrates creating a DataBar Expanded Stacked barcode with a specific code text, setting the X-dimension in pixels, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.DatabarExpandedStacked. Typical use cases include product labeling, inventory tracking, and retail applications where high‑density barcodes are required. Developers often need to configure barcode parameters such as XDimension and export the result to common image formats like PNG.
// Prompt: Generate DataBar Expanded Stacked barcode with CodeText "(01)98798798798791(10)BATCH9" and XDimension.Pixels 3, then save PNG.
// Tags: databar, expanded stacked, barcode generation, png, aspose.barcode, xdimension, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a DataBar Expanded Stacked barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode, configures its X‑dimension, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "DataBarExpandedStacked.png");

        // Set the code text that encodes GTIN and batch number.
        string codeText = "(01)98798798798791(10)BATCH9";

        // Initialize the barcode generator with the desired symbology and code text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DatabarExpandedStacked, codeText))
        {
            // Configure the X‑dimension (module width) to 3 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 3;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine("Barcode saved to: " + outputPath);
    }
}