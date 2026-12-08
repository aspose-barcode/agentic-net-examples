// Title: Generate Han Xin Extended Mode Barcode with Binary and Unicode Fragments
// Description: This example creates a Han Xin barcode in Extended mode by combining binary and Unicode data using HanXinExtCodetextBuilder, then saves it as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for the Han Xin symbology, focusing on the Extended encoding mode. It showcases the use of EncodeTypes.HanXin, HanXinEncodeMode, and HanXinExtCodetextBuilder to build complex codetext from binary and Unicode fragments—common tasks when encoding mixed data for high‑density 2‑D barcodes. Ideal for developers needing to produce Han Xin barcodes with custom data structures.
// Prompt: Generate a Han Xin barcode in Extended mode using HanXinExtCodetextBuilder to combine Binary and Unicode fragments and save PNG.
// Tags: hanxin, extended, binary, unicode, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using System.Linq;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Han Xin barcode in Extended mode
/// by combining binary and Unicode fragments, then saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Builds the extended codetext, configures the generator,
    /// and writes the resulting barcode image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "hanxin_extended.png");

        // Initialize a builder for creating extended Han Xin codetext.
        var builder = new HanXinExtCodetextBuilder();

        // ----- Binary fragment -----
        // Example binary data to embed in the barcode.
        byte[] binaryData = new byte[] { 0x01, 0x02, 0x03 };
        // Convert the byte array to a string where each byte is treated as a character.
        string binaryString = new string(binaryData.Select(b => (char)b).ToArray());
        // Add the binary fragment to the builder.
        builder.AddBinary(binaryString);

        // ----- Unicode fragment -----
        // Add a Unicode string (Chinese characters) to the builder.
        builder.AddUnicode("你好");

        // Retrieve the combined extended codetext.
        string extendedCode = builder.GetExtendedCodetext();

        // Create a barcode generator for Han Xin using the extended codetext.
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, extendedCode))
        {
            // Set the encoding mode to Extended to enable mixed binary/unicode data.
            generator.Parameters.Barcode.HanXin.EncodeMode = HanXinEncodeMode.Extended;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Han Xin barcode saved to {outputPath}");
    }
}