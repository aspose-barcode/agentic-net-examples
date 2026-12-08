// Title: Benchmark decoding time for Swiss QR Code images at different resolutions
// Description: Demonstrates how to generate Swiss QR Code images of various sizes, decode them with BarCodeReader, and measure the time taken for each resolution.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, showcasing the use of ComplexBarcodeGenerator for creating Swiss QR Codes and BarCodeReader for decoding them. Typical use cases include performance testing, batch processing, and validation of QR code readability across different image dimensions. Developers often need to benchmark decode times to ensure optimal user experience in scanning applications.
// Prompt: Benchmark the time required to decode Swiss QR Code images of varying resolutions using BarCodeReader.
// Tags: swissqr, barcode, benchmark, decoding, aspose.barcode, qr, image-resolution

using System;
using System.IO;
using System.Diagnostics;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates benchmarking of Swiss QR Code decoding across multiple image resolutions using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates Swiss QR Code images, decodes them, and reports decode times.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for generated images
        string tempFolder = Path.Combine(Path.GetTempPath(), "SwissQRBenchmark_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define image sizes (width and height in points)
        int[] sizes = new int[] { 200, 400, 600 };

        // Prepare a Swiss QR Code codetext with minimal required data
        SwissQRCodetext swissCodetext = new SwissQRCodetext();
        swissCodetext.Bill.Account = "CH9300762011623852957";
        swissCodetext.Bill.Amount = 199.95m;
        swissCodetext.Bill.Currency = "CHF";
        swissCodetext.Bill.Reference = "RF18539007547034";
        swissCodetext.Bill.Creditor.Name = "Creditor Name";
        swissCodetext.Bill.Creditor.CountryCode = "CH";
        swissCodetext.Bill.Debtor.Name = "Debtor Name";
        swissCodetext.Bill.Version = SwissQRBill.QrBillStandardVersion.V2_0;

        Console.WriteLine("Swiss QR Code decoding benchmark (resolution vs. decode time)");

        // Iterate over each defined size, generate the image, and benchmark decoding
        foreach (int size in sizes)
        {
            string imagePath = Path.Combine(tempFolder, $"SwissQR_{size}x{size}.png");

            // Generate Swiss QR Code image at the specified size
            using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(swissCodetext))
            {
                // Set image dimensions
                generator.Parameters.ImageWidth.Point = size;
                generator.Parameters.ImageHeight.Point = size;

                // Save the generated QR code as PNG
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }

            // Verify the file was created
            if (!File.Exists(imagePath))
            {
                Console.WriteLine($"Failed to create image at size {size}");
                continue;
            }

            // Benchmark decoding time
            Stopwatch sw = new Stopwatch();
            sw.Start();

            using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.QR))
            {
                BarCodeResult[] results = reader.ReadBarCodes();

                // Use ComplexCodetextReader to parse Swiss QR if needed (not required for timing)
                if (results.Length > 0 && !string.IsNullOrEmpty(results[0].CodeText))
                {
                    SwissQRCodetext decoded = ComplexCodetextReader.TryDecodeSwissQR(results[0].CodeText);
                    // decoded may be null if parsing fails; ignore for benchmark
                }
            }

            sw.Stop();

            Console.WriteLine($"Resolution {size}x{size} px - Decode time: {sw.ElapsedMilliseconds} ms");
        }

        // Cleanup temporary files
        try
        {
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignore cleanup errors
        }
    }
}