// Title: Generate Code128 barcode and save as BMP file
// Description: Demonstrates creating a Code128 barcode using Aspose.BarCode and writing it directly to a FileStream in BMP format.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Code128 to produce barcodes. Typical use cases include generating product labels, shipping tags, or inventory codes where a Code128 symbology is required, and saving the image to a stream for further processing or storage. Developers often need to output barcodes in various image formats such as BMP, PNG, or JPEG, and this snippet shows the BMP output workflow.
// Prompt: Write a Code128 barcode directly to a FileStream in BMP format.
// Tags: code128, barcode generation, bmp, file stream, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Code128 barcode and saves it as a BMP image using a FileStream.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes it to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "code128.bmp");

        // Create a FileStream for writing the BMP image.
        using (FileStream fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // Initialize the barcode generator with Code128 symbology and the desired data.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
            {
                // Save the generated barcode directly to the FileStream in BMP format.
                generator.Save(fileStream, BarCodeImageFormat.Bmp);
            }
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Code128 barcode saved to: {outputPath}");
    }
}