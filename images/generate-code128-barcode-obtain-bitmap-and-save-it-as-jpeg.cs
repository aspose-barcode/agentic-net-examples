// Title: Generate Code128 barcode and save JPEG image
// Description: Demonstrates creating a Code128 barcode, converting it to a Bitmap, and saving the image as a JPEG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class to produce barcodes, retrieve them as System.Drawing-compatible Bitmap objects, and persist them in common image formats such as JPEG. Typical use cases include generating product labels, shipping tags, or any scenario where a visual barcode representation is required. Developers often need to customize symbology, output size, and file format using the Aspose.BarCode API.
// Prompt: Generate a Code128 barcode, obtain a Bitmap, and save it as JPEG.
// Tags: code128, barcode generation, jpeg, bitmap, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a Code128 barcode, converting it to a Bitmap, and saving it as a JPEG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the JPEG file to the current directory.
    /// </summary>
    static void Main()
    {
        // Determine the output file path in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.jpg");

        // Initialize the barcode generator with Code128 symbology and the desired data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Generate the barcode image as a Bitmap object
            using (Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                // Save the Bitmap to the specified path in JPEG format
                bitmap.Save(outputPath, ImageFormat.Jpeg);
            }
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}