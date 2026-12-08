// Title: Decode Barcodes with Error Logging and Validation
// Description: Demonstrates generating a Code128 barcode, attempting to decode it together with a blank image, and logging both successful decodes and failures, including handling invalid code text.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes and BarCodeReader for decoding them. Typical scenarios include batch processing of images, validating barcode presence, and recording detailed results for downstream analysis. Developers often need to handle missing or unreadable barcodes, verify decoded text, and persist logs for audit or troubleshooting.
// Prompt: Handle decoding failures by checking BarCodeReader.IsCodeTextValid and recording error details to a log file.
// Tags: code128, barcode, decoding, log, barcodereader, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates barcode generation, decoding, and detailed logging of results and errors.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, attempts to decode it along with a blank image,
    /// and writes a log file describing successes and failures.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for all demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "DecodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the barcode image, a blank image, and the log file
        string barcodePath = Path.Combine(tempFolder, "sample.png");
        string blankPath = Path.Combine(tempFolder, "blank.png");
        string logPath = Path.Combine(tempFolder, "decode_log.txt");

        // -------------------------------------------------
        // Generate a simple Code128 barcode and save it as PNG
        // -------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Aspose123"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // -------------------------------------------------
        // Create a blank image (contains no barcode) for negative testing
        // -------------------------------------------------
        using (var bmp = new Bitmap(200, 200))
        {
            bmp.Save(blankPath, ImageFormat.Png);
        }

        // List of image files that will be processed by the decoder
        var filesToDecode = new[] { barcodePath, blankPath };

        // Prepare decode type to include all supported barcode symbologies
        BaseDecodeType decodeType = DecodeType.AllSupportedTypes;

        // -------------------------------------------------
        // Iterate over each file, attempt decoding, and log outcomes
        // -------------------------------------------------
        foreach (var file in filesToDecode)
        {
            // Verify that the file exists before attempting to read it
            if (!File.Exists(file))
            {
                File.AppendAllText(logPath, $"File not found: {file}{Environment.NewLine}");
                continue;
            }

            try
            {
                // Initialize the barcode reader for the current file
                using (var reader = new BarCodeReader(file, decodeType))
                {
                    // Perform the decoding operation
                    var results = reader.ReadBarCodes();

                    // No barcodes detected – log the situation
                    if (results.Length == 0)
                    {
                        File.AppendAllText(logPath, $"No barcode detected in file: {Path.GetFileName(file)}{Environment.NewLine}");
                        continue;
                    }

                    // Process each detected barcode result
                    foreach (var result in results)
                    {
                        // Check whether the decoded text is valid (non‑empty)
                        if (string.IsNullOrEmpty(result.CodeText))
                        {
                            // Record decoding failure details
                            File.AppendAllText(logPath,
                                $"Decoding failure in file: {Path.GetFileName(file)} - Empty CodeText. Symbology: {result.CodeTypeName}{Environment.NewLine}");
                        }
                        else
                        {
                            // Record successful decode information
                            File.AppendAllText(logPath,
                                $"Decoded successfully from file: {Path.GetFileName(file)} - Type: {result.CodeTypeName}, Text: {result.CodeText}{Environment.NewLine}");
                        }
                    }
                }
            }
            catch (ArgumentException ex) // Handles image loading failures or unsupported formats
            {
                File.AppendAllText(logPath,
                    $"Error loading file {Path.GetFileName(file)}: {ex.Message}{Environment.NewLine}");
            }
            catch (Exception ex) // Handles any other unexpected errors
            {
                File.AppendAllText(logPath,
                    $"Unexpected error processing file {Path.GetFileName(file)}: {ex.Message}{Environment.NewLine}");
            }
        }

        // Inform the user where the log file has been written
        Console.WriteLine($"Decoding log written to: {logPath}");
    }
}