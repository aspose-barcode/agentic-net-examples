// Title: Generate Binary DotCode barcode and save as PNG
// Description: Demonstrates creating a Binary DotCode barcode from a 6‑byte array, configuring columns and aspect ratio, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with DotCode symbology. It shows setting encode mode, dimensions, and image format—common tasks for developers needing to embed high‑density data in printed media or digital files.
// Prompt: Generate a Binary DotCode barcode with byte array length 6, columns 9, aspect ratio 2.0, and save PNG.
// Tags: dotcode, binary, barcode, generation, png, aspnet, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Binary DotCode barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, configures its parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "DotCodeBinary.png");

        // Byte array to encode (6 bytes)
        byte[] data = { 0x01, 0x02, 0x03, 0x04, 0x05, 0x06 };

        // Initialize the barcode generator for DotCode symbology
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode))
        {
            // Set the raw binary data as the code text
            generator.SetCodeText(data);

            // Configure DotCode specific parameters
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Binary; // binary mode
            generator.Parameters.Barcode.DotCode.Columns = 9;                           // number of columns
            generator.Parameters.Barcode.DotCode.AspectRatio = 2.0f;                    // height/width ratio

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}