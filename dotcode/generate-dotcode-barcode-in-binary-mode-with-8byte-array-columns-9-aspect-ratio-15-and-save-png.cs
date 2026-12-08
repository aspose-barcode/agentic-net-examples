// Title: Generate DotCode barcode in Binary mode with custom layout and save as PNG
// Description: Demonstrates creating a DotCode barcode using binary data, configuring columns and aspect ratio, and exporting it to a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and DotCode parameters. Typical use cases include encoding binary payloads into DotCode symbols for inventory, tracking, or data matrix applications. Developers often need to adjust layout settings such as columns and aspect ratio to meet specific scanning requirements.
// Prompt: Generate a DotCode barcode in Binary mode with 8-byte array, columns 9, aspect ratio 1.5, and save PNG.
// Tags: dotcode, binary, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DotCode barcode in binary mode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeBinary.png");

        // 8‑byte array that will be encoded as binary data in the barcode
        byte[] data = { 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08 };

        // Initialize the barcode generator for the DotCode symbology
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode))
        {
            // Assign the binary data to the barcode's code text
            generator.SetCodeText(data);

            // Switch the DotCode encoding mode to Binary
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Binary;

            // Set the number of columns in the DotCode matrix to 9
            generator.Parameters.Barcode.DotCode.Columns = 9;

            // Adjust the aspect ratio of the barcode (width/height) to 1.5
            generator.Parameters.Barcode.DotCode.AspectRatio = 1.5f;

            // Render the barcode and save it as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}