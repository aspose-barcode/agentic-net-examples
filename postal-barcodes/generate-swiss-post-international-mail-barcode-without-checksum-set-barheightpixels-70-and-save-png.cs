// Title: Generate Swiss Post International Mail Barcode without Checksum
// Description: Creates a Swiss Post International Mail barcode (SwissPostParcel) without a checksum, sets the bar height to 70 pixels, and saves it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, demonstrating how to configure barcode parameters such as bar height and checksum settings using the BarcodeGenerator class. Typical use cases include creating postal barcodes for shipping labels, where specific symbology settings are required. Developers often need to customize dimensions and enable or disable checksums for compliance with postal standards.
// Prompt: Generate a Swiss Post International Mail barcode without checksum, set BarHeight.Pixels 70, and save PNG.
// Tags: barcode generation, swisspost, internationalmail, checksum, png, aspose.barcode, barheight

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a Swiss Post International Mail barcode without a checksum,
/// configuring its bar height, and saving the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and handles any generation errors.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        string outputPath = "SwissPostInternationalMail_NoChecksum.png";

        try
        {
            // Initialize the barcode generator with the SwissPostParcel symbology and data.
            using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, "RM99960501CH"))
            {
                // Set the bar height to 70 pixels.
                generator.Parameters.Barcode.BarHeight.Pixels = 70f;

                // Disable checksum generation for this barcode.
                generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.No;

                // Save the generated barcode as a PNG image.
                generator.Save(outputPath, BarCodeImageFormat.Png);

                // Inform the user that the barcode was saved successfully.
                Console.WriteLine($"Barcode saved to {outputPath}");
            }
        }
        catch (BarCodeException ex)
        {
            // Output any errors that occurred during barcode generation.
            Console.WriteLine($"Failed to generate barcode without checksum: {ex.Message}");
        }
    }
}