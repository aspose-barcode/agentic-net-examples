// Title: Barcode reading with quality‑based retry mechanism
// Description: Demonstrates how to read a barcode image and retry with higher quality settings when the initial read reports no quality.
// Category-Description: This example belongs to the Aspose.BarCode reading category, showcasing the BarCodeReader class combined with QualitySettings. It illustrates a common scenario where developers need to improve barcode detection reliability by adjusting reading quality on subsequent attempts. Typical use cases include batch processing of scanned images where initial reads may fail due to low image quality.
// Prompt: Implement a retry mechanism that re‑reads a barcode image when ReadingQuality is reported as None.
// Tags: barcode, reading, quality, retry, aspose.barcode, barcodereader

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that reads a barcode from an image file and retries with higher
/// quality settings if the reading quality is reported as None (0).
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Accepts an optional image path argument,
    /// validates the file, and attempts to read the barcode up to three times
    /// with increasing quality presets.
    /// </summary>
    /// <param name="args">Command‑line arguments; the first argument can be the image file path.</param>
    static void Main(string[] args)
    {
        // Determine the image path: use the first argument if provided, otherwise default to "barcode.png".
        string imagePath = args.Length > 0 ? args[0] : "barcode.png";

        // Verify that the specified file exists before attempting to read.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"File not found: {imagePath}");
            return;
        }

        const int maxAttempts = 3;                         // Maximum number of retry attempts.
        BaseDecodeType decodeType = DecodeType.AllSupportedTypes; // Allow detection of any supported barcode type.
        BarCodeResult[] results = null;                    // Holds the results of each read operation.

        // Loop through the allowed number of attempts, adjusting quality settings each time.
        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            using (BarCodeReader reader = new BarCodeReader(imagePath, decodeType))
            {
                // Set the quality preset based on the current attempt number.
                switch (attempt)
                {
                    case 1:
                        reader.QualitySettings = QualitySettings.HighPerformance;
                        break;
                    case 2:
                        reader.QualitySettings = QualitySettings.HighQuality;
                        break;
                    case 3:
                        reader.QualitySettings = QualitySettings.MaxQuality;
                        break;
                }

                // Perform the barcode reading operation.
                results = reader.ReadBarCodes();

                bool anyNoneQuality = false; // Tracks whether any result reported ReadingQuality == None (0).

                // Iterate over each detected barcode and output its details.
                foreach (BarCodeResult result in results)
                {
                    Console.WriteLine($"Attempt {attempt}: Type={result.CodeTypeName}, Text={result.CodeText}, ReadingQuality={result.ReadingQuality}");
                    if (result.ReadingQuality == 0) // 0 corresponds to ReadingQuality.None.
                    {
                        anyNoneQuality = true;
                    }
                }

                // If no result has None quality and at least one barcode was found, exit the retry loop.
                if (!anyNoneQuality && results.Length > 0)
                {
                    Console.WriteLine("Barcode read successfully with acceptable quality.");
                    break;
                }
                // If this was the final attempt, inform the user that the maximum attempts were reached.
                else if (attempt == maxAttempts)
                {
                    Console.WriteLine("Maximum attempts reached; reading quality remains None.");
                }
            }
        }
    }
}