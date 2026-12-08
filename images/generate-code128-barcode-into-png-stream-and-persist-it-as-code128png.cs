// Title: Generate Code128 barcode and save as PNG file
// Description: Demonstrates creating a Code128 barcode, writing it to a memory stream, and persisting the image as a PNG file on disk.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Code128 to produce barcode images. Typical use cases include creating product labels, shipping tags, or inventory codes where a Code128 symbology is required. Developers often need to render barcodes to streams, then save them to files or transmit them over networks.
// Prompt: Generate a Code128 barcode into a PNG stream and persist it as "code128.png".
// Tags: code128, barcode, generation, png, aspnet, aspose.barcode, memorystream, fileoutput

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a barcode, writes it to a memory stream, and saves the stream to "code128.png".
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        const string outputPath = "code128.png";

        // Initialize the barcode generator with Code128 symbology and the data to encode.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Create a memory stream to hold the generated barcode image.
            using (var memory = new MemoryStream())
            {
                // Save the barcode image into the memory stream in PNG format.
                generator.Save(memory, BarCodeImageFormat.Png);

                // Reset the stream position to the beginning before reading.
                memory.Position = 0;

                // Open a file stream to write the PNG data to disk.
                using (var file = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    // Copy the contents of the memory stream to the file stream.
                    memory.CopyTo(file);
                }
            }
        }
    }
}