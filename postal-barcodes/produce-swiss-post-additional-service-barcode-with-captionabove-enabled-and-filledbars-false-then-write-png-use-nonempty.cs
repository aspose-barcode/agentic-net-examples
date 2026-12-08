// Title: Generate Swiss Post Additional Service barcode with caption above
// Description: Demonstrates creating a Swiss Post Additional Service barcode, enabling a visible caption above the bars, disabling filled bars, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical use cases include creating postal service barcodes with custom captions for labeling and tracking. Developers often need to adjust visual properties such as bar fill, caption visibility, and image format when integrating barcode generation into .NET applications.
// Prompt: Produce a Swiss Post Additional Service barcode with CaptionAbove enabled and FilledBars false, then write PNG. Use a nonempty visible caption.
// Tags: swisspost, additionalservice, barcode, generation, png, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Swiss Post Additional Service barcode,
/// configures a visible caption above the bars, disables filled bars,
/// and saves the image as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the generated PNG image
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "SwissPostAdditionalService.png");

        // Ensure the output directory exists
        string outputDir = Path.GetDirectoryName(outputPath);
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Create a barcode generator for Swiss Post Parcel (Additional Service) with sample data "0327"
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, "0327"))
        {
            // Set basic barcode visual properties
            generator.Parameters.Barcode.XDimension.Pixels = 2;          // Width of a single bar
            generator.Parameters.Barcode.BarHeight.Pixels = 40;        // Height of the bars
            generator.Parameters.Barcode.FilledBars = false;           // Do not fill the bars

            // Configure the caption that appears above the barcode
            generator.Parameters.CaptionAbove.Visible = true;          // Make the caption visible
            generator.Parameters.CaptionAbove.Text = "AR";             // Non‑empty caption text
            generator.Parameters.CaptionAbove.Alignment = TextAlignment.Center;
            generator.Parameters.CaptionAbove.Font.FamilyName = "Arial";
            generator.Parameters.CaptionAbove.Font.Size.Point = 14f;
            generator.Parameters.CaptionAbove.TextColor = Aspose.Drawing.Color.Black;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}