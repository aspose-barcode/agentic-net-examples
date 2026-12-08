// Title: Write Code128 barcode to SVG file using FileStream
// Description: Demonstrates generating a Code128 barcode with Aspose.BarCode and saving it directly to a FileStream in SVG format.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showing how to use the BarcodeGenerator class to create barcodes and the BarCodeImageFormat enumeration to specify output formats. Typical use cases include creating vector‑based barcode images for web or print, saving them to streams or files without intermediate bitmap conversion. Developers often need to generate barcodes on the fly and store them in scalable formats like SVG for high‑resolution rendering.
// Prompt: Write a Code128 barcode to a FileStream in SVG format and close the stream.
// Tags: code128, barcode, svg, filestream, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode and saves it as an SVG file using a FileStream.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Generates the barcode, writes it to a temporary SVG file, and outputs the file path.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the system's temporary folder.
        string outputPath = Path.Combine(Path.GetTempPath(), "code128.svg");

        // Create a FileStream for writing the SVG barcode.
        using (FileStream stream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // Initialize the BarcodeGenerator with Code128 symbology and the desired data.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
            {
                try
                {
                    // Save the generated barcode to the stream in SVG format.
                    generator.Save(stream, BarCodeImageFormat.Svg);
                }
                catch (Exception ex)
                {
                    // Log any errors that occur during the save operation.
                    Console.WriteLine("Failed to save SVG barcode: " + ex.Message);
                }
            } // BarcodeGenerator disposed here.
        } // FileStream disposed here.

        // Inform the user where the barcode file was saved.
        Console.WriteLine("Barcode saved to: " + outputPath);
    }
}