// Title: Deconvolution Test on JPEG-Compressed QR Barcodes
// Description: Demonstrates generating a QR barcode, compressing it to several JPEG quality levels, and using Aspose.BarCode deconvolution to evaluate scan reliability.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the BarcodeGenerator for creating barcodes, the BarCodeReader for decoding, and the QualitySettings/DeconvolutionMode APIs for improving read performance on low‑quality images. Developers often use these APIs to fine‑tune scanning of compressed or noisy images in batch processing or automated quality‑control pipelines.
// Prompt: Test deconvolution on heavily compressed JPEG images to determine optimal quality threshold for reliable scanning.
// Tags: qr, barcode, deconvolution, jpeg, quality, generation, recognition, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Executes a deconvolution test on JPEG‑compressed QR barcodes to find the minimum
/// quality level that still allows reliable scanning using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR code, saves it as JPEGs with
    /// different quality settings, and attempts to read each image using deconvolution.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // 1. Create a temporary working folder for generated JPEG files.
        // --------------------------------------------------------------------
        string workFolder = Path.Combine(Path.GetTempPath(), "DeconvTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workFolder);

        // --------------------------------------------------------------------
        // 2. Define barcode data and encoding type.
        // --------------------------------------------------------------------
        string codeText = "TestDeconvolution123";
        BaseEncodeType encodeType = EncodeTypes.QR;

        // --------------------------------------------------------------------
        // 3. Generate the base QR barcode image.
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(encodeType, codeText))
        {
            // Set a minimal X‑dimension for clearer rendering.
            generator.Parameters.Barcode.XDimension.Point = 2f;

            using (Bitmap baseBitmap = generator.GenerateBarCodeImage())
            {
                // ----------------------------------------------------------------
                // 4. Define JPEG quality levels to test and prepare the JPEG codec.
                // ----------------------------------------------------------------
                int[] jpegQualities = new int[] { 100, 80, 60, 40, 20, 10 };
                List<string> jpegFiles = new List<string>();

                ImageCodecInfo jpegCodec = Array.Find(ImageCodecInfo.GetImageEncoders(),
                    c => c.FormatID == ImageFormat.Jpeg.Guid);
                if (jpegCodec == null)
                {
                    Console.WriteLine("JPEG codec not found.");
                    return;
                }

                // ----------------------------------------------------------------
                // 5. Save the barcode image as JPEG files with the specified qualities.
                // ----------------------------------------------------------------
                foreach (int quality in jpegQualities)
                {
                    string jpegPath = Path.Combine(workFolder, $"barcode_q{quality}.jpg");
                    using (EncoderParameters encoderParams = new EncoderParameters(1))
                    {
                        encoderParams.Param[0] = new EncoderParameter(Encoder.Quality, (long)quality);
                        baseBitmap.Save(jpegPath, jpegCodec, encoderParams);
                    }
                    jpegFiles.Add(jpegPath);
                }

                // ----------------------------------------------------------------
                // 6. Prepare the decoder for QR codes.
                // ----------------------------------------------------------------
                BaseDecodeType decodeType = DecodeType.QR;

                // ----------------------------------------------------------------
                // 7. Attempt to read each JPEG file using high‑performance settings
                //    and fast deconvolution to simulate tough scanning conditions.
                // ----------------------------------------------------------------
                foreach (string filePath in jpegFiles)
                {
                    if (!File.Exists(filePath))
                    {
                        Console.WriteLine($"File not found: {filePath}");
                        continue;
                    }

                    try
                    {
                        using (var reader = new BarCodeReader(filePath, decodeType))
                        {
                            // Apply performance‑oriented quality settings.
                            reader.QualitySettings = QualitySettings.HighPerformance;
                            reader.QualitySettings.Deconvolution = DeconvolutionMode.Fast;
                            // Simulate low‑quality barcode conditions.
                            reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.Low;

                            BarCodeResult[] results = reader.ReadBarCodes();
                            bool success = results.Length > 0 && !string.IsNullOrEmpty(results[0].CodeText);
                            Console.WriteLine($"JPEG Quality {Path.GetFileNameWithoutExtension(filePath).Split('_')[1]}: {(success ? "Success" : "Failure")}");
                        }
                    }
                    catch (ArgumentException ex) when (ex.Message.Contains("Image loading failed"))
                    {
                        Console.WriteLine($"Failed to load image {Path.GetFileName(filePath)}: {ex.Message}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error processing {Path.GetFileName(filePath)}: {ex.Message}");
                    }
                }
            }
        }

        // --------------------------------------------------------------------
        // 8. Clean up the temporary working folder (optional).
        // --------------------------------------------------------------------
        try
        {
            Directory.Delete(workFolder, true);
        }
        catch
        {
            // Ignore any errors during cleanup.
        }
    }
}