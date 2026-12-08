// Title: Batch decode Mailmark barcodes from Base64 strings
// Description: Demonstrates generating Mailmark 4‑state barcodes, encoding them as Base64, then decoding the images in a batch and aggregating the results.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the ComplexBarcodeGenerator for creating Mailmark barcodes, the BarCodeReader for decoding, and the ComplexCodetextReader for parsing Mailmark codetext. Typical use cases include bulk processing of scanned mail items, automated verification of Mailmark data, and integration into mail‑handling workflows where developers need to generate, transmit, and later decode barcode information programmatically.
// Prompt: Perform batch decoding of Mailmark barcodes from a collection of base64 strings and aggregate results.
// Tags: mailmark, barcode, batch decoding, base64, aspnet, aspose.barcode, complexbarcode, codetext parsing

using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates batch generation, Base64 encoding, decoding, and aggregation of Mailmark barcodes.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates sample Mailmark barcodes, encodes them to Base64, decodes them back, and aggregates the parsed results.
    /// </summary>
    static void Main()
    {
        // Step 1: Generate sample Mailmark 4‑state barcodes and collect their Base64 strings
        List<string> base64Barcodes = new List<string>();
        for (int i = 0; i < 3; i++)
        {
            // Create distinct MailmarkCodetext for each barcode
            MailmarkCodetext mailmark = new MailmarkCodetext
            {
                Format = 4,
                VersionID = 1,
                Class = "0",
                SupplychainID = 384224,
                ItemID = 16563762 + i, // vary ItemID to make each barcode unique
                DestinationPostCodePlusDPS = "EF61AH8T "
            };

            // Generate barcode image into a MemoryStream
            using (var generator = new ComplexBarcodeGenerator(mailmark))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Parameters.Barcode.BarHeight.Pixels = 50;

                using (var ms = new MemoryStream())
                {
                    generator.Save(ms, BarCodeImageFormat.Png);
                    string base64 = Convert.ToBase64String(ms.ToArray());
                    base64Barcodes.Add(base64);
                }
            }
        }

        // Step 2: Batch decode the Base64 strings
        List<MailmarkCodetext> decodedResults = new List<MailmarkCodetext>();
        int index = 0;
        foreach (string base64 in base64Barcodes)
        {
            index++;
            byte[] imageBytes = Convert.FromBase64String(base64);
            using (var imageStream = new MemoryStream(imageBytes))
            {
                BaseDecodeType decodeType = DecodeType.Mailmark;
                try
                {
                    using (var reader = new BarCodeReader(imageStream, decodeType))
                    {
                        // Ensure the image source is set (optional when using stream constructor)
                        reader.SetBarCodeImage(imageStream);
                        BarCodeResult[] results = reader.ReadBarCodes();

                        if (results.Length == 0)
                        {
                            Console.WriteLine($"Image {index}: No barcode detected.");
                            continue;
                        }

                        // Process each detected barcode
                        foreach (var result in results)
                        {
                            // Attempt to parse Mailmark codetext
                            MailmarkCodetext parsed = ComplexCodetextReader.TryDecodeMailmark(result.CodeText);
                            if (parsed != null)
                            {
                                decodedResults.Add(parsed);
                                Console.WriteLine($"Image {index}: Decoded Mailmark - ItemID={parsed.ItemID}, Destination={parsed.DestinationPostCodePlusDPS}");
                            }
                            else
                            {
                                Console.WriteLine($"Image {index}: Barcode detected but parsing failed.");
                            }
                        }
                    }
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Image {index}: Invalid image data. {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Image {index}: Unexpected error. {ex.Message}");
                }
            }
        }

        // Step 3: Aggregate results and display summary
        Console.WriteLine();
        Console.WriteLine($"Total images processed: {base64Barcodes.Count}");
        Console.WriteLine($"Total Mailmark barcodes decoded: {decodedResults.Count}");
        if (decodedResults.Count > 0)
        {
            Console.WriteLine("Aggregated ItemIDs:");
            foreach (var item in decodedResults)
            {
                Console.WriteLine($"- {item.ItemID}");
            }
        }
    }
}