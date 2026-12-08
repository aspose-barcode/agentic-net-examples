// Title: Asynchronous Barcode Generation Example
// Description: Demonstrates generating barcodes asynchronously using Aspose.BarCode, suitable for high‑throughput scenarios.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with async/await to create image files for various symbologies. Typical use cases include web services that need to produce barcodes on demand without blocking threads. Developers often need to handle multiple requests concurrently, manage temporary storage, and ensure proper resource disposal.
// Prompt: Implement asynchronous barcode generation for high‑throughput web requests using async/await pattern efficiently.
// Tags: barcode generation, async, await, aspnet, aspose.barcode, png, symbology, high-throughput, web

using System;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an example of generating multiple barcodes asynchronously using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a barcode image file asynchronously for the specified symbology and text.
    /// </summary>
    /// <param name="symbologyName">The name of the barcode symbology (e.g., "Code128").</param>
    /// <param name="codeText">The text to encode in the barcode.</param>
    /// <param name="outputPath">The full file path where the generated PNG will be saved.</param>
    /// <returns>A task that resolves to the output file path, or null if the symbology is unknown.</returns>
    static async Task<string> GenerateBarcodeAsync(string symbologyName, string codeText, string outputPath)
    {
        // Resolve the EncodeTypes field that matches the provided symbology name.
        FieldInfo field = typeof(EncodeTypes).GetField(symbologyName);
        if (field == null)
        {
            Console.WriteLine($"Unknown symbology: {symbologyName}");
            return null;
        }

        // Cast the field value to BaseEncodeType, which is required by BarcodeGenerator.
        BaseEncodeType encodeType = (BaseEncodeType)field.GetValue(null);

        // Run the CPU‑bound barcode generation on a background thread.
        return await Task.Run(() =>
        {
            using (var generator = new BarcodeGenerator(encodeType, codeText))
            {
                // Example of a custom parameter: do not fill the bars.
                generator.Parameters.Barcode.FilledBars = false;

                // Save the generated barcode as a PNG image.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Return the path of the created file.
            return outputPath;
        });
    }

    /// <summary>
    /// Entry point of the program. Creates a temporary folder, defines a set of barcode requests,
    /// and processes them concurrently using asynchronous tasks.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static async Task Main(string[] args)
    {
        // Create a unique temporary directory for the generated barcode images.
        string tempFolder = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define a collection of barcode generation requests (symbology, text, output file).
        var requests = new List<(string Symbology, string Text, string Path)>
        {
            ("Code128", "ABC123", Path.Combine(tempFolder, "code128.png")),
            ("QR", "https://example.com", Path.Combine(tempFolder, "qr.png")),
            ("DataMatrix", "DM12345", Path.Combine(tempFolder, "datamatrix.png")),
            ("Aztec", "AztecSample", Path.Combine(tempFolder, "aztec.png")),
            ("Pdf417", "PDF417Sample", Path.Combine(tempFolder, "pdf417.png"))
        };

        // Launch asynchronous barcode generation tasks for each request.
        var tasks = new List<Task<string>>();
        foreach (var req in requests)
        {
            tasks.Add(GenerateBarcodeAsync(req.Symbology, req.Text, req.Path));
        }

        // Await completion of all tasks.
        string[] results = await Task.WhenAll(tasks);

        // Output the results to the console.
        Console.WriteLine("Barcode generation completed. Files created:");
        foreach (string file in results)
        {
            if (!string.IsNullOrEmpty(file) && File.Exists(file))
            {
                Console.WriteLine(file);
            }
        }
    }
}