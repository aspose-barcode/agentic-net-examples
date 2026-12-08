// Title: Barcode recognition speed test for 1 MB PNG image
// Description: Demonstrates generating a 1 MB PNG barcode image and measuring the time required to recognize it, ensuring the operation stays under a performance threshold.
// Category-Description: Shows how to use Aspose.BarCode to generate a barcode, save it as a PNG, and recognize it with BarCodeReader. This example belongs to the barcode generation and recognition category, illustrating typical use cases such as performance testing and validation of decoding speed. Developers often need to benchmark recognition time for large images using classes like BarcodeGenerator, BarCodeReader, and related parameters.
// Prompt: Create a unit test that verifies recognition speed remains under 150 ms for 1‑MB PNG files.
// Tags: code128, recognition, png, barcodegenerator, barcodereader

using System;
using System.Diagnostics;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Generates a large PNG barcode image, measures recognition speed, and validates it stays under a defined threshold.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a 1 MB barcode PNG, runs recognition, and reports the elapsed time.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Create a unique temporary folder for the test files
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string imagePath = Path.Combine(tempFolder, "test.png");

        // --------------------------------------------------------------------
        // Generate a barcode image and enlarge it until the file size reaches at least 1 MB
        // --------------------------------------------------------------------
        const long targetSize = 1 * 1024 * 1024; // 1 MB
        float dimension = 2000f; // initial dimension in pixels
        bool sizeReached = false;

        for (int attempt = 0; attempt < 5 && !sizeReached; attempt++)
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Test1234567890"))
            {
                // Use nearest auto‑size mode to respect explicit dimensions
                generator.Parameters.AutoSizeMode = AutoSizeMode.Nearest;
                generator.Parameters.ImageWidth.Pixels = dimension;
                generator.Parameters.ImageHeight.Pixels = dimension;

                // Save the generated barcode as PNG
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }

            // Check if the generated file meets the size requirement
            if (File.Exists(imagePath) && new FileInfo(imagePath).Length >= targetSize)
            {
                sizeReached = true;
            }
            else
            {
                // Increase dimensions for the next attempt to grow the file size
                dimension *= 1.5f;
            }
        }

        // --------------------------------------------------------------------
        // Validate that a 1 MB PNG barcode image was successfully created
        // --------------------------------------------------------------------
        if (!sizeReached)
        {
            Console.WriteLine("FAILED: Could not create a 1 MB PNG barcode image.");
            return;
        }

        if (!File.Exists(imagePath))
        {
            Console.WriteLine("FAILED: Barcode image file not found.");
            return;
        }

        // --------------------------------------------------------------------
        // Perform barcode recognition and measure the elapsed time
        // --------------------------------------------------------------------
        using (var reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            Stopwatch watch = Stopwatch.StartNew();
            var results = reader.ReadBarCodes();
            watch.Stop();

            long elapsedMs = watch.ElapsedMilliseconds;
            bool success = results.Length > 0 && !string.IsNullOrEmpty(results[0].CodeText);

            Console.WriteLine($"Recognition time: {elapsedMs} ms");
            Console.WriteLine($"Success: {success}");

            if (success && elapsedMs <= 150)
            {
                Console.WriteLine("TEST PASSED: Recognition under 150 ms.");
            }
            else
            {
                Console.WriteLine("TEST FAILED: Recognition exceeded 150 ms or no result.");
            }
        }

        // --------------------------------------------------------------------
        // Clean up temporary files and directories
        // --------------------------------------------------------------------
        try
        {
            if (File.Exists(imagePath))
                File.Delete(imagePath);
            if (Directory.Exists(tempFolder))
                Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignored – cleanup failure should not affect test outcome
        }
    }
}