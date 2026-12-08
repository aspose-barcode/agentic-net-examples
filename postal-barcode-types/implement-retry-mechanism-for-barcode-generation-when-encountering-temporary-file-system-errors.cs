// Title: Barcode generation with retry on temporary file system errors
// Description: Demonstrates how to generate a Code128 barcode image with a retry mechanism that handles transient I/O exceptions.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. It illustrates typical scenarios where developers need to create barcode images reliably, handling occasional file system errors such as locked files or insufficient permissions, and implementing retry logic to improve robustness.
// Prompt: Implement a retry mechanism for barcode generation when encountering temporary file system errors.
// Tags: barcode generation, retry, io exception, code128, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates barcode generation with retry logic for handling temporary file system errors.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode and reports success or failure.
    /// </summary>
    static void Main()
    {
        // Text to encode in the barcode
        string text = "Sample12345";

        // Create a temporary folder for the output image
        string outputFolder = Path.Combine(Path.GetTempPath(), "BarcodeRetryDemo");
        Directory.CreateDirectory(outputFolder);

        // Full path for the generated barcode image
        string outputPath = Path.Combine(outputFolder, "barcode.png");

        // Attempt to generate the barcode with up to 3 retries
        bool success = GenerateBarcodeWithRetry(text, outputPath, maxAttempts: 3);

        // Inform the user of the result
        Console.WriteLine(success
            ? $"Barcode generated successfully at: {outputPath}"
            : "Failed to generate barcode after retries.");
    }

    /// <summary>
    /// Generates a barcode image, retrying on temporary I/O errors.
    /// </summary>
    /// <param name="codeText">The text to encode in the barcode.</param>
    /// <param name="filePath">The file path where the barcode image will be saved.</param>
    /// <param name="maxAttempts">Maximum number of retry attempts.</param>
    /// <returns>True if the barcode was generated successfully; otherwise, false.</returns>
    static bool GenerateBarcodeWithRetry(string codeText, string filePath, int maxAttempts)
    {
        // Loop through the allowed number of attempts
        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                // Create a barcode generator for Code128 and save the image as PNG
                using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
                {
                    generator.Save(filePath, BarCodeImageFormat.Png);
                }

                // Generation succeeded; exit early
                return true;
            }
            catch (IOException ex)
            {
                // Log I/O errors which may be transient (e.g., file lock)
                Console.WriteLine($"Attempt {attempt} failed with I/O error: {ex.Message}");

                // If this was the last allowed attempt, inform the user
                if (attempt == maxAttempts)
                {
                    Console.WriteLine("No more retry attempts left.");
                }
            }
            catch (Exception ex)
            {
                // Log unexpected errors and abort further retries
                Console.WriteLine($"Attempt {attempt} failed with unexpected error: {ex.Message}");
                break;
            }
        }

        // All attempts failed
        return false;
    }
}