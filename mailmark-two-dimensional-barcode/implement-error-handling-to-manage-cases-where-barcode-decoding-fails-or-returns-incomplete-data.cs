// Title: Barcode Generation, Invalid Input Handling, and Decoding with Error Management
// Description: Demonstrates generating a Code128 barcode, handling generation errors for an invalid ITF6 barcode, and decoding the barcode with comprehensive error handling.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes, BarCodeReader for decoding, and related settings such as checksum validation. Typical scenarios include creating barcodes for inventory, validating input data, and reading barcodes from images. Developers often need robust error handling to manage malformed inputs, missing files, or incomplete decoding results.
// Prompt: Implement error handling to manage cases where barcode decoding fails or returns incomplete data.
// Tags: barcode symbology, generation, recognition, error handling, code128, itf6, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates barcode generation, intentional error generation, and robust decoding with error handling using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, attempts an invalid generation, decodes the barcode, and cleans up resources.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for storing the barcode image
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "code128.png");

        // ------------------------------------------------------------
        // Generate a valid Code128 barcode and save it to a PNG file
        // ------------------------------------------------------------
        try
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
            {
                // Set the X-dimension (module width) in pixels
                generator.Parameters.Barcode.XDimension.Pixels = 2f;
                // Save the generated barcode image
                generator.Save(barcodePath, BarCodeImageFormat.Png);
                Console.WriteLine($"Barcode saved to {barcodePath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during barcode generation: {ex.Message}");
        }

        // -------------------------------------------------------------------------
        // Attempt to generate an invalid ITF6 barcode to demonstrate exception handling
        // -------------------------------------------------------------------------
        try
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.ITF6, "12")) // ITF6 expects 6 digits
            {
                // Force an exception when the code text does not meet the symbology requirements
                generator.Parameters.Barcode.ThrowExceptionWhenCodeTextIncorrect = true;
                // This call is expected to throw due to invalid input length
                generator.GenerateBarCodeImage();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Expected generation error: {ex.Message}");
        }

        // ------------------------------------------------------------
        // Decode the previously generated barcode with robust error handling
        // ------------------------------------------------------------
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Barcode image file not found.");
        }
        else
        {
            try
            {
                using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
                {
                    // Enable checksum validation for higher reliability
                    reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.On;

                    BarCodeResult[] results = null;
                    try
                    {
                        // Attempt to read all barcodes from the image
                        results = reader.ReadBarCodes();
                    }
                    catch (RecognitionAbortedException ex)
                    {
                        Console.WriteLine($"Recognition aborted: {ex.Message}");
                    }

                    // Evaluate the decoding outcome
                    if (results == null || results.Length == 0)
                    {
                        Console.WriteLine("No barcode detected or decoding failed.");
                    }
                    else
                    {
                        foreach (var result in results)
                        {
                            // Check for incomplete data (empty CodeText)
                            if (string.IsNullOrEmpty(result.CodeText))
                            {
                                Console.WriteLine("Decoded barcode has incomplete data (empty CodeText).");
                            }
                            else
                            {
                                Console.WriteLine($"Decoded CodeText: {result.CodeText}");
                            }

                            // Output additional barcode information
                            Console.WriteLine($"Code Type: {result.CodeTypeName}");
                            Console.WriteLine($"Reading Quality: {result.ReadingQuality}");
                        }
                    }
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Invalid image or decode type: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error during decoding: {ex.Message}");
            }
        }

        // -------------------------
        // Clean up temporary files
        // -------------------------
        try
        {
            Directory.Delete(tempFolder, true);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to delete temporary folder: {ex.Message}");
        }
    }
}