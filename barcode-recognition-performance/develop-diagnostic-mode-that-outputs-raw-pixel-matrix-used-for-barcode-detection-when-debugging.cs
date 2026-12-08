// Title: Barcode Generation with Diagnostic Pixel Matrix Output
// Description: Demonstrates generating a Code128 barcode, printing its raw pixel matrix for debugging, and reading the barcode back using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the BarcodeGenerator class for creating barcodes, the BarCodeReader class for decoding them, and how to access raw image data for diagnostic purposes. Developers often need to verify barcode rendering or troubleshoot detection issues, and this pattern provides a quick way to visualize pixel-level information.
// Prompt: Develop a diagnostic mode that outputs the raw pixel matrix used for barcode detection when debugging.
// Tags: barcode symbology, generation, recognition, diagnostic, pixel-matrix, code128, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Code128 barcode, outputs its raw pixel matrix for diagnostic purposes,
/// and then reads the barcode back using Aspose.BarCode's recognition engine.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, prints a binary pixel matrix, and decodes the barcode.
    /// </summary>
    static void Main()
    {
        const string codeText = "Diag12345";

        // Choose the barcode symbology (Code128) and create a generator instance.
        BaseEncodeType encodeType = EncodeTypes.Code128;
        using (var generator = new BarcodeGenerator(encodeType, codeText))
        {
            // Generate the barcode image directly into a Bitmap object (in-memory, no file I/O).
            using (Bitmap barcodeBitmap = generator.GenerateBarCodeImage())
            {
                // Output the raw pixel matrix: '1' for dark pixels, '0' for light pixels.
                Console.WriteLine("Raw pixel matrix (1 = dark, 0 = light):");
                int width = barcodeBitmap.Width;
                int height = barcodeBitmap.Height;

                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        Color pixel = barcodeBitmap.GetPixel(x, y);
                        int brightness = (pixel.R + pixel.G + pixel.B) / 3;
                        Console.Write(brightness < 128 ? "1" : "0");
                    }
                    Console.WriteLine();
                }

                // Save the bitmap to a memory stream in PNG format for the reader.
                using (var ms = new MemoryStream())
                {
                    barcodeBitmap.Save(ms, ImageFormat.Png);
                    ms.Position = 0;

                    // Set up the reader to decode Code128 barcodes.
                    BaseDecodeType decodeType = DecodeType.Code128;
                    using (var reader = new BarCodeReader(ms, decodeType))
                    {
                        // Enable minimal XDimension mode to aid diagnostic detection.
                        reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
                        reader.QualitySettings.MinimalXDimension = 1f;

                        // Perform barcode detection.
                        BarCodeResult[] results = reader.ReadBarCodes();
                        Console.WriteLine($"Barcodes detected: {results.Length}");

                        // Output each detected barcode's type and text.
                        foreach (BarCodeResult result in results)
                        {
                            Console.WriteLine($"Type: {result.CodeTypeName}, Text: {result.CodeText}");
                        }
                    }
                }
            }
        }
    }
}