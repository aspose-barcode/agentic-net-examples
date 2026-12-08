// Title: Asynchronous MaxiCode barcode generation and file saving
// Description: Demonstrates generating a MaxiCode barcode image asynchronously and writing it to disk without blocking the UI thread.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use BarcodeGenerator with EncodeTypes.MaxiCode. It illustrates typical use cases such as creating high‑density 2‑D barcodes for shipping labels, saving them in PNG format, and performing I/O operations asynchronously to keep applications responsive. Developers often need to generate barcodes on‑the‑fly in UI or web apps, and this pattern demonstrates the recommended async workflow with Aspose.BarCode.
// Prompt: Use async methods to generate a MaxiCode image and write it to a file without blocking the UI.
// Tags: maxicode, barcode generation, async, png, aspose.barcode, file io

using System;
using System.IO;
using System.Threading.Tasks;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an entry point to generate a MaxiCode barcode image asynchronously and save it to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Asynchronously generates a MaxiCode barcode and writes it to a PNG file.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static async Task Main(string[] args)
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MaxiCode.png");

        try
        {
            // Generate the barcode image asynchronously and save it to the specified path.
            await GenerateMaxiCodeAsync("Sample MaxiCode", outputPath);
            Console.WriteLine($"MaxiCode image saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Log any errors that occur during generation or file I/O.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    /// <summary>
    /// Generates a MaxiCode barcode image in memory and writes it to a file using asynchronous streams.
    /// </summary>
    /// <param name="codeText">The text to encode in the MaxiCode barcode.</param>
    /// <param name="filePath">The full file path where the PNG image will be saved.</param>
    private static async Task GenerateMaxiCodeAsync(string codeText, string filePath)
    {
        // Create a BarcodeGenerator for MaxiCode with the provided text.
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, codeText))
        {
            // Set the X-dimension (module size) in pixels for better image resolution.
            generator.Parameters.Barcode.XDimension.Pixels = 15;

            // Save the generated barcode to a memory stream in PNG format.
            using (var memoryStream = new MemoryStream())
            {
                generator.Save(memoryStream, BarCodeImageFormat.Png);
                memoryStream.Position = 0; // Reset stream position before copying.

                // Asynchronously copy the memory stream to a file stream.
                using (var fileStream = new FileStream(
                    filePath,
                    FileMode.Create,
                    FileAccess.Write,
                    FileShare.None,
                    bufferSize: 4096,
                    useAsync: true))
                {
                    await memoryStream.CopyToAsync(fileStream);
                }
            }
        }
    }
}