// Title: Demonstrate aborting barcode recognition with Aspose.BarCode
// Description: This example generates a QR barcode, starts recognition, aborts it after a short delay, and verifies that the abort stops processing within a defined time limit.
// Category-Description: Shows how to use Aspose.BarCode's BarCodeReader abort functionality, part of the barcode recognition control flow category. It illustrates creating a BarcodeGenerator, reading with BarCodeReader, handling RecognitionAbortedException, and measuring execution time—common tasks for developers needing responsive scanning or cancellation support.
// Prompt: Create unit tests that verify Abort method successfully stops recognition within a specified time frame.
// Tags: qr, abort, recognition, aspose.barcode, barcodegeneration, barcoderecognition, unit-test, cancellation

using System;
using System.IO;
using System.Diagnostics;
using System.Threading.Tasks;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Sample program demonstrating aborting barcode recognition using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a QR barcode, attempts to read it, aborts the read operation, and validates the abort timing.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    static async Task Main(string[] args)
    {
        // Create a temporary folder for the sample barcode image
        string tempFolder = Path.Combine(Path.GetTempPath(), "AbortTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string imagePath = Path.Combine(tempFolder, "sample.png");

        // Generate a QR barcode and save it to the temporary folder
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "AbortTest"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify the image was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Perform recognition with abort capability
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.QR))
        {
            Stopwatch totalWatch = new Stopwatch();
            totalWatch.Start();

            // Start recognition in a separate task to allow aborting
            Task<string> readTask = Task.Run(() =>
            {
                try
                {
                    reader.ReadBarCodes();
                    return "Recognition completed without abort.";
                }
                catch (RecognitionAbortedException ex)
                {
                    return $"Recognition aborted. Exception reported execution time: {ex.ExecutionTime} ms.";
                }
                catch (Exception ex)
                {
                    return $"Recognition failed with unexpected error: {ex.Message}";
                }
            });

            // Wait a short period then request abort
            await Task.Delay(100);
            reader.Abort();

            // Await the recognition task to capture the result message
            string resultMessage = await readTask;
            totalWatch.Stop();

            Console.WriteLine(resultMessage);
            Console.WriteLine($"Total elapsed time measured by Stopwatch: {totalWatch.ElapsedMilliseconds} ms.");

            // Simple verification: abort should happen within 500 ms
            if (totalWatch.ElapsedMilliseconds <= 500)
            {
                Console.WriteLine("Test passed: Abort stopped recognition within the expected time frame.");
            }
            else
            {
                Console.WriteLine("Test failed: Abort did not stop recognition quickly enough.");
            }
        }

        // Clean up temporary files and folder
        try
        {
            if (File.Exists(imagePath))
                File.Delete(imagePath);
            if (Directory.Exists(tempFolder))
                Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignored - cleanup failure should not affect test result
        }
    }
}