// Title: Barcode Recognition with Timeout and Logging
// Description: Demonstrates generating a QR code, reading it with a 200 ms timeout, and logging results or timeout events.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator to create barcodes and BarCodeReader to decode them, highlighting how to configure a recognition timeout. Developers often need to process barcodes quickly and handle cases where decoding exceeds a time budget, making timeout handling essential for responsive applications.
// Prompt: Set a recognition timeout of 200 milliseconds and log any barcodes that exceed the limit.
// Tags: qr,barcode,recognition,timeout,logging,aspose.barcode,generation,reading

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a QR barcode, attempts to read it with a timeout,
/// and logs the outcome, including timeout exceptions.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Create a unique temporary folder for the demo files.
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // --------------------------------------------------------------------
        // Define the full path for the generated barcode image.
        // --------------------------------------------------------------------
        string barcodePath = Path.Combine(tempFolder, "sample.png");

        // --------------------------------------------------------------------
        // Generate a simple QR barcode and save it as a PNG file.
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "SampleBarcode"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Initialize a barcode reader with a 200 ms timeout.
        // --------------------------------------------------------------------
        using (var reader = new BarCodeReader(barcodePath, DecodeType.QR))
        {
            reader.Timeout = 200; // timeout in milliseconds

            try
            {
                // Attempt to read barcodes from the image.
                BarCodeResult[] results = reader.ReadBarCodes();

                // Log each successfully recognized barcode.
                foreach (BarCodeResult result in results)
                {
                    Console.WriteLine($"Found barcode: Type={result.CodeTypeName}, Text={result.CodeText}");
                }
            }
            catch (RecognitionAbortedException ex)
            {
                // Log timeout information when recognition exceeds the configured limit.
                Console.WriteLine($"Recognition aborted after {ex.ExecutionTime} ms (exceeded timeout).");
            }
        }

        // --------------------------------------------------------------------
        // Clean up temporary files and directories.
        // --------------------------------------------------------------------
        try
        {
            if (File.Exists(barcodePath))
                File.Delete(barcodePath);
            if (Directory.Exists(tempFolder))
                Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignored – cleanup failures should not affect program exit.
        }
    }
}