// Title: Asynchronous Barcode Generation Example
// Description: Demonstrates generating a Code128 barcode image using Aspose.BarCode with async/await to avoid blocking the UI thread.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showing how to create barcode images asynchronously. It uses the BarcodeGenerator class and BarCodeImageFormat enumeration, typical for desktop or web applications that need non‑blocking image creation. Developers often need to generate barcodes in background tasks to keep the UI responsive.
// Prompt: Provide example code using async/await pattern to generate barcode without blocking UI thread.
// Tags: barcode, code128, async, await, generation, png, aspose.barcode

using System;
using System.IO;
using System.Threading.Tasks;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates asynchronous barcode generation using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a barcode image asynchronously and writes the output path.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static async Task Main(string[] args)
    {
        // Define the text to encode and the temporary output file path.
        string codeText = "1234567890";
        string outputPath = Path.Combine(Path.GetTempPath(), "barcode_async.png");

        // Generate the barcode without blocking the calling thread.
        await GenerateBarcodeAsync(codeText, outputPath);

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }

    /// <summary>
    /// Generates a barcode image on a background thread.
    /// </summary>
    /// <param name="codeText">The text to encode in the barcode.</param>
    /// <param name="filePath">The full file path where the image will be saved.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    static Task GenerateBarcodeAsync(string codeText, string filePath)
    {
        // Offload the CPU‑bound barcode generation to a thread pool thread.
        return Task.Run(() =>
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                // Save the generated barcode as a PNG image.
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
        });
    }
}