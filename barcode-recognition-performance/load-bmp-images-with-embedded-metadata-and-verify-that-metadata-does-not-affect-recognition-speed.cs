// Title: Measure barcode recognition speed with and without embedded BMP metadata
// Description: Demonstrates loading BMP images that contain barcode data and optional metadata, then timing the recognition process to show metadata does not impact performance.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases how to create Aztec barcodes, save them as BMP files with and without embedded metadata, and use BarCodeReader to decode them. Developers often need to assess the impact of image metadata on decoding speed, especially in high‑throughput scanning scenarios.
// Prompt: Load BMP images with embedded metadata and verify that metadata does not affect recognition speed.
// Tags: aztec, barcode, metadata, performance, recognition, bmp, aspose.barcode, generation, reading

using System;
using System.IO;
using System.Diagnostics;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates Aztec barcodes, saves them as BMP files with and without metadata,
/// measures the recognition time for each, and outputs the results.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates temporary BMP files, measures recognition speed,
    /// displays the timings, and cleans up temporary resources.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "MetaTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for images with and without metadata
        string withMetaPath = Path.Combine(tempFolder, "withMeta.bmp");
        string withoutMetaPath = Path.Combine(tempFolder, "withoutMeta.bmp");

        // Generate an Aztec barcode and embed metadata in the BMP file
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.Aztec, "SampleMeta"))
        {
            gen.Parameters.Barcode.XDimension.Pixels = 4;
            gen.Parameters.Barcode.Aztec.SymbolMode = AztecSymbolMode.FullRange;
            gen.Parameters.Barcode.Aztec.IsReaderInitialization = true;
            gen.Parameters.Barcode.Aztec.StructuredAppendBarcodeId = 2;
            gen.Parameters.Barcode.Aztec.StructuredAppendBarcodesCount = 4;
            gen.Parameters.Barcode.Aztec.StructuredAppendFileId = "File01";

            // Save the barcode as BMP; metadata is automatically included
            gen.Save(withMetaPath, BarCodeImageFormat.Bmp);
        }

        // Generate an Aztec barcode without additional metadata
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.Aztec, "SampleNoMeta"))
        {
            gen.Parameters.Barcode.XDimension.Pixels = 4;
            gen.Parameters.Barcode.Aztec.SymbolMode = AztecSymbolMode.FullRange;

            // Save the barcode as BMP without extra metadata
            gen.Save(withoutMetaPath, BarCodeImageFormat.Bmp);
        }

        // Measure and report recognition speed for the image containing metadata
        long timeWithMeta = MeasureReadTime(withMetaPath);
        // Measure and report recognition speed for the image without metadata
        long timeWithoutMeta = MeasureReadTime(withoutMetaPath);

        Console.WriteLine($"Recognition time (with metadata): {timeWithMeta} ms");
        Console.WriteLine($"Recognition time (without metadata): {timeWithoutMeta} ms");

        // Attempt to clean up temporary files and folder; ignore any errors during cleanup
        try
        {
            File.Delete(withMetaPath);
            File.Delete(withoutMetaPath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Cleanup failures are non‑critical for the demonstration
        }
    }

    /// <summary>
    /// Measures the time required to read barcodes from the specified image file.
    /// </summary>
    /// <param name="imagePath">Full path to the BMP image containing a barcode.</param>
    /// <returns>Elapsed time in milliseconds, or -1 if the file does not exist.</returns>
    static long MeasureReadTime(string imagePath)
    {
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"File not found: {imagePath}");
            return -1;
        }

        // Start timing before creating the reader
        Stopwatch sw = Stopwatch.StartNew();

        // Initialize the reader for Aztec barcodes
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Aztec))
        {
            // Iterate through all detected barcodes to ensure full processing
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Output each detected barcode (optional, forces full decode)
                Console.WriteLine($"Detected {result.CodeTypeName}: {result.CodeText}");
            }
        }

        // Stop timing and return elapsed milliseconds
        sw.Stop();
        return sw.ElapsedMilliseconds;
    }
}