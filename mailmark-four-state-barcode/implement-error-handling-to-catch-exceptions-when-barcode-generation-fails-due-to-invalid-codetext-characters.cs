// Title: ITF6 Barcode Generation with Error Handling
// Description: Demonstrates generating a valid ITF6 barcode and handling errors when the codetext contains invalid characters.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and image saving APIs. Typical scenarios include creating barcodes for packaging, inventory, and logistics, where developers need to validate codetext and gracefully handle generation failures.
// Prompt: Implement error handling to catch exceptions when barcode generation fails due to invalid Codetext characters.
// Tags: itf6, barcode generation, error handling, aspose.barcode, png, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a valid ITF6 barcode and demonstrates error handling
/// for invalid codetext using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Generates a valid barcode, then attempts to generate an invalid one and catches any exceptions.
    /// </summary>
    static void Main()
    {
        // Prepare output directory in the system temporary folder
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Define file paths for the generated images
        string validPath = Path.Combine(outputDir, "valid_itf6.png");
        string invalidPath = Path.Combine(outputDir, "invalid_itf6.png");

        // ------------------------------------------------------------
        // Generate a valid ITF6 barcode and save it as PNG
        // ------------------------------------------------------------
        using (var gen = new BarcodeGenerator(EncodeTypes.ITF6, "123456"))
        {
            // Do not throw on incorrect codetext (not needed for valid data)
            gen.Parameters.Barcode.ThrowExceptionWhenCodeTextIncorrect = false;
            gen.Save(validPath, BarCodeImageFormat.Png);
            Console.WriteLine($"Valid barcode saved to: {validPath}");
        }

        // ------------------------------------------------------------
        // Attempt to generate an ITF6 barcode with invalid characters
        // ------------------------------------------------------------
        using (var gen = new BarcodeGenerator(EncodeTypes.ITF6, "123456"))
        {
            // Enable exception throwing for invalid codetext
            gen.Parameters.Barcode.ThrowExceptionWhenCodeTextIncorrect = true;
            // Set an invalid codetext (ITF6 requires numeric characters only)
            gen.CodeText = "12AB";

            try
            {
                // Generate the barcode image in memory
                using (Bitmap bmp = gen.GenerateBarCodeImage())
                {
                    // Save the image; this line should not be reached for invalid data
                    bmp.Save(invalidPath, ImageFormat.Png);
                    Console.WriteLine($"Invalid barcode unexpectedly saved to: {invalidPath}");
                }
            }
            catch (Exception ex)
            {
                // Handle the expected exception and output the error message
                Console.WriteLine($"Error generating barcode with invalid codetext: {ex.Message}");
            }
        }
    }
}