// Title: Barcode generation with retry on transient save errors
// Description: Demonstrates how to generate a Code128 barcode image and retry saving when transient errors occur.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. It illustrates typical scenarios where developers need to handle intermittent I/O failures during barcode image saving, such as network shares or temporary file system issues, and implement a simple retry mechanism.
// Prompt: Implement a retry mechanism for barcode generation when transient errors occur during image saving.
// Tags: barcode, code128, retry, image-saving, aspnet, aspose.barcode, generation, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates barcode generation with a retry mechanism for transient save errors.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Sets up barcode data, ensures output directory, and invokes the retry logic.
    /// </summary>
    static void Main()
    {
        // Define the barcode text and the temporary output file path
        string codeText = "12345678";
        string outputPath = Path.Combine(Path.GetTempPath(), "RetryBarcode.png");

        // Ensure the target directory exists before attempting to save
        string directory = Path.GetDirectoryName(outputPath);
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Generate the barcode image with up to 3 retry attempts on failure
        GenerateBarcodeWithRetry(codeText, outputPath, maxAttempts: 3);
    }

    /// <summary>
    /// Generates a barcode image, retrying the save operation if an exception occurs.
    /// </summary>
    /// <param name="codeText">The text to encode in the barcode.</param>
    /// <param name="outputPath">The file path where the barcode image will be saved.</param>
    /// <param name="maxAttempts">Maximum number of retry attempts.</param>
    static void GenerateBarcodeWithRetry(string codeText, string outputPath, int maxAttempts)
    {
        // Loop through attempts until success or maxAttempts is reached
        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                // Create a BarcodeGenerator for Code128 with the provided text
                using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
                {
                    // Optional: configure additional generator settings here

                    // Save the barcode image in PNG format
                    generator.Save(outputPath, BarCodeImageFormat.Png);
                }

                // Log success and exit the retry loop
                Console.WriteLine($"Barcode saved successfully on attempt {attempt}: {outputPath}");
                break;
            }
            catch (Exception ex)
            {
                // Log the failure of the current attempt
                Console.WriteLine($"Attempt {attempt} failed: {ex.Message}");

                // If this was the final attempt, inform the user that generation failed
                if (attempt == maxAttempts)
                {
                    Console.WriteLine("All retry attempts exhausted. Barcode generation failed.");
                }
            }
        }
    }
}