// Title: Extract barcode metadata from generated images and display detailed results
// Description: This example generates several barcode images in memory, reads them using Aspose.BarCode, and prints comprehensive metadata such as the encoded text, symbology, detection quality, region coordinates, orientation, and PDF417 extended information.
// Category-Description: Demonstrates combined use of Aspose.BarCode.Generation.BarcodeGenerator and Aspose.BarCode.BarCodeRecognition.BarCodeReader for creating and recognizing barcodes. Typical scenarios include automated testing of barcode pipelines, validation of encoding parameters, and extraction of supplemental data (e.g., PDF417 macro information). Developers working with barcode generation, high‑quality recognition, or metadata extraction will find this pattern useful.
// Prompt: Extract barcode metadata from live camera feed and display results in real time.
// Tags: barcode, symbology, generation, recognition, metadata, pdf417, qr, code128, aspose.barcode, csharp

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates how to generate barcodes, read them, and output detailed metadata using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates sample barcodes, reads them, and prints detection details.
    /// </summary>
    static void Main()
    {
        // Define a collection of sample barcodes to generate (type and text).
        var samples = new List<(BaseEncodeType Encode, string Text)>
        {
            (EncodeTypes.QR, "Sample QR Code"),
            (EncodeTypes.Pdf417, "Sample PDF417 Code"),
            (EncodeTypes.Code128, "CODE128123")
        };

        // Process each sample barcode.
        foreach (var sample in samples)
        {
            // Generate the barcode image and store it in a memory stream.
            using (var ms = new MemoryStream())
            {
                // Create a generator for the current barcode type and text.
                using (var generator = new BarcodeGenerator(sample.Encode, sample.Text))
                {
                    // Save the generated image as PNG into the memory stream.
                    generator.Save(ms, BarCodeImageFormat.Png);
                }

                // Reset stream position to the beginning before reading.
                ms.Position = 0;

                // Initialize a reader that can decode all supported barcode types.
                using (var reader = new BarCodeReader(ms, DecodeType.AllSupportedTypes))
                {
                    // Apply high‑quality settings to improve detection reliability.
                    reader.QualitySettings = QualitySettings.HighQuality;
                    reader.QualitySettings.Deconvolution = DeconvolutionMode.Fast;

                    BarCodeResult[] results;
                    try
                    {
                        // Attempt to read all barcodes from the stream.
                        results = reader.ReadBarCodes();
                    }
                    catch (RecognitionAbortedException ex)
                    {
                        // Handle cases where recognition cannot be completed.
                        Console.WriteLine($"Recognition aborted: {ex.Message}");
                        continue;
                    }

                    // If no barcodes were detected, inform the user and move to the next sample.
                    if (results.Length == 0)
                    {
                        Console.WriteLine("No barcode detected.");
                        continue;
                    }

                    // Output detailed information for each detected barcode.
                    foreach (var result in results)
                    {
                        Console.WriteLine("=== Detected Barcode ===");
                        Console.WriteLine($"Code Text: {result.CodeText}");
                        Console.WriteLine($"Symbology: {result.CodeTypeName}");
                        Console.WriteLine($"Reading Quality: {result.ReadingQuality}");

                        // Region information provides location and size of the barcode in the image.
                        var rect = result.Region.Rectangle;
                        Console.WriteLine($"Region - X:{rect.X}, Y:{rect.Y}, Width:{rect.Width}, Height:{rect.Height}");
                        Console.WriteLine($"Orientation Angle: {result.Region.Angle}");

                        // If the barcode is PDF417, display any extended macro metadata that may be present.
                        if (result.Extended != null && result.Extended.Pdf417 != null)
                        {
                            var pdfExt = result.Extended.Pdf417;
                            Console.WriteLine("PDF417 Extended Metadata:");
                            Console.WriteLine($"MacroPdf417FileID: {pdfExt.MacroPdf417FileID}");
                            Console.WriteLine($"MacroPdf417SegmentID: {pdfExt.MacroPdf417SegmentID}");
                            Console.WriteLine($"MacroPdf417SegmentsCount: {pdfExt.MacroPdf417SegmentsCount}");
                        }

                        Console.WriteLine();
                    }
                }
            }
        }
    }
}