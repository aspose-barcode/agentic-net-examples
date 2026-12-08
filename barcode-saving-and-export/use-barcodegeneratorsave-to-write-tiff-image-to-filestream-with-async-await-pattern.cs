// Title: Generate Code128 barcode and save as TIFF using async FileStream
// Description: Demonstrates creating a Code128 barcode with Aspose.BarCode and writing it to a TIFF file using an asynchronous FileStream.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class to produce barcodes and persist them in various image formats. Typical use cases include creating product labels, shipping tags, or inventory codes where asynchronous I/O improves scalability. Developers often need to generate barcodes on the fly and write them to streams or files without blocking the main thread.
// Prompt: Use BarcodeGenerator.Save to write a TIFF image to a FileStream with async/await pattern.
// Tags: barcode symbology, generation, tiff, async, filestream, aspose.barcode

using System;
using System.IO;
using System.Threading.Tasks;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an entry point that generates a Code128 barcode and saves it as a TIFF image using asynchronous file I/O.
/// </summary>
class Program
{
    /// <summary>
    /// Asynchronously creates a barcode image and writes it to a temporary TIFF file.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static async Task Main(string[] args)
    {
        // Determine a temporary file path for the output TIFF image.
        string outputPath = Path.Combine(Path.GetTempPath(), "sample_barcode.tiff");

        // Generate the barcode and save it asynchronously.
        await GenerateBarcodeAsync(outputPath);

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }

    /// <summary>
    /// Generates a Code128 barcode with sample text and saves it as a TIFF image to the specified file path.
    /// </summary>
    /// <param name="filePath">Full path of the TIFF file to create.</param>
    private static async Task GenerateBarcodeAsync(string filePath)
    {
        // Initialize the barcode generator for Code128 symbology with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Open a FileStream configured for asynchronous operations.
            using (var fileStream = new FileStream(
                filePath,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 4096,
                useAsync: true))
            {
                // Save the barcode image to the stream in TIFF format (synchronous call).
                generator.Save(fileStream, BarCodeImageFormat.Tiff);

                // Flush any buffered data to the underlying file asynchronously.
                await fileStream.FlushAsync();
            }
        }
    }
}