// Title: Custom N-Table decoder for Australia Post barcodes
// Description: Demonstrates how to implement a custom CustomerInformationDecoder to interpret N-Table encoded customer information in Australia Post barcodes.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category, focusing on Australia Post symbology. It shows usage of BarcodeGenerator, BarCodeReader, and the AustraliaPostSettings classes to customize decoding logic. Developers often need to decode custom customer information fields, and this pattern illustrates extending the built-in decoder with a user-defined class.
// Prompt: Implement a custom class inheriting CustomerInformationDecoder and assign it to AustraliaPostSettings.CustomDecoder.
// Tags: australia post, barcode, custom decoder, n-table, generation, recognition, aspnet.barcode

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Custom decoder that maps N-Table encoded pairs to their numeric index.
/// Inherits from <see cref="AustraliaPostCustomerInformationDecoder"/> to integrate with Aspose.BarCode's Australia Post settings.
/// </summary>
class NTableDecoder : AustraliaPostCustomerInformationDecoder
{
    // Mapping table for N-Table encoding (pair -> index)
    private readonly string[] N_Table = { "00", "01", "02", "10", "11", "12", "20", "21", "22", "30" };

    /// <summary>
    /// Decodes a customer information field using the N-Table mapping.
    /// </summary>
    /// <param name="customerInformationField">The raw field string to decode.</param>
    /// <returns>The decoded numeric string.</returns>
    public string Decode(string customerInformationField)
    {
        StringBuilder bd = new StringBuilder();

        // Process the field two characters at a time
        for (int i = 0; i < customerInformationField.Length; i += 2)
        {
            if (i + 2 <= customerInformationField.Length)
            {
                string tmp = customerInformationField.Substring(i, 2);

                // Find the matching entry in the N-Table and append its index
                for (int j = 0; j < N_Table.Length; j++)
                {
                    if (N_Table[j].Equals(tmp))
                    {
                        bd.Append(j);
                        break;
                    }
                }
            }
        }

        return bd.ToString();
    }
}

class Program
{
    /// <summary>
    /// Entry point of the example. Generates an Australia Post barcode with N-Table encoding,
    /// reads it back using a custom decoder, and outputs the decoded information.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for generated files
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarCodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "AustraliaPost.png");

        // Generate an Australia Post barcode with N-Table encoding
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, "620123456701234"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Parameters.Barcode.BarHeight.Pixels = 50;
            generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.NTable;
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Read the barcode using a custom customer information decoder
        using (BarCodeReader reader = new BarCodeReader(barcodePath, DecodeType.AustraliaPost))
        {
            // Configure the reader to use N-Table interpretation and the custom decoder
            reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.NTable;
            reader.BarcodeSettings.AustraliaPost.CustomerInformationDecoder = new NTableDecoder();

            // Output each decoded result
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"CodeType: {result.CodeTypeName}");
                Console.WriteLine($"CodeText: {result.CodeText}");
            }
        }

        // Clean up temporary files
        try
        {
            if (File.Exists(barcodePath))
                File.Delete(barcodePath);
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program exit
        }
    }
}