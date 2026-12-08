// Title: Generate Code128 Barcode and Save as TIFF via FileStream
// Description: Demonstrates creating a Code128 barcode with Aspose.BarCode and writing it directly to a FileStream in TIFF format.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class to encode data, configure output, and save the image to a stream. Typical use cases include server‑side barcode creation for reports, invoices, or inventory systems where the image must be written directly to a file or transmitted over a network. Developers often need to choose the appropriate EncodeTypes, BarCodeImageFormat, and stream handling to integrate barcode generation into their applications.
// Prompt: Write a Code128 barcode directly to a FileStream in TIFF format.
// Tags: code128, barcode generation, tiff, filestream, aspose.barcode, encode types, image format

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode and saves it as a TIFF image using a FileStream.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a barcode, writes it to a FileStream, and saves the file.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output TIFF file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.tiff");

        // Open a FileStream for writing the barcode image.
        using (FileStream fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // Initialize the BarcodeGenerator with Code128 symbology and the data to encode.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
            {
                // Save the generated barcode directly to the FileStream in TIFF format.
                generator.Save(fileStream, BarCodeImageFormat.Tiff);
            }
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}