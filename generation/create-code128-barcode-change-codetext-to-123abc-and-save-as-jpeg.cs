// Title: Generate a Code128 barcode and save as JPEG
// Description: Demonstrates creating a Code128 barcode with custom text and saving it as a JPEG image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Code128. Typical use cases include creating product labels, shipping tags, or inventory codes where Code128 symbology is required. Developers often need to set the code text, choose an image format, and write the output to disk.
// Prompt: Create a Code128 barcode, change CodeText to "123ABC", and save as JPEG.
// Tags: code128, barcode generation, jpeg output, aspose.barcode, encode types, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a Code128 barcode with custom text and saving it as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and writes the image file.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.jpg");

        // Initialize the barcode generator with Code128 symbology and the desired code text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "123ABC"))
        {
            // Save the generated barcode as a JPEG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}