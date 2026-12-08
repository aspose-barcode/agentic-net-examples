// Title: Generate DotCode Barcode in Binary Mode and Save as PNG
// Description: Demonstrates creating a DotCode barcode using binary encoding with a 6‑byte payload, configuring columns, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DotCode. It shows setting encoding mode, column count, and saving the barcode image, which are common tasks for developers needing high‑density 2‑D barcodes in .NET applications.
// Prompt: Generate a DotCode barcode in Binary mode with byte array of length 6, columns 9, and save PNG.
// Tags: dotcode, binary, barcode, generation, png, aspnet, aspnetcore, c#, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DotCode barcode in binary mode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeBinary.png");

        // Prepare a 6‑byte array that will be encoded into the barcode.
        byte[] data = new byte[] { 0x01, 0x02, 0x03, 0x04, 0x05, 0x06 };

        // Create a BarcodeGenerator for the DotCode symbology.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode))
        {
            // Assign the binary data as the code text.
            generator.SetCodeText(data);

            // Set the encoding mode to Binary.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Binary;

            // Configure the barcode to have 9 columns.
            generator.Parameters.Barcode.DotCode.Columns = 9;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}