// Title: Generate and decode a Mailmark 2D barcode using Aspose.BarCode
// Description: Demonstrates creating a Mailmark2D barcode image, saving it to a temporary folder, and decoding it back to retrieve the original codetext fields.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category, focusing on complex barcode types such as Mailmark2D. It showcases the use of ComplexBarcodeGenerator for encoding and BarCodeReader with DecodeType.DataMatrix for decoding, along with ComplexCodetextReader.TryDecodeMailmark2D to obtain a Mailmark2DCodetext object. Developers working with postal and logistics barcodes can use this pattern to embed and extract detailed shipment information.
// Prompt: Use ComplexCodetextReader.TryDecodeMailmark2D to obtain a Mailmark2DCodetext object from the decoded result.
// Tags: mailmark2d, barcode generation, barcode decoding, complex barcode, datamatrix, aspose.barcode

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generation and decoding of a Mailmark2D barcode using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Mailmark2D barcode image, reads it back, and prints decoded fields.
    /// </summary>
    static void Main()
    {
        // Ensure Unicode output for console (e.g., for special characters)
        Console.OutputEncoding = Encoding.Unicode;

        // Create a unique temporary directory for the barcode image
        string tempDir = Path.Combine(Path.GetTempPath(), "Mailmark2D_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string imagePath = Path.Combine(tempDir, "mailmark2d.png");

        // Define the Mailmark2D codetext with sample data
        var mailmark2D = new Mailmark2DCodetext
        {
            UPUCountryID = "JGB ",
            InformationTypeID = "0",
            VersionID = "1",
            Class = "1",
            SupplyChainID = 384224,
            ItemID = 16563762,
            DestinationPostCodeAndDPS = "EF61AH8T ",
            RTSFlag = "0",
            ReturnToSenderPostCode = "QWE2",
            CustomerContent = "CUSTOM",
            DataMatrixType = Mailmark2DType.Type_7
        };

        // Generate the barcode image using ComplexBarcodeGenerator
        using (var generator = new ComplexBarcodeGenerator(mailmark2D))
        {
            // Set the X-dimension (module size) in pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(imagePath);
        }

        // Verify that the image was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to generate barcode image.");
            return;
        }

        // Read and decode the barcode from the generated image
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Attempt to parse the decoded text into a Mailmark2DCodetext object
                Mailmark2DCodetext decoded = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (decoded == null)
                {
                    Console.WriteLine("Failed to decode Mailmark2D codetext.");
                    continue;
                }

                // Output each field of the decoded Mailmark2D codetext
                Console.WriteLine($"UPUCountryID:{decoded.UPUCountryID}");
                Console.WriteLine($"InformationTypeID:{decoded.InformationTypeID}");
                Console.WriteLine($"VersionID:{decoded.VersionID}");
                Console.WriteLine($"Class:{decoded.Class}");
                Console.WriteLine($"SupplyChainID:{decoded.SupplyChainID}");
                Console.WriteLine($"ItemID:{decoded.ItemID}");
                Console.WriteLine($"DestinationPostCodeAndDPS:{decoded.DestinationPostCodeAndDPS}");
                Console.WriteLine($"RTSFlag:{decoded.RTSFlag}");
                Console.WriteLine($"ReturnToSenderPostCode:{decoded.ReturnToSenderPostCode}");
                Console.WriteLine($"CustomerContent:{decoded.CustomerContent}");
            }
        }

        // Clean up the temporary directory (ignore any errors)
        try
        {
            Directory.Delete(tempDir, true);
        }
        catch
        {
            // ignore cleanup errors
        }
    }
}