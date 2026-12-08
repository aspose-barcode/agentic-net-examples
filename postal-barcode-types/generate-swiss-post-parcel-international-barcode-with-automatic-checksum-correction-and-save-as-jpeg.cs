// Title: Generate Swiss Post Parcel barcode with auto checksum and save as JPEG
// Description: Demonstrates creating a Swiss Post Parcel (international) barcode, letting the library auto‑correct an incorrect checksum, and saving the result as a JPEG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use BarcodeGenerator with EncodeTypes.SwissPostParcel. It shows setting barcode parameters such as X‑dimension and bar height, handling checksum validation, and exporting to common image formats. Developers working with postal symbologies often need to generate printable barcodes for mailing labels, and this snippet provides a quick reference for those tasks.
// Prompt: Generate a Swiss Post Parcel international barcode with automatic checksum correction and save as JPEG.
// Tags: swisspost, parcel, barcode, generation, checksum, jpeg, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Swiss Post Parcel barcode, automatically corrects an invalid checksum,
/// and saves the image as a JPEG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "SwissPostInternationalMail.jpg");

        // Sample Swiss Post International Mail code (checksum will be auto‑corrected if needed)
        // The checksum part is intentionally wrong to demonstrate automatic correction.
        string codeText = "RM999605017CH";

        // Create a BarcodeGenerator for the Swiss Post Parcel symbology with the provided code text
        using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, codeText))
        {
            // Allow the generator to auto‑correct an incorrect checksum instead of throwing an exception
            generator.Parameters.Barcode.ThrowExceptionWhenCodeTextIncorrect = false;

            // Configure visual appearance: set X‑dimension (module width) and bar height in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            generator.Parameters.Barcode.BarHeight.Pixels = 40;

            // Save the generated barcode image as a JPEG file
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"Swiss Post International barcode saved to: {outputPath}");
    }
}