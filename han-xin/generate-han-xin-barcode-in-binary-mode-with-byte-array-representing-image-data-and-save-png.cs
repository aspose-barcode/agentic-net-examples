// Title: Generate Han Xin Barcode in Binary Mode and Save as PNG
// Description: Demonstrates creating a Han Xin barcode using binary encoding from a byte array and saving the result as a PNG image.
// Category-Description: Shows how to use Aspose.BarCode to generate barcodes of the Han Xin symbology. The example covers setting binary encode mode via BarcodeGenerator, providing raw byte data, and exporting the barcode image with Aspose.Drawing. This belongs to the barcode generation category, useful for developers needing to embed binary data in barcodes for inventory, tracking, or data‑matrix‑like applications.
// Prompt: Generate a Han Xin barcode in Binary mode with byte array representing image data and save PNG.
// Tags: hanxin, binary, barcode, generation, png, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a Han Xin barcode in binary mode from a byte array and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example.
    /// Generates the barcode and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Sample binary data to encode
        byte[] binaryData = { 0xFF, 0xFE, 0xFD, 0xFC, 0xFB, 0xFA, 0xF9 };

        // Create a Han Xin barcode generator
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin))
        {
            // Assign the binary data as the code text
            generator.SetCodeText(binaryData);

            // Configure the generator to use Binary encoding mode
            generator.Parameters.Barcode.HanXin.EncodeMode = HanXinEncodeMode.Binary;

            // Generate the barcode image as a bitmap
            using (Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                // Determine the output file path in the current directory
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "HanXinBinary.png");

                // Save the bitmap as a PNG file
                bitmap.Save(outputPath, ImageFormat.Png);

                // Inform the user where the file was saved
                Console.WriteLine($"Han Xin barcode saved to: {outputPath}");
            }
        }
    }
}