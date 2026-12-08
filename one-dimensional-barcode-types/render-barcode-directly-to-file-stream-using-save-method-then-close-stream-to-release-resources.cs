// Title: Render Code128 barcode to PNG file using a FileStream
// Description: Demonstrates how to generate a Code128 barcode with Aspose.BarCode, save it directly to a FileStream, and write the image to disk.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to create barcodes. Typical scenarios include creating barcode images for inventory, shipping labels, or product packaging, where developers need to write the output directly to a stream for further processing or storage.
// Prompt: Render barcode directly to a file stream using Save method, then close the stream to release resources.
// Tags: code128, barcode generation, png, filestream, save, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an entry point that generates a Code128 barcode and saves it as a PNG image using a FileStream.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a barcode, writes it to a temporary file via a FileStream, and outputs the file location.
    /// </summary>
    static void Main()
    {
        // Determine a temporary directory for the output and ensure it exists.
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the PNG file that will hold the barcode image.
        string filePath = Path.Combine(outputDir, "barcode.png");

        // Create a FileStream in write mode, generate the barcode, and save it directly to the stream.
        using (FileStream stream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
        {
            // Initialize the barcode generator with Code128 symbology and the desired data.
            BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678");

            // Save the generated barcode image to the stream in PNG format.
            generator.Save(stream, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {filePath}");
    }
}