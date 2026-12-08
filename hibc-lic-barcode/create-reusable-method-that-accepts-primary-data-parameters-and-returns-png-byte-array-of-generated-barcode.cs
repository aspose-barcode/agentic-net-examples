// Title: Generate Barcode PNG as Byte Array Using Aspose.BarCode
// Description: Demonstrates how to create a reusable method that generates a barcode image in PNG format and returns it as a byte array. The example encodes sample text with Code128 and saves the result to a file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator and BarCodeImageFormat to produce barcode images. Typical scenarios include creating barcodes for product labels, shipping documents, and receipts. Developers often need a simple method that accepts data and symbology, then returns an image in a common format such as PNG for further processing or storage.
// Prompt: Create a reusable method that accepts primary data parameters and returns a PNG byte array of generated barcode.
// Tags: barcode, code128, png, bytearray, aspose.barcode, generation, image, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an entry point for the barcode generation example.
/// </summary>
class Program
{
    /// <summary>
    /// Demonstrates the usage of <see cref="GenerateBarcode(string, BaseEncodeType)"/> by creating a Code128 barcode,
    /// saving the PNG bytes to a file, and writing a confirmation message to the console.
    /// </summary>
    static void Main()
    {
        // Define sample data to encode and the desired barcode symbology.
        string sampleText = "12345678";
        BaseEncodeType encodeType = EncodeTypes.Code128;

        // Generate the barcode PNG as a byte array.
        byte[] pngBytes = GenerateBarcode(sampleText, encodeType);

        // Determine the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample_barcode.png");

        // Write the PNG byte array to the file system for verification.
        File.WriteAllBytes(outputPath, pngBytes);

        // Inform the user about the successful generation and file location.
        Console.WriteLine($"Barcode PNG generated. Size: {pngBytes.Length} bytes. Saved to: {outputPath}");
    }

    /// <summary>
    /// Generates a barcode image in PNG format and returns it as a byte array.
    /// </summary>
    /// <param name="codeText">The text to encode in the barcode.</param>
    /// <param name="encodeType">The barcode symbology (e.g., EncodeTypes.Code128).</param>
    /// <returns>Byte array containing the PNG image.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="codeText"/> is null or empty.</exception>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="encodeType"/> is null.</exception>
    static byte[] GenerateBarcode(string codeText, BaseEncodeType encodeType)
    {
        // Validate input parameters.
        if (string.IsNullOrEmpty(codeText))
            throw new ArgumentException("codeText cannot be null or empty.", nameof(codeText));
        if (encodeType == null)
            throw new ArgumentNullException(nameof(encodeType));

        // Use a memory stream to capture the generated PNG image.
        using (var memoryStream = new MemoryStream())
        {
            // Initialize the barcode generator with the specified symbology and data.
            using (var generator = new BarcodeGenerator(encodeType, codeText))
            {
                // Optional: adjust module size if desired.
                // generator.Parameters.Barcode.XDimension.Pixels = 4f;

                // Save the barcode image directly to the memory stream in PNG format.
                generator.Save(memoryStream, BarCodeImageFormat.Png);
            }

            // Convert the memory stream contents to a byte array.
            return memoryStream.ToArray();
        }
    }
}