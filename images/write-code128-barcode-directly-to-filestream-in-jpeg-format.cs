// Title: Generate Code128 barcode and save directly to a JPEG FileStream
// Description: Demonstrates creating a Code128 barcode using Aspose.BarCode and writing it straight to a JPEG file via a FileStream.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.Code128. Typical use cases include creating barcodes for inventory, shipping labels, or product packaging, where developers need to output barcodes directly to streams for flexible storage or further processing.
// Prompt: Write a Code128 barcode directly to a FileStream in JPEG format.
// Tags: code128, barcode, generation, jpeg, filestream, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Code128 barcode and saves it as a JPEG image using a FileStream.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output JPEG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.jpg");

        // Text to encode in the barcode.
        string codeText = "12345678";

        // Create a FileStream for writing the JPEG image.
        using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // Initialize the barcode generator with Code128 symbology and the specified text.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                // Save the generated barcode directly to the FileStream in JPEG format.
                generator.Save(fs, BarCodeImageFormat.Jpeg);
            }
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}