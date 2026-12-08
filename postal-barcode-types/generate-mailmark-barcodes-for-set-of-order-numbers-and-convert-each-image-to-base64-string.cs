using System;
using System.Collections.Generic;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;

class Program
{
    static void Main()
    {
        // Sample order numbers
        List<int> orderNumbers = new List<int> { 1001, 1002, 1003 };

        foreach (int orderNumber in orderNumbers)
        {
            // Create Mailmark 2D codetext
            Mailmark2DCodetext mailmark2D = new Mailmark2DCodetext();
            mailmark2D.UPUCountryID = "JGB ";
            mailmark2D.InformationTypeID = "0";
            mailmark2D.VersionID = "1";
            mailmark2D.Class = "1";
            mailmark2D.SupplyChainID = 123;
            mailmark2D.ItemID = orderNumber;
            mailmark2D.DataMatrixType = Mailmark2DType.Type_7;

            // Customer content (max 6 characters)
            string customerContent = $"ORD{orderNumber:D4}";
            if (customerContent.Length > 6)
                customerContent = customerContent.Substring(0, 6);
            mailmark2D.CustomerContent = customerContent;

            // Generate barcode and convert to Base64
            using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark2D))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 4;

                using (MemoryStream ms = new MemoryStream())
                {
                    generator.Save(ms, BarCodeImageFormat.Png);
                    string base64 = Convert.ToBase64String(ms.ToArray());
                    Console.WriteLine($"Order {orderNumber}: {base64}");
                }
            }
        }
    }
}