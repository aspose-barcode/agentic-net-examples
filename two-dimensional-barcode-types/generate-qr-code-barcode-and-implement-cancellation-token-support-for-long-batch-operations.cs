// Title: Generate QR Code batch with cancellation support
// Description: Demonstrates creating multiple QR Code images using Aspose.BarCode and shows how to cancel a long-running batch operation via a CancellationToken.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on batch processing and cancellation handling. It uses core API classes such as BarcodeGenerator, EncodeTypes, QRErrorLevel, and BarCodeImageFormat to produce QR Code images. Typical use cases include generating large numbers of barcodes for inventory, marketing, or authentication purposes where operations may need to be aborted gracefully. Developers often need to manage resources, handle cancellations, and output images in common formats like PNG.
// Prompt: Generate QR Code barcode and implement cancellation token support for long batch operations.
// Tags: qr code, barcode generation, cancellation, batch, aspose.barcode, png

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a batch of QR Code barcodes and handling cancellation.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a temporary folder, runs QR code generation with cancellation support, and lists generated files.
    /// </summary>
    static async Task Main(string[] args)
    {
        // Create a unique temporary folder for the batch operation
        string batchFolder = Path.Combine(Path.GetTempPath(), "QrBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(batchFolder);

        // Sample QR code texts (limited to a small safe number)
        string[] qrTexts = new string[]
        {
            "Hello World",
            "Aspose.BarCode",
            "https://www.example.com",
            "Sample QR 4",
            "Sample QR 5"
        };

        // Set up a cancellation token source to demonstrate cancellation after a short delay
        using (CancellationTokenSource cts = new CancellationTokenSource())
        {
            // Cancel after 1.5 seconds to trigger the cancellation flow
            Task.Run(async () =>
            {
                await Task.Delay(1500);
                cts.Cancel();
            });

            try
            {
                // Generate QR codes asynchronously, respecting the cancellation token
                await GenerateQrCodesAsync(batchFolder, qrTexts, cts.Token);
                Console.WriteLine("QR code generation completed.");
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("QR code generation was canceled.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during generation: {ex.Message}");
            }
        }

        // List generated files (if any) after the operation completes or is canceled
        if (Directory.Exists(batchFolder))
        {
            string[] files = Directory.GetFiles(batchFolder);
            Console.WriteLine($"Generated files in {batchFolder}:");
            foreach (string file in files)
            {
                Console.WriteLine(Path.GetFileName(file));
            }
        }
    }

    /// <summary>
    /// Generates QR Code images for each text value in the provided array, writing them to the specified folder.
    /// The method respects the supplied cancellation token and throws <see cref="OperationCanceledException"/> if cancellation is requested.
    /// </summary>
    /// <param name="folderPath">The directory where QR Code images will be saved.</param>
    /// <param name="texts">Array of strings to encode as QR Codes.</param>
    /// <param name="token">Cancellation token to observe.</param>
    /// <returns>A task representing the asynchronous generation operation.</returns>
    private static Task GenerateQrCodesAsync(string folderPath, string[] texts, CancellationToken token)
    {
        return Task.Run(() =>
        {
            for (int i = 0; i < texts.Length; i++)
            {
                // Throw if cancellation has been requested before processing the next item
                token.ThrowIfCancellationRequested();

                string text = texts[i];
                string filePath = Path.Combine(folderPath, $"qr_{i + 1}.png");

                // Create a barcode generator for QR encoding
                using (var generator = new BarcodeGenerator(EncodeTypes.QR, text))
                {
                    // Set QR-specific parameters (e.g., module size and error correction level)
                    generator.Parameters.Barcode.XDimension.Pixels = 4f;
                    generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;

                    // Save the generated QR code as a PNG image
                    generator.Save(filePath, BarCodeImageFormat.Png);
                }

                Console.WriteLine($"Saved QR code {i + 1} to {filePath}");
            }
        }, token);
    }
}