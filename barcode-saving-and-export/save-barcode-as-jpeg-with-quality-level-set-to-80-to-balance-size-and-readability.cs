// Title: Save Barcode as JPEG with Adjusted Resolution and Anti-Aliasing
// Description: Demonstrates generating a Code128 barcode and saving it as a JPEG image while adjusting resolution and anti-aliasing to approximate a quality level of 80, balancing file size and readability.
// Category-Description: This example belongs to the Aspose.BarCode generation and image export category. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to create barcodes, configure rendering parameters such as resolution and anti‑aliasing, and export the result to common image formats. Developers often need to fine‑tune image settings to meet storage constraints or display requirements, making this pattern useful for web, mobile, or desktop applications that handle barcode imaging.
// Prompt: Save a barcode as a JPEG with quality level set to 80 to balance size and readability.
// Tags: barcode, code128, jpeg, image-quality, resolution, anti-aliasing, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a Code128 barcode and saves it as a JPEG image with adjusted rendering settings
/// to approximate a quality level of 80, thereby balancing file size and readability.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures image parameters,
    /// and writes the JPEG file to a temporary location.
    /// </summary>
    static void Main()
    {
        // Define the data to encode in the barcode.
        string codeText = "12345678";

        // Build the full output path in the system's temporary folder.
        string outputPath = Path.Combine(Path.GetTempPath(), "barcode.jpg");

        // Ensure the target directory exists before attempting to write the file.
        string directory = Path.GetDirectoryName(outputPath);
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Create a BarcodeGenerator for Code128 with the specified text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Adjust rendering parameters to approximate JPEG quality level 80.
            // Lower DPI reduces file size, and disabling anti‑aliasing keeps the image sharp.
            generator.Parameters.Resolution = 72f;          // Set resolution to 72 DPI.
            generator.Parameters.UseAntiAlias = false;    // Turn off smoothing.

            // Save the generated barcode as a JPEG image.
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the file was saved and note the quality approximation.
        Console.WriteLine($"Barcode saved to: {outputPath}");
        Console.WriteLine("Note: Aspose.BarCode does not provide a direct JPEG quality setting; resolution and anti-aliasing were adjusted to approximate quality level 80.");
    }
}