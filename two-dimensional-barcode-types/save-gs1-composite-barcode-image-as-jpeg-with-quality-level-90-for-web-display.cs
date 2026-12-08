// Title: Save GS1 Composite barcode as JPEG with quality 90
// Description: Demonstrates generating a GS1 Composite barcode and saving it as a JPEG image with a specified quality level suitable for web display.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, showcasing how to create GS1 Composite barcodes using BarcodeGenerator and customize output with Aspose.Drawing. Typical use cases include e‑commerce, logistics, and inventory systems where high‑quality web‑ready barcode images are required. Developers often need to adjust image format, compression quality, and barcode parameters to meet performance and visual standards.
// Prompt: Save GS1 Composite barcode image as JPEG with quality level 90 for web display.
// Tags: gs1 composite, barcode generation, jpeg, quality, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Generates a GS1 Composite barcode and saves it as a JPEG image with a quality setting of 90.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures image encoding, and writes the file to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the JPEG image
        string outputPath = Path.Combine(Environment.CurrentDirectory, "GS1Composite.jpg");

        // Ensure the target directory exists
        string directory = Path.GetDirectoryName(outputPath);
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Prepare GS1 Composite code text: linear part | 2D part
        string linearPart = "(01)01234567890128"; // valid GTIN‑14
        string twoDPart = "HelloWorld";
        string codeText = $"{linearPart}|{twoDPart}";

        // Initialize the barcode generator with GS1 Composite symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
        {
            // Configure barcode appearance and components
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_B;
            generator.Parameters.Barcode.GS1CompositeBar.AllowOnlyGS1Encoding = false;

            // Generate the barcode image as a bitmap
            using (Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                // Locate the JPEG codec from the installed image encoders
                ImageCodecInfo jpegCodec = Array.Find(
                    ImageCodecInfo.GetImageEncoders(),
                    c => c.FormatID == ImageFormat.Jpeg.Guid);

                if (jpegCodec == null)
                {
                    Console.WriteLine("JPEG codec not found.");
                    return;
                }

                // Set JPEG compression quality to 90 (range 0‑100)
                using (EncoderParameters encoderParams = new EncoderParameters(1))
                {
                    encoderParams.Param[0] = new EncoderParameter(Encoder.Quality, 90L);
                    // Save the bitmap using the selected codec and quality settings
                    bitmap.Save(outputPath, jpegCodec, encoderParams);
                }
            }
        }

        Console.WriteLine($"GS1 Composite barcode saved as JPEG with quality 90 at: {outputPath}");
    }
}