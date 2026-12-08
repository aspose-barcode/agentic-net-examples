// Title: Generate Swiss Post Parcel Additional Service Barcode with Metadata
// Description: Demonstrates how to create a Swiss Post Parcel barcode that encodes an additional service code and attaches a human‑readable service description as caption metadata.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It shows how to use BarcodeGenerator with EncodeTypes.SwissPostParcel to produce a barcode, customize its appearance, add caption metadata, and then verify the result using BarCodeReader. Developers working with postal services, logistics, or any scenario requiring Swiss Post Parcel barcodes will find this pattern useful for encoding service codes and displaying accompanying information.
// Prompt: Generate a Swiss Post Parcel additional service code barcode and attach the service description as metadata.
// Tags: swisspost, parcel, additional-service, barcode, generation, recognition, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Swiss Post Parcel additional service barcode
/// and reads it back to verify the encoded data.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, saves it, and decodes it for verification.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary output directory for the generated image
        string outputDir = Path.Combine(Path.GetTempPath(), "SwissPostAdditionalService");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Define the additional service code and its human‑readable description
        string serviceCode = "0327"; // Return receipt (AR)
        string serviceDescription = "AR";

        // Build the full file path for the PNG image
        string outputPath = Path.Combine(outputDir, "SwissPostAdditionalService.png");

        // Generate the Swiss Post Parcel additional service barcode
        using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, serviceCode))
        {
            // Configure barcode dimensions
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Parameters.Barcode.BarHeight.Pixels = 40f;

            // Suppress the default human‑readable code text
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Add the service description as a caption above the barcode
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Alignment = TextAlignment.Left;
            generator.Parameters.CaptionAbove.Text = serviceDescription;
            generator.Parameters.CaptionAbove.Font.Size.Pixels = 24f;
            generator.Parameters.CaptionAbove.Font.Style = Aspose.Drawing.FontStyle.Bold;

            // Save the generated barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Barcode saved to: {outputPath}");

        // Read back the barcode to verify that it was encoded correctly
        using (var reader = new BarCodeReader(outputPath, DecodeType.SwissPostParcel))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"Decoded Type: {result.CodeTypeName}");
                Console.WriteLine($"Decoded Text: {result.CodeText}");
            }
        }
    }
}