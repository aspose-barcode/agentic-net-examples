// Title: Generate Swiss Post International Mail Barcode and Export as PNG
// Description: Demonstrates how to create a Swiss Post International Mail barcode without providing a checksum, set the X‑dimension to 2 pixels, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It shows how to use the BarcodeGenerator class with EncodeTypes.SwissPostParcel, configure barcode parameters such as XDimension, and export the barcode to common image formats. Developers working with postal symbologies often need to generate barcodes for mailing labels, customize size, and produce image files for integration with printing workflows.
// Prompt: Generate a Swiss Post International Mail barcode without checksum, set XDimension.Pixels 2, and export PNG.
// Tags: barcode, swisspost, internationalmail, generation, xdimension, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a Swiss Post International Mail barcode,
/// configures its X‑dimension, and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Creates the output folder, generates the barcode, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        try
        {
            // Determine and create the output directory relative to the current working folder.
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);

            // Full path for the resulting PNG image.
            string outputPath = Path.Combine(outputDir, "SwissPostInternationalMail.png");

            // Initialize the barcode generator for Swiss Post Parcel (International Mail) without an explicit checksum.
            // The library automatically calculates and appends the checksum.
            using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, "RM99960501CH"))
            {
                // Set the X‑dimension (module width) to 2 pixels.
                generator.Parameters.Barcode.XDimension.Pixels = 2f;

                // Save the generated barcode as a PNG image.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the barcode image has been saved.
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during generation or file operations.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}