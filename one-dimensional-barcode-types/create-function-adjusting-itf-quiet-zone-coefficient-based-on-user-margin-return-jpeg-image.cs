// Title: Adjust ITF14 Barcode Quiet Zone Coefficient and Save as JPEG
// Description: Demonstrates how to set the quiet zone coefficient for an ITF14 barcode and generate a JPEG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes.ITF14, and image export options. Developers often need to customize barcode appearance—such as quiet zone size—to meet printing standards or layout requirements. The code illustrates creating a barcode, modifying its ITF-specific parameters, and retrieving the result as a JPEG byte array.
// Prompt: Create function adjusting ITF quiet zone coefficient based on user margin, return JPEG image.
// Tags: itf14, barcode, quiet zone, jpeg, aspose.barcode, generation, image format

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates adjusting the quiet zone coefficient of an ITF14 barcode and saving it as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates an ITF14 barcode with a custom quiet zone and writes the JPEG to disk.
    /// </summary>
    static void Main()
    {
        // Define the quiet zone coefficient to be applied (e.g., 20)
        int quietZoneCoef = 20;

        // Sample ITF14 code text (14 digits)
        string codeText = "12345678901231";

        // Generate the barcode image as a JPEG byte array
        byte[] jpegData = GenerateITFBarcode(quietZoneCoef, codeText);

        // Determine the output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ITF_QuietZone.jpg");

        // Write the JPEG data to the file system
        File.WriteAllBytes(outputPath, jpegData);

        // Inform the user where the file was saved
        Console.WriteLine($"ITF barcode saved to: {outputPath}");
    }

    /// <summary>
    /// Creates an ITF14 barcode with the specified quiet zone coefficient and returns the image as a JPEG byte array.
    /// </summary>
    /// <param name="quietZoneCoef">The quiet zone coefficient to apply to the barcode.</param>
    /// <param name="codeText">The 14‑digit code text for the ITF barcode.</param>
    /// <returns>Byte array containing the JPEG representation of the barcode.</returns>
    static byte[] GenerateITFBarcode(int quietZoneCoef, string codeText)
    {
        // Initialize the barcode generator for ITF14 with the provided code text
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF14, codeText))
        {
            // Apply the custom quiet zone coefficient
            generator.Parameters.Barcode.ITF.QuietZoneCoef = quietZoneCoef;

            // Save the generated barcode to a memory stream in JPEG format
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Jpeg);
                // Return the JPEG data as a byte array
                return ms.ToArray();
            }
        }
    }
}