// Title: Generate DotCode barcode and return as MemoryStream
// Description: Demonstrates creating a DotCode barcode image in PNG format and returning it as a MemoryStream for downstream image processing.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.DotCode to produce barcode images. Typical use cases include generating barcodes for inventory, tracking, or authentication systems where the image needs to be processed further (e.g., resizing, embedding in PDFs). Developers often need to output barcodes to streams rather than files for flexible handling in web or desktop applications.
// Prompt: Create method that returns DotCode barcode as MemoryStream for further image processing.
// Tags: dotcode, barcode, generation, memorystream, png, aspose.barcode, image-processing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DotCode barcode, saving it to a file, and providing a method that returns the barcode as a MemoryStream for further processing.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates a DotCode barcode, writes it to a file, and outputs the file path.
    /// </summary>
    static void Main()
    {
        // Sample text to encode and the output file name
        const string sampleText = "AsposeDotCode";
        const string outputPath = "DotCodeSample.png";

        // Generate the barcode as a MemoryStream
        using (MemoryStream barcodeStream = GenerateDotCode(sampleText))
        {
            // Write the MemoryStream contents to a physical file
            using (FileStream file = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                barcodeStream.CopyTo(file);
            }
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"DotCode barcode saved to '{outputPath}'.");
    }

    /// <summary>
    /// Generates a DotCode barcode image in PNG format and returns it as a MemoryStream.
    /// </summary>
    /// <param name="codeText">The text to encode in the barcode.</param>
    /// <returns>A MemoryStream containing the PNG image of the generated barcode.</returns>
    static MemoryStream GenerateDotCode(string codeText)
    {
        // Create a memory stream to hold the barcode image
        MemoryStream ms = new MemoryStream();

        // Initialize the barcode generator with DotCode symbology
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, codeText))
        {
            // Optional: adjust the module size (pixel dimension) for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 10;

            // Save the generated barcode image to the memory stream in PNG format
            generator.Save(ms, BarCodeImageFormat.Png);
        }

        // Reset the stream position to the beginning before returning
        ms.Position = 0;
        return ms;
    }
}