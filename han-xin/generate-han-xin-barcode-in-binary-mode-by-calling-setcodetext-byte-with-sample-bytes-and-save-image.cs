// Title: Generate Han Xin Barcode in Binary Mode Using Aspose.BarCode
// Description: Demonstrates how to create a Han Xin barcode in binary encoding by providing raw byte data and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of the BarcodeGenerator class with EncodeTypes.HanXin. It shows how to set raw byte code text, configure the HanXinEncodeMode to Binary, and export the barcode to an image file. Developers working with 2D barcodes such as Han Xin often need to encode binary data for compact storage or transmission, and this snippet provides a quick reference.
// Prompt: Generate a Han Xin barcode in Binary mode by calling SetCodeText(byte[]) with sample bytes and save image.
// Tags: hanxin, binary, barcode, generation, png, aspose.barcode, setcodetext, encode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Han Xin barcode in binary mode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a barcode from sample bytes, configures binary encoding,
    /// and writes the image to the current directory.
    /// </summary>
    static void Main()
    {
        // Define sample byte array representing binary data to encode
        byte[] sampleBytes = { 0xFF, 0xFE, 0xFD, 0xFC, 0xFB, 0xFA, 0xF9 };

        // Determine output file path in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "HanXinBinary.png");

        // Initialize BarcodeGenerator with Han Xin symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin))
        {
            // Set the raw byte data as the code text
            generator.SetCodeText(sampleBytes);

            // Switch encoding mode to binary for Han Xin barcode
            generator.Parameters.Barcode.HanXin.EncodeMode = HanXinEncodeMode.Binary;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Han Xin barcode saved to: {outputPath}");
    }
}