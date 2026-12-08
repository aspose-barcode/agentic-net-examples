// Title: Barcode Generation with Retry Logic for Temporary IO Failures
// Description: Demonstrates how to generate a barcode image and save it to disk with retry logic that handles transient I/O exceptions.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, Bitmap, and image saving APIs. It shows typical scenarios where developers need to persist barcode images to the file system and must handle occasional I/O errors, such as file locks or network share hiccups, by retrying the operation a configurable number of times.
// Prompt: Implement retry logic for barcode generation when temporary IO exceptions occur while writing to disk.
// Tags: barcode generation, retry logic, io exception, code128, png, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates barcode generation with retry logic for handling temporary I/O exceptions.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that prepares the output folder and initiates barcode generation with retries.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo output
        string outputFolder = Path.Combine(Path.GetTempPath(), "BarcodeRetryDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        // Define the full path for the barcode image file
        string outputPath = Path.Combine(outputFolder, "barcode.png");

        // Barcode content and symbology
        string codeText = "12345678";
        BaseEncodeType encodeType = EncodeTypes.Code128;

        // Maximum number of retry attempts for transient I/O errors
        int maxAttempts = 3;

        // Generate the barcode image with retry handling
        GenerateBarcodeWithRetry(outputPath, codeText, encodeType, maxAttempts);
    }

    /// <summary>
    /// Generates a barcode image and saves it to the specified file path, retrying on temporary I/O exceptions.
    /// </summary>
    /// <param name="filePath">The full file path where the barcode image will be saved.</param>
    /// <param name="codeText">The text to encode in the barcode.</param>
    /// <param name="encodeType">The barcode symbology to use.</param>
    /// <param name="maxAttempts">Maximum number of retry attempts for I/O failures.</param>
    static void GenerateBarcodeWithRetry(string filePath, string codeText, BaseEncodeType encodeType, int maxAttempts)
    {
        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                // Initialize the barcode generator with the desired symbology and data
                var generator = new BarcodeGenerator(encodeType, codeText);

                // Generate the barcode image as a bitmap
                using (Bitmap bitmap = generator.GenerateBarCodeImage())
                {
                    // Write the bitmap to the target file using a file stream
                    using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                    {
                        bitmap.Save(fs, ImageFormat.Png);
                    }
                }

                Console.WriteLine($"Barcode saved successfully to '{filePath}' on attempt {attempt}.");
                break; // Success – exit the retry loop
            }
            catch (IOException ioEx)
            {
                // Log the I/O exception and continue retrying if attempts remain
                Console.WriteLine($"Attempt {attempt} failed with IO exception: {ioEx.Message}");
                if (attempt == maxAttempts)
                {
                    Console.WriteLine("All retry attempts exhausted. Barcode generation failed.");
                }
            }
            catch (Exception ex)
            {
                // Log unexpected exceptions and abort further retries
                Console.WriteLine($"Attempt {attempt} failed with unexpected exception: {ex.Message}");
                break;
            }
        }
    }
}