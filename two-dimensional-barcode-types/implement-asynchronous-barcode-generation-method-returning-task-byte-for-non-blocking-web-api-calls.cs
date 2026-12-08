// Title: Asynchronous Barcode Generation with Aspose.BarCode
// Description: This example shows how to generate a barcode image asynchronously and return it as a byte array, enabling non‑blocking calls in web APIs.
// Category-Description: The sample belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to create barcode images on demand. Typical scenarios include web services that need to produce barcodes without blocking threads, saving them to storage or returning them to clients. Developers often require asynchronous patterns to improve scalability and responsiveness.
// Prompt: Implement asynchronous barcode generation method returning Task<byte[]> for non‑blocking web API calls.
// Tags: barcode, symbology, async, generation, png, aspose.barcode, task, byte-array

using System;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates asynchronous barcode generation using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a barcode image asynchronously based on the specified symbology and text.
    /// Returns the image as a PNG byte array.
    /// </summary>
    /// <param name="symbologyName">Name of the barcode symbology (e.g., "Code128").</param>
    /// <param name="codeText">The text to encode in the barcode.</param>
    /// <returns>A task that represents the asynchronous operation, containing the PNG image bytes.</returns>
    static async Task<byte[]> GenerateBarcodeAsync(string symbologyName, string codeText)
    {
        // Look up the EncodeTypes field that matches the provided symbology name.
        var field = typeof(EncodeTypes).GetField(symbologyName);
        if (field == null)
        {
            // Symbology not found – log and return an empty array.
            Console.WriteLine($"Unknown symbology: {symbologyName}");
            return Array.Empty<byte>();
        }

        // Retrieve the corresponding BaseEncodeType value.
        var encodeType = (BaseEncodeType)field.GetValue(null);

        // Run the barcode generation on a background thread to avoid blocking the caller.
        return await Task.Run(() =>
        {
            using (var ms = new MemoryStream())
            {
                // Create the generator with the selected type and text, then save as PNG.
                using (var generator = new BarcodeGenerator(encodeType, codeText))
                {
                    generator.Save(ms, BarCodeImageFormat.Png);
                }
                // Return the generated image bytes.
                return ms.ToArray();
            }
        });
    }

    /// <summary>
    /// Entry point of the console application. Parses optional command‑line arguments,
    /// calls the asynchronous generator, and writes the resulting PNG to a temporary file.
    /// </summary>
    /// <param name="args">Optional arguments: [0] symbology name, [1] text to encode.</param>
    static async Task Main(string[] args)
    {
        // Determine symbology and text, using defaults if not supplied.
        string symbology = args.Length > 0 ? args[0] : "Code128";
        string text = args.Length > 1 ? args[1] : "12345678";

        // Generate the barcode image asynchronously.
        byte[] barcodeBytes = await GenerateBarcodeAsync(symbology, text);
        Console.WriteLine($"Generated barcode byte array length: {barcodeBytes.Length}");

        // Save the image to a temporary location for verification.
        string outputPath = Path.Combine(Path.GetTempPath(), "generated_barcode.png");
        File.WriteAllBytes(outputPath, barcodeBytes);
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}