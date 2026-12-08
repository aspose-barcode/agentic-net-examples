// Title: Save barcode as TIFF with LZW compression
// Description: Demonstrates generating a Code128 barcode and saving it as a TIFF image using LZW compression to reduce file size.
// Category-Description: This example belongs to the Aspose.BarCode image generation and export category. It shows how to use BarcodeGenerator, Bitmap, and Aspose.Drawing imaging classes to create a barcode, select the TIFF encoder, and apply LZW compression. Developers working with barcode rendering often need to export barcodes to various image formats with specific compression settings for storage or transmission efficiency.
// Prompt: Save a barcode as a TIFF file with LZW compression enabled to reduce file size.
// Tags: barcode, code128, tiff, lzw compression, image export, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Generates a Code128 barcode and saves it as a TIFF image using LZW compression.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures TIFF compression, and writes the file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode_lzw.tiff");

        // Initialize the barcode generator with Code128 symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Generate the barcode image as a bitmap.
            using (Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                // Locate the TIFF image codec from the installed encoders.
                ImageCodecInfo tiffCodec = Array.Find(
                    ImageCodecInfo.GetImageEncoders(),
                    codec => codec.FormatID == ImageFormat.Tiff.Guid);

                // If the TIFF codec is unavailable, report and exit.
                if (tiffCodec == null)
                {
                    Console.WriteLine("TIFF codec not found.");
                    return;
                }

                // Set up encoder parameters to enable LZW compression.
                using (EncoderParameters encoderParams = new EncoderParameters(1))
                {
                    encoderParams.Param[0] = new EncoderParameter(
                        Encoder.Compression,
                        (long)EncoderValue.CompressionLZW);

                    // Save the bitmap to the specified path using the TIFF codec and compression settings.
                    bitmap.Save(outputPath, tiffCodec, encoderParams);
                }
            }
        }

        // Inform the user that the barcode has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}