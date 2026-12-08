// Title: Configure Deconvolution for QR Code Recognition in JPEG Images
// Description: Demonstrates generating a QR code, saving it as a JPEG, and reading it using deconvolution and high-quality settings to improve recognition of blurred images.
// Category-Description: This example belongs to the Aspose.BarCode image processing and barcode recognition category. It showcases the use of BarcodeGenerator for creating barcodes, BarCodeReader for decoding, and QualitySettings for adjusting deconvolution and barcode quality. Developers often need to fine‑tune these settings when working with low‑resolution or blurred images to achieve reliable detection.
// Prompt: Configure deconvolution parameters to improve recognition of blurred QR codes in JPEG files.
// Tags: qr code, deconvolution, barcode recognition, jpeg, aspose.barcode, qualitysettings, image processing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a QR code, saves it as a JPEG, and reads it back
/// using deconvolution and high barcode quality settings to enhance detection of blurred images.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR code, writes it to a memory stream as JPEG,
    /// then decodes it with deconvolution and high-quality settings.
    /// </summary>
    static void Main()
    {
        // Create a QR code generator with the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "https://example.com"))
        {
            // Set QR error correction level to Medium (Level M)
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;

            // Save the generated QR code to a memory stream in JPEG format
            using (var imageStream = new MemoryStream())
            {
                generator.Save(imageStream, BarCodeImageFormat.Jpeg);
                // Reset stream position to the beginning for reading
                imageStream.Position = 0;

                // Initialize a barcode reader for QR codes using the JPEG stream
                BaseDecodeType decodeType = DecodeType.QR;
                using (var reader = new BarCodeReader(imageStream, decodeType))
                {
                    // Configure deconvolution to Fast mode and set barcode quality to High
                    reader.QualitySettings.Deconvolution = DeconvolutionMode.Fast;
                    reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.High;

                    // Attempt to read barcodes from the image
                    var results = reader.ReadBarCodes();

                    // Output the decoding results
                    if (results.Length > 0)
                    {
                        foreach (var result in results)
                        {
                            Console.WriteLine($"Decoded text: {result.CodeText}");
                            Console.WriteLine($"Symbology: {result.CodeTypeName}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("No barcode detected.");
                    }
                }
            }
        }
    }
}