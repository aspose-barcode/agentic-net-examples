// Title: Generate Swiss Post Parcel Domestic Barcode and Save as TIFF
// Description: Creates an 18‑digit Swiss Post Parcel domestic barcode (starting with 98) and saves it as a TIFF image file.
// Category-Description: This example demonstrates how to use Aspose.BarCode for .NET to generate a Swiss Post Parcel domestic barcode. It showcases the BarcodeGenerator class with EncodeTypes.SwissPostParcel, configuring barcode dimensions, and exporting the result to a TIFF image. Developers working with postal barcode standards often need to produce printable barcodes for shipping labels, and this snippet provides a quick reference for that common scenario.
// Prompt: Generate a Swiss Post Parcel domestic barcode using an 18‑digit code starting with 98 and output TIFF.
// Tags: barcode, swisspost, parcel, domestic, tiff, generation, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of a Swiss Post Parcel domestic barcode and saving it as a TIFF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes it to disk.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output TIFF file in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "SwissPostDomestic.tif");

        // 18‑digit barcode data; must start with "98" for Swiss Post Parcel domestic codes.
        string code18Digit = "983412345612345678";

        try
        {
            // Initialize the barcode generator with the Swiss Post Parcel symbology and the data string.
            using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, code18Digit))
            {
                // Set the X-dimension (module width) to 2 pixels.
                generator.Parameters.Barcode.XDimension.Pixels = 2f;

                // Set the barcode height to 40 pixels.
                generator.Parameters.Barcode.BarHeight.Pixels = 40f;

                // Save the generated barcode as a TIFF image to the specified path.
                generator.Save(outputPath, BarCodeImageFormat.Tiff);
            }

            // Inform the user that the barcode was saved successfully.
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during generation or saving.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}