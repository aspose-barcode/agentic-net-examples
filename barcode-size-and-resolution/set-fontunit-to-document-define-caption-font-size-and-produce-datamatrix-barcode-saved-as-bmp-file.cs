// Title: Generate DataMatrix barcode with caption and save as BMP
// Description: Demonstrates how to create a DataMatrix barcode, add a caption above it, set the caption font size using Document units, and save the result as a BMP image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical scenarios include adding human‑readable captions, configuring font measurements (e.g., Document units), and exporting barcodes to various image formats. Developers working with barcode creation often need to customize appearance and output for reports, labels, or UI components.
// Prompt: Set FontUnit to Document, define caption font size, and produce DataMatrix barcode saved as BMP file.
// Tags: datamatrix, caption, fontunit, document, bmp, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DataMatrix barcode with a caption,
/// sets the caption font size using Document units, and saves the image as BMP.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures caption settings,
    /// and writes the output file to the current directory.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output BMP file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrixCaption.bmp");

        try
        {
            // Initialize the barcode generator for a DataMatrix symbology with the value "ASPOSE".
            using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "ASPOSE"))
            {
                // Enable the caption and place it above the barcode.
                generator.Parameters.CaptionAbove.Visible = true;

                // Set the caption text that will appear above the barcode.
                generator.Parameters.CaptionAbove.Text = "Sample Caption";

                // Define the caption font size using Document units (12 points).
                generator.Parameters.CaptionAbove.Font.Size.Document = 12f;

                // Render the barcode and save it as a BMP image to the specified path.
                generator.Save(outputPath, BarCodeImageFormat.Bmp);
            }

            // Inform the user where the barcode image has been saved.
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}