// Title: Generate and Verify DataMatrix Barcode at 150 DPI with Interpolation Mode
// Description: Demonstrates creating a DataMatrix barcode using Aspose.BarCode with interpolation auto‑size at 150 dpi, then reads it back to verify readability.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes and BarCodeReader for decoding them. Typical scenarios include testing image quality thresholds, evaluating DPI settings, and ensuring reliable scanning in automated workflows. Developers often need to adjust resolution, size, and rendering modes to meet specific printing or display requirements.
// Prompt: Test barcode generation with Interpolation mode at 150 dpi to confirm distortion thresholds before recommending higher DPI.
// Tags: datamatrix, barcode generation, barcode recognition, interpolation, dpi, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a DataMatrix barcode at 150 dpi using interpolation mode,
/// saves it to a temporary file, and then attempts to read it back to verify quality.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode creation, saving, and verification.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare a unique temporary output directory for the generated barcode.
        // --------------------------------------------------------------------
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);
        string barcodePath = Path.Combine(outputDir, "barcode.png");

        // ---------------------------------------------------------------
        // Generate a DataMatrix barcode with interpolation auto‑size at 150 DPI.
        // ---------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "TEST150DPI"))
        {
            // Set rendering mode to interpolation for smoother scaling.
            generator.Parameters.AutoSizeMode = AutoSizeMode.Interpolation;

            // Define image resolution and dimensions.
            generator.Parameters.Resolution = 150f;
            generator.Parameters.ImageWidth.Pixels = 300f;
            generator.Parameters.ImageHeight.Pixels = 300f;
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            try
            {
                // Save the barcode as a PNG file.
                generator.Save(barcodePath, BarCodeImageFormat.Png);
                Console.WriteLine($"Barcode saved to: {barcodePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to generate barcode: {ex.Message}");
                return;
            }
        }

        // -------------------------------------------------
        // Verify that the barcode file exists before reading.
        // -------------------------------------------------
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Barcode file not found for recognition.");
            return;
        }

        // -------------------------------------------------
        // Read and decode the generated barcode using BarCodeReader.
        // -------------------------------------------------
        using (var reader = new BarCodeReader(barcodePath, DecodeType.DataMatrix))
        {
            try
            {
                var results = reader.ReadBarCodes();

                if (results != null && results.Length > 0)
                {
                    // Output each decoded result.
                    foreach (var result in results)
                    {
                        Console.WriteLine($"Decoded Text: {result.CodeText}");
                        Console.WriteLine($"Symbology: {result.CodeTypeName}");
                        Console.WriteLine($"Reading Quality: {result.ReadingQuality}");
                    }
                }
                else
                {
                    Console.WriteLine("No barcode detected. Consider using a higher DPI for better quality.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during barcode recognition: {ex.Message}");
                Console.WriteLine("Recommendation: increase DPI above 150 to reduce distortion.");
            }
        }
    }
}