// Title: Generate QR Code and save asynchronously without blocking
// Description: Demonstrates creating a QR Code barcode using Aspose.BarCode and writing the image to disk with async I/O to keep the thread responsive.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use BarcodeGenerator with EncodeTypes.QR, configure barcode parameters, render a Bitmap, and persist the image using asynchronous file streams. Developers commonly need to generate QR codes for URLs or data payloads and write them efficiently in web or service applications where non‑blocking I/O is required.
// Prompt: Generate QR Code barcode and use async method to write image file without blocking thread.
// Tags: qr code, barcode generation, async file io, aspose.barcode, png output

using System;
using System.IO;
using System.Threading.Tasks;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates asynchronous QR Code generation and file saving using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a QR Code for a URL and saves it asynchronously.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static async Task Main(string[] args)
    {
        // Text to encode in the QR Code.
        string codeText = "https://example.com";

        // Determine a temporary file path for the output PNG image.
        string outputPath = Path.Combine(Path.GetTempPath(), "qr_code.png");

        // Generate the QR Code and write it to disk without blocking the thread.
        await SaveQrCodeAsync(codeText, outputPath);

        Console.WriteLine($"QR Code saved to: {outputPath}");
    }

    /// <summary>
    /// Generates a QR Code bitmap for the specified text and saves it to the given file path using asynchronous I/O.
    /// </summary>
    /// <param name="text">The data to encode in the QR Code.</param>
    /// <param name="filePath">The full path where the PNG image will be saved.</param>
    private static async Task SaveQrCodeAsync(string text, string filePath)
    {
        // Initialize the barcode generator for QR encoding.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, text))
        {
            // Set the size of each QR module (pixel dimension).
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Render the barcode as a bitmap image.
            using (Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                // Save the bitmap to a memory stream in PNG format.
                using (var memoryStream = new MemoryStream())
                {
                    bitmap.Save(memoryStream, ImageFormat.Png);
                    memoryStream.Position = 0; // Reset stream position for reading.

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
}