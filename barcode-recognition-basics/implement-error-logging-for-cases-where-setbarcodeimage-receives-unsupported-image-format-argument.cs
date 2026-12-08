// Title: Demonstrate error logging for unsupported barcode image formats
// Description: Shows how to handle exceptions when SetBarCodeImage receives a file that is not a supported image format, logging the error to a file.
// Category-Description: This example belongs to the Aspose.BarCode image handling category, illustrating the use of BarCodeReader and its SetBarCodeImage method to load images for barcode recognition. Developers often need to validate image inputs and gracefully handle unsupported formats, typically by catching exceptions and recording diagnostic information. The snippet demonstrates best‑practice error logging for such scenarios.
// Prompt: Implement error logging for cases where SetBarCodeImage receives an unsupported image format argument.
// Tags: barcode symbology, error handling, image format, setbarcodeimage, logging, aspose.barcode, barcodereader

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that attempts to read a barcode from an unsupported image file
/// and logs any errors that occur during the operation.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a temporary non‑image file,
    /// tries to set it as a barcode image, and logs any exceptions to a file.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary file with an unsupported image format (e.g., .txt)
        string tempFilePath = Path.Combine(Path.GetTempPath(), "unsupported_image.txt");
        try
        {
            File.WriteAllText(tempFilePath, "This is not an image file.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to create temporary file: {ex.Message}");
            return;
        }

        // Define the path for the error log file
        string logFilePath = Path.Combine(Path.GetTempPath(), "SetBarCodeImageErrorLog.txt");

        // Use BarCodeReader to attempt loading the unsupported file as a barcode image
        using (BarCodeReader reader = new BarCodeReader())
        {
            try
            {
                // This call is expected to throw for an unsupported format
                reader.SetBarCodeImage(tempFilePath);

                // Attempt to read barcodes; will not be reached if an exception occurs above
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                }
            }
            catch (Exception ex)
            {
                // Build a detailed log entry with timestamp and error information
                string logMessage = $"[{DateTime.Now}] Error reading barcode from '{tempFilePath}': {ex.Message}{Environment.NewLine}";
                Console.WriteLine(logMessage);

                // Append the log entry to the designated log file; ignore failures to avoid crashing
                try
                {
                    File.AppendAllText(logFilePath, logMessage);
                }
                catch
                {
                    // Suppress any logging errors
                }
            }
        }

        // Clean up the temporary file created for the test
        try
        {
            if (File.Exists(tempFilePath))
                File.Delete(tempFilePath);
        }
        catch
        {
            // Ignore cleanup errors
        }

        Console.WriteLine("Program completed.");
    }
}