// Title: Abort Barcode Recognition from a Separate Thread
// Description: Demonstrates how to abort an ongoing barcode recognition operation using the Abort method from another thread.
// Category-Description: This example belongs to the Aspose.BarCode recognition category, showcasing the BarCodeReader class for decoding barcodes. It illustrates a common scenario where a long‑running recognition task must be cancelled promptly, using multithreading and the Abort method. Developers working with real‑time scanning, batch processing, or UI‑responsive applications often need to stop recognition based on user input or timeout conditions.
// Prompt: Call Abort method from a separate thread while recognition is running to stop the operation immediately.
// Tags: barcode recognition, abort, multithreading, aspose.barcode, qr, csharp

using System;
using System.IO;
using System.Threading;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that generates a QR barcode, starts recognition on a background thread,
/// and aborts the operation from another thread to demonstrate immediate cancellation.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for the sample barcode image
        string tempFolder = Path.Combine(Path.GetTempPath(), "AbortDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "sample.png");

        // Generate a simple QR barcode image and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample Text"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the image was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Initialize the reader for the generated image (QR decoding)
        using (var reader = new BarCodeReader(barcodePath, DecodeType.QR))
        {
            // Thread that performs barcode recognition
            Thread readThread = new Thread(() =>
            {
                try
                {
                    // Start the recognition process (blocks until completed or aborted)
                    reader.ReadBarCodes();

                    // Output results if recognition completes normally
                    Console.WriteLine($"Recognition completed. Found count: {reader.FoundCount}");
                    foreach (BarCodeResult result in reader.FoundBarCodes)
                    {
                        Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                    }
                }
                catch (RecognitionAbortedException ex)
                {
                    // Expected path when Abort is called from another thread
                    Console.WriteLine($"Recognition aborted: {ex.Message}");
                }
                catch (Exception ex)
                {
                    // Handle any unexpected errors during recognition
                    Console.WriteLine($"Error during recognition: {ex.Message}");
                }
            });

            // Thread that aborts the recognition after a short delay
            Thread abortThread = new Thread(() =>
            {
                // Ensure the read operation has started before aborting
                Thread.Sleep(100);
                Console.WriteLine("Calling Abort on the reader...");
                reader.Abort();
            });

            // Start both threads concurrently
            readThread.Start();
            abortThread.Start();

            // Wait for both threads to finish before disposing the reader
            readThread.Join();
            abortThread.Join();
        }

        // Clean up temporary files and directory
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignored – cleanup failure should not affect program outcome
        }
    }
}