// Title: Generate and Decode HIBC QR LIC Barcode with Secondary Data (Expiry Date)
// Description: Demonstrates creating a HIBC QR LIC barcode that includes secondary data such as an expiration date, saving it as an image, and then decoding it to retrieve the date.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation and recognition category. It showcases the use of ComplexBarcodeGenerator, HIBCLICSecondaryAndAdditionalDataCodetext, and BarCodeReader to handle HIBC QR LIC symbology with secondary and additional data, a common requirement for inventory and healthcare labeling where expiration dates must be encoded and later extracted.
// Prompt: Cast the returned HIBCLICComplexCodetext to HIBCLICSecondaryAndAdditionalDataCodetext to access expiration date for inventory processing.
// Tags: hibc, qrlic, secondary data, expiry date, barcode generation, barcode recognition, aspose.barcode, complex barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generation and decoding of a HIBC QR LIC barcode containing secondary data (expiry date).
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, saves it, and reads back the expiry date.
    /// </summary>
    static void Main()
    {
        // Define the temporary output file path for the generated barcode image.
        string outputPath = Path.Combine(Path.GetTempPath(), "HIBCLICSecondary.png");

        // Build the secondary and additional data codetext with expiry information.
        HIBCLICSecondaryAndAdditionalDataCodetext complexCodetext = new HIBCLICSecondaryAndAdditionalDataCodetext
        {
            BarcodeType = EncodeTypes.HIBCQRLIC,
            LinkCharacter = '+',
            Data = new SecondaryAndAdditionalData
            {
                ExpiryDate = DateTime.Now.AddDays(30),
                ExpiryDateFormat = HIBCLICDateFormat.MMDDYY,
                // LotNumber or SerialNumber is required; using LotNumber here.
                LotNumber = "LOT123"
            }
        };

        // Generate the barcode image using the complex barcode generator.
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(complexCodetext))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 10;
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image file was successfully created.
        if (!File.Exists(outputPath))
        {
            Console.WriteLine("Failed to generate barcode image.");
            return;
        }

        // Read and decode the barcode from the saved image.
        using (BarCodeReader reader = new BarCodeReader(outputPath, DecodeType.HIBCQRLIC))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Decode the complex codetext from the scanned barcode.
                HIBCLICComplexCodetext decoded = ComplexCodetextReader.TryDecodeHIBCLIC(result.CodeText);

                // Cast to the secondary data type to access the expiry date.
                HIBCLICSecondaryAndAdditionalDataCodetext secondary = decoded as HIBCLICSecondaryAndAdditionalDataCodetext;
                if (secondary != null)
                {
                    Console.WriteLine($"Expiry Date: {secondary.Data.ExpiryDate:yyyy-MM-dd}");
                }
                else
                {
                    Console.WriteLine("Decoded codetext is not of secondary data type.");
                }
            }
        }
    }
}