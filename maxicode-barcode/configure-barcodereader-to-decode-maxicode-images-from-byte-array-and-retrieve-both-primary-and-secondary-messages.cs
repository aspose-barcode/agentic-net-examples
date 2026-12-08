// Title: Decode MaxiCode from Byte Array and Extract Primary & Secondary Messages
// Description: Demonstrates how to generate a MaxiCode barcode, convert it to a byte array, and use BarCodeReader to decode both the primary fields and the structured secondary message.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category, focusing on complex barcode types such as MaxiCode. It showcases the use of ComplexBarcodeGenerator for creating structured MaxiCode data, BarCodeReader for image decoding, and ComplexCodetextReader for parsing extended codetext. Developers working with shipping, logistics, or inventory systems often need to encode and decode MaxiCode symbols that contain both primary address information and secondary messages.
// Prompt: Configure BarcodeReader to decode MaxiCode images from a byte array and retrieve both primary and secondary messages.
// Tags: maxicode, barcode, decoding, byte array, complex barcode, csharp, aspose.barcode, barcodereader, complexcodetext

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generating a MaxiCode barcode, encoding it to a byte array,
/// and decoding it to retrieve primary and secondary message data.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a MaxiCode, decodes it from a memory
    /// stream, and prints extracted fields to the console.
    /// </summary>
    static void Main()
    {
        // Create a MaxiCode codetext with a structured secondary message (Mode 2)
        var maxiCodeCodetext = new MaxiCodeCodetextMode2
        {
            PostalCode = "524032140",
            CountryCode = 56,
            ServiceCategory = 999
        };

        // Build the secondary message lines and year
        var secondMessage = new MaxiCodeStructuredSecondMessage();
        secondMessage.Add("634 ALPHA DRIVE");
        secondMessage.Add("PITTSBURGH");
        secondMessage.Add("PA");
        secondMessage.Year = 99;
        maxiCodeCodetext.SecondMessage = secondMessage;

        // Generate the MaxiCode barcode into a memory stream
        using (var generator = new ComplexBarcodeGenerator(maxiCodeCodetext))
        {
            // Set specific MaxiCode mode and image resolution
            generator.Parameters.Barcode.MaxiCode.Mode = MaxiCodeMode.Mode2;
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            using (var generationStream = new MemoryStream())
            {
                // Save the barcode image as PNG into the stream
                generator.Save(generationStream, BarCodeImageFormat.Png);
                byte[] barcodeBytes = generationStream.ToArray();

                // Decode the barcode from the byte array
                using (var imageStream = new MemoryStream(barcodeBytes))
                {
                    BaseDecodeType decodeType = DecodeType.MaxiCode;
                    using (var reader = new BarCodeReader(imageStream, decodeType))
                    {
                        // Iterate through all detected barcodes (should be one)
                        foreach (var result in reader.ReadBarCodes())
                        {
                            // Retrieve the MaxiCode mode from the extended parameters
                            var mode = result.Extended.MaxiCode.Mode;

                            // Decode the complex codetext based on the mode
                            var complexCodetext = ComplexCodetextReader.TryDecodeMaxiCode(mode, result.CodeText);
                            if (complexCodetext is MaxiCodeCodetextMode2 mode2)
                            {
                                // Output primary fields
                                Console.WriteLine($"PostalCode: {mode2.PostalCode}");
                                Console.WriteLine($"CountryCode: {mode2.CountryCode}");
                                Console.WriteLine($"ServiceCategory: {mode2.ServiceCategory}");

                                // Output structured secondary message if present
                                if (mode2.SecondMessage is MaxiCodeStructuredSecondMessage structured)
                                {
                                    Console.WriteLine("Secondary Message Lines:");
                                    foreach (var line in structured.Identifiers)
                                    {
                                        Console.WriteLine(line);
                                    }
                                    Console.WriteLine($"Year: {structured.Year}");
                                }
                            }
                            else if (complexCodetext is MaxiCodeCodetextMode3 mode3)
                            {
                                // Output primary fields for Mode 3
                                Console.WriteLine($"PostalCode: {mode3.PostalCode}");
                                Console.WriteLine($"CountryCode: {mode3.CountryCode}");
                                Console.WriteLine($"ServiceCategory: {mode3.ServiceCategory}");

                                // Output standard secondary message if present
                                if (mode3.SecondMessage is MaxiCodeStandardSecondMessage standard)
                                {
                                    Console.WriteLine($"Secondary Message: {standard.Message}");
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}