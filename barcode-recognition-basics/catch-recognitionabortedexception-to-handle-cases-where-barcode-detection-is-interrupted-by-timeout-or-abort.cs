// Title: Handle RecognitionAbortedException during QR barcode detection with low timeout
// Description: Demonstrates generating a QR code, then attempting to read it with an intentionally short timeout to trigger a RecognitionAbortedException, showing how to catch and handle the exception.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator to create a barcode image and BarCodeReader to decode it. Typical scenarios include creating QR codes for URLs and scanning them in applications where time‑critical processing may require handling aborts or timeouts. Developers often need to manage RecognitionAbortedException when a read operation is interrupted.
// Prompt: Catch RecognitionAbortedException to handle cases where barcode detection is interrupted by timeout or abort.
// Tags: qr, barcode, recognitionabortedexception, timeout, generation, reading, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Sample program that generates a QR barcode, attempts to read it with an extremely low timeout,
/// and demonstrates handling of <see cref="RecognitionAbortedException"/> when the read operation is aborted.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // ----------------------------------------------------------------------
        // 1. Prepare a temporary folder to store the generated barcode image.
        // ----------------------------------------------------------------------
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string barcodePath = Path.Combine(tempDir, "sample_qr.png");

        // ----------------------------------------------------------------------
        // 2. Generate a QR barcode image containing a sample URL.
        // ----------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "https://example.com"))
        {
            // Save the barcode as a PNG file.
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // ----------------------------------------------------------------------
        // 3. Attempt to read the barcode with an intentionally low timeout
        //    to provoke a RecognitionAbortedException.
        // ----------------------------------------------------------------------
        using (var reader = new BarCodeReader(barcodePath, DecodeType.QR))
        {
            // Set timeout to 1 millisecond (insufficient for normal processing).
            reader.Timeout = 1;

            try
            {
                // Perform the read operation.
                BarCodeResult[] results = reader.ReadBarCodes();
                Console.WriteLine($"Barcodes found: {results.Length}");

                // Output details of each detected barcode.
                foreach (var result in results)
                {
                    Console.WriteLine($"Type: {result.CodeTypeName}, Text: {result.CodeText}");
                }
            }
            catch (RecognitionAbortedException ex)
            {
                // Handle the specific case where recognition was aborted due to timeout.
                Console.WriteLine($"Recognition aborted after {ex.ExecutionTime} ms: {ex.Message}");
            }
            catch (Exception ex)
            {
                // Handle any other unexpected errors.
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
        }

        // ----------------------------------------------------------------------
        // 4. Clean up temporary files and directories.
        // ----------------------------------------------------------------------
        try
        {
            if (File.Exists(barcodePath))
                File.Delete(barcodePath);
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, true);
        }
        catch
        {
            // Ignored – cleanup failures should not affect program exit.
        }
    }
}