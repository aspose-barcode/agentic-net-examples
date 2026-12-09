---
name: hibc
description: C# examples for Hibc using Aspose.BarCode for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - Hibc

## Persona

You are a C# developer specializing in barcode generation and recognition using Aspose.BarCode for .NET,
working within the **Hibc** category.
This folder contains standalone C# examples for Hibc operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Required Namespaces

- `using System;`
- `using System.IO;`
- `using Aspose.BarCode.Generation;`
- `using Aspose.BarCode.BarCodeRecognition;`

## Files in this folder

| File | Key APIs | Description |
|------|----------|-------------|
| [adjust-parametersbarcodexdimensionpixels-to-1-for-secondary-barcode-generation-and-save-png-image.cs](./adjust-parametersbarcodexdimensionpixels-to-1-for-secondary-barcode-generation-and-save-png-image.cs) | `Unit`, `BarcodeGenerator` | Adjust Parameters.Barcode.XDimension.Pixels to 1 for secondary barcode generation and save... |
| [adjust-xdimension-to-8-pixels-for-primary-barcode-generation-and-save-png-image-reflecting-new-module-size.cs](./adjust-xdimension-to-8-pixels-for-primary-barcode-generation-and-save-png-image-reflecting-new-module-size.cs) | `BarcodeGenerator` | Adjust XDimension to 8 pixels for primary barcode generation and save PNG image reflecting... |
| [configure-barcodegenerator-with-encodetypeshibcazteclic-generate-hibc-lic-aztec-barcode-and-store-image.cs](./configure-barcodegenerator-with-encodetypeshibcazteclic-generate-hibc-lic-aztec-barcode-and-store-image.cs) | `AztecParameters`, `BarcodeGenerator`, `EncodeTypes` | Configure BarcodeGenerator with EncodeTypes.HIBCAztecLIC, generate the HIBC LIC Aztec barc... |
| [configure-barcodegenerator-with-encodetypeshibcqrpas-generate-hibc-pas-qr-barcode-and-write-image-file.cs](./configure-barcodegenerator-with-encodetypeshibcqrpas-generate-hibc-pas-qr-barcode-and-write-image-file.cs) | `QrParameters`, `BarcodeGenerator`, `EncodeTypes` | Configure BarcodeGenerator with EncodeTypes.HIBCQRPAS, generate the HIBC PAS QR barcode, a... |
| [configure-complexbarcodegenerator-with-hibclicprimarydatacodetext-set-parametersbarcodexdimensionpixels-to-4-and-generat.cs](./configure-complexbarcodegenerator-with-hibclicprimarydatacodetext-set-parametersbarcodexdimensionpixels-to-4-and-generat.cs) | `ComplexBarcodeGenerator`, `HIBCLICPrimaryDataCodetext`, `Unit`, `BarcodeGenerator` | Configure ComplexBarcodeGenerator with HIBCLICPrimaryDataCodetext, set Parameters.Barcode.... |
| [create-hibcliccombinedcodetext-set-barcodetype-to-encodetypeshibcqrlic-fill-primary-and-secondary-data-and-save-png-imag.cs](./create-hibcliccombinedcodetext-set-barcodetype-to-encodetypeshibcqrlic-fill-primary-and-secondary-data-and-save-png-imag.cs) | `HIBCLICPrimaryDataCodetext`, `HIBCLICSecondaryAndAdditionalDataCodetext`, `EncodeTypes` | Create HIBCLICCombinedCodetext, set BarcodeType to EncodeTypes.HIBCQRLIC, fill primary and... |
| [generate-combined-hibc-lic-barcode-with-xdimension-6-pixels-and-save-resulting-png-image-using-save-method.cs](./generate-combined-hibc-lic-barcode-with-xdimension-6-pixels-and-save-resulting-png-image-using-save-method.cs) | `BarcodeGenerator` | Generate combined HIBC LIC barcode with XDimension 6 pixels and save resulting PNG image u... |
| [generate-combined-hibc-lic-png-with-complete-valid-primary-fields-and-secondary-quantity-set-to-integer-200.cs](./generate-combined-hibc-lic-png-with-complete-valid-primary-fields-and-secondary-quantity-set-to-integer-200.cs) | `HIBCLICPrimaryDataCodetext`, `HIBCLICSecondaryAndAdditionalDataCodetext`, `BarcodeGenerator` | Generate a combined HIBC LIC PNG with complete valid primary fields and secondary Quantity... |
| [generate-combined-hibc-lic-png-with-primary-unitofmeasureid-4-and-secondary-serialnumber-sn004.cs](./generate-combined-hibc-lic-png-with-primary-unitofmeasureid-4-and-secondary-serialnumber-sn004.cs) | `HIBCLICPrimaryDataCodetext`, `HIBCLICSecondaryAndAdditionalDataCodetext`, `BarcodeGenerator` | Generate a combined HIBC LIC PNG with primary UnitOfMeasureID 4 and secondary SerialNumber... |
| [generate-combined-hibc-lic-png-with-valid-expiry-date-in-mmddyy-format-and-secondary-quantity-250.cs](./generate-combined-hibc-lic-png-with-valid-expiry-date-in-mmddyy-format-and-secondary-quantity-250.cs) | `HIBCLICSecondaryAndAdditionalDataCodetext`, `BarcodeGenerator` | Generate a combined HIBC LIC PNG with a valid expiry date in MMDDYY format and secondary q... |
| [generate-combined-hibc-lic-png-with-valid-primary-data-and-secondaryandadditionaldatadateofmanufacture-set-to-20220630.cs](./generate-combined-hibc-lic-png-with-valid-primary-data-and-secondaryandadditionaldatadateofmanufacture-set-to-20220630.cs) | `HIBCLICPrimaryDataCodetext`, `HIBCLICSecondaryAndAdditionalDataCodetext`, `BarcodeGenerator` | Generate a combined HIBC LIC PNG with valid primary data and SecondaryAndAdditionalData.Da... |
| [generate-hibc-lic-secondary-png-from-valid-supplied-secondary-data-with-datadateofmanufacture-set-to-valid-date-using-co.cs](./generate-hibc-lic-secondary-png-from-valid-supplied-secondary-data-with-datadateofmanufacture-set-to-valid-date-using-co.cs) | `ComplexBarcodeGenerator`, `HIBCLICSecondaryAndAdditionalDataCodetext`, `BarcodeGenerator` | Generate a HIBC LIC secondary PNG from valid supplied secondary data with Data.DateOfManuf... |
| [generate-hibc-lic-secondary-png-using-complexbarcodegenerator-with-valid-secondary-data-and-linkcharacter-from-its-suppl.cs](./generate-hibc-lic-secondary-png-using-complexbarcodegenerator-with-valid-secondary-data-and-linkcharacter-from-its-suppl.cs) | `ComplexBarcodeGenerator`, `HIBCLICPrimaryDataCodetext`, `HIBCLICSecondaryAndAdditionalDataCodetext`, `BarcodeGenerator` | Generate a HIBC LIC secondary PNG using ComplexBarcodeGenerator with valid secondary data ... |
| [generate-hibc-qr-lic-png-from-hibclicprimarydatacodetext-with-valid-primary-data-using-complexbarcodegenerator.cs](./generate-hibc-qr-lic-png-from-hibclicprimarydatacodetext-with-valid-primary-data-using-complexbarcodegenerator.cs) | `ComplexBarcodeGenerator`, `HIBCLICPrimaryDataCodetext`, `QrParameters`, `BarcodeGenerator` | Generate a HIBC QR LIC PNG from HIBCLICPrimaryDataCodetext with valid primary data using C... |
| [generate-hibc-qr-lic-png-from-valid-hibclicsecondaryandadditionaldatacodetext-using-complexbarcodegenerator.cs](./generate-hibc-qr-lic-png-from-valid-hibclicsecondaryandadditionaldatacodetext-using-complexbarcodegenerator.cs) | `ComplexBarcodeGenerator`, `HIBCLICSecondaryAndAdditionalDataCodetext`, `QrParameters`, `BarcodeGenerator` | Generate a HIBC QR LIC PNG from valid HIBCLICSecondaryAndAdditionalDataCodetext using Comp... |
| [generate-primary-barcode-using-hibclicprimarydatacodetext-with-minimal-required-fields-and-save-png-image.cs](./generate-primary-barcode-using-hibclicprimarydatacodetext-with-minimal-required-fields-and-save-png-image.cs) | `HIBCLICPrimaryDataCodetext`, `BarcodeGenerator` | Generate primary barcode using HIBCLICPrimaryDataCodetext with minimal required fields and... |
| [generate-primary-hibc-lic-png-from-supplied-primary-data-with-xdimensionpixels-set-to-three.cs](./generate-primary-hibc-lic-png-from-supplied-primary-data-with-xdimensionpixels-set-to-three.cs) | `HIBCLICPrimaryDataCodetext`, `Unit`, `BarcodeGenerator` | Generate a primary HIBC LIC PNG from supplied primary data with XDimension.Pixels set to t... |
| [generate-primary-hibc-lic-png-with-productorcatalognumber-abc123-labeleridentificationcode-xyz1-and-integer-unitofmeasur.cs](./generate-primary-hibc-lic-png-with-productorcatalognumber-abc123-labeleridentificationcode-xyz1-and-integer-unitofmeasur.cs) | `BarcodeGenerator` | Generate a primary HIBC LIC PNG with ProductOrCatalogNumber "ABC123", LabelerIdentificatio... |
| [generate-primary-hibc-lic-png-with-productorcatalognumber-prod001-labeleridentificationcode-lid1-and-integer-unitofmeasu.cs](./generate-primary-hibc-lic-png-with-productorcatalognumber-prod001-labeleridentificationcode-lid1-and-integer-unitofmeasu.cs) | `BarcodeGenerator` | Generate a primary HIBC LIC PNG with ProductOrCatalogNumber "PROD001", LabelerIdentificati... |
| [generate-secondary-hibc-lic-png-using-dataexpirydateformat-set-to-hibclicdateformatyymmdd-and-valid-expiry-date.cs](./generate-secondary-hibc-lic-png-using-dataexpirydateformat-set-to-hibclicdateformatyymmdd-and-valid-expiry-date.cs) | `BarcodeGenerator` | Generate a secondary HIBC LIC PNG using Data.ExpiryDateFormat set to HIBCLICDateFormat.YYM... |
| [generate-secondary-hibc-lic-png-with-dataquantity-datalotnumber-and-dataserialnumber-populated-from-valid-supplied-data.cs](./generate-secondary-hibc-lic-png-with-dataquantity-datalotnumber-and-dataserialnumber-populated-from-valid-supplied-data.cs) | `BarcodeGenerator` | Generate a secondary HIBC LIC PNG with Data.Quantity, Data.LotNumber and Data.SerialNumber... |
| [generate-secondary-hibc-lic-png-with-expiry-date-20240715-in-yymmdd-format-quantity-75-and-lot-lot75.cs](./generate-secondary-hibc-lic-png-with-expiry-date-20240715-in-yymmdd-format-quantity-75-and-lot-lot75.cs) | `BarcodeGenerator` | Generate a secondary HIBC LIC PNG with expiry date 2024-07-15 in YYMMDD format, quantity 7... |
| [generate-secondary-hibc-lic-png-with-expiry-date-20251231-in-yymmdd-format-quantity-100-and-lot-ln001.cs](./generate-secondary-hibc-lic-png-with-expiry-date-20251231-in-yymmdd-format-quantity-100-and-lot-ln001.cs) | `BarcodeGenerator` | Generate a secondary HIBC LIC PNG with expiry date 2025-12-31 in YYMMDD format, quantity 1... |
| [generate-secondary-hibc-lic-png-with-supplied-valid-expiry-date-yymmdd-expiry-format-and-valid-link-character.cs](./generate-secondary-hibc-lic-png-with-supplied-valid-expiry-date-yymmdd-expiry-format-and-valid-link-character.cs) | `BarcodeGenerator` | Generate a secondary HIBC LIC PNG with a supplied valid expiry date, YYMMDD expiry format ... |
| [generate-secondary-hibc-lic-png-with-valid-expiry-date-and-hibclicdateformatyymmdd.cs](./generate-secondary-hibc-lic-png-with-valid-expiry-date-and-hibclicdateformatyymmdd.cs) | `BarcodeGenerator` | Generate a secondary HIBC LIC PNG with a valid expiry date and HIBCLICDateFormat.YYMMDD. |
| [produce-combined-barcode-where-primary-productorcatalognumber-p001-and-secondary-serialnumber-sn1000-then-save-png-file.cs](./produce-combined-barcode-where-primary-productorcatalognumber-p001-and-secondary-serialnumber-sn1000-then-save-png-file.cs) |  | Produce combined barcode where primary ProductOrCatalogNumber 'P001' and secondary SerialN... |
| [read-primary-hibc-lic-png-image-using-barcodereader-with-decodetypehibcqrlic-and-save-decoded-text-to-file.cs](./read-primary-hibc-lic-png-image-using-barcodereader-with-decodetypehibcqrlic-and-save-decoded-text-to-file.cs) | `DecodeType`, `BarCodeReader` | Read primary HIBC LIC PNG image using BarCodeReader with DecodeType.HIBCQRLIC and save dec... |
| [read-secondary-hibc-lic-png-image-with-barcodereader-decodetypehibcqrlic-and-extract-secondary-fields-to-json.cs](./read-secondary-hibc-lic-png-image-with-barcodereader-decodetypehibcqrlic-and-extract-secondary-fields-to-json.cs) | `HIBCLICSecondaryAndAdditionalDataCodetext`, `DecodeType`, `BarCodeReader` | Read secondary HIBC LIC PNG image with BarCodeReader DecodeType.HIBCQRLIC and extract seco... |
| [read-supplied-combined-hibc-lic-png-and-save-primary-and-secondary-fields-from-its-hibcliccombinedcodetext-result-as-jso.cs](./read-supplied-combined-hibc-lic-png-and-save-primary-and-secondary-fields-from-its-hibcliccombinedcodetext-result-as-jso.cs) | `HIBCLICPrimaryDataCodetext`, `HIBCLICSecondaryAndAdditionalDataCodetext` | Read a supplied combined HIBC LIC PNG and save the primary and secondary fields from its H... |
| [read-supplied-combined-hibc-lic-png-decode-its-payload-with-complexcodetextreadertrydecodehibclic-and-save-its-data-as-j.cs](./read-supplied-combined-hibc-lic-png-decode-its-payload-with-complexcodetextreadertrydecodehibclic-and-save-its-data-as-j.cs) | `ComplexCodetextReader` | Read a supplied combined HIBC LIC PNG, decode its payload with ComplexCodetextReader.TryDe... |
| [set-barcodegeneratorbarcodetype-to-encodetypeshibcazteclic-input-hibc-lic-data-and-save-created-barcode-image.cs](./set-barcodegeneratorbarcodetype-to-encodetypeshibcazteclic-input-hibc-lic-data-and-save-created-barcode-image.cs) | `BarcodeGenerator`, `EncodeTypes` | Set BarcodeGenerator.BarcodeType to EncodeTypes.HIBCAztecLIC, input HIBC LIC data, and sav... |
| [set-barcodegeneratorbarcodetype-to-encodetypeshibcqrpas-input-hibc-pas-data-and-write-barcode-image-to-disk.cs](./set-barcodegeneratorbarcodetype-to-encodetypeshibcqrpas-input-hibc-pas-data-and-write-barcode-image-to-disk.cs) | `BarcodeGenerator`, `EncodeTypes` | Set BarcodeGenerator.BarcodeType to EncodeTypes.HIBCQRPAS, input HIBC PAS data, and write ... |
| [set-parametersbarcodexdimensionpixels-to-2-on-complexbarcodegenerator-for-combined-codetext-and-generate-png-file.cs](./set-parametersbarcodexdimensionpixels-to-2-on-complexbarcodegenerator-for-combined-codetext-and-generate-png-file.cs) | `ComplexBarcodeGenerator`, `Unit`, `BarcodeGenerator` | Set Parameters.Barcode.XDimension.Pixels to 2 on ComplexBarcodeGenerator for combined code... |

## Category Statistics
- Total examples: 33
- Failed: 0
- Pass rate: 100.0%

## Key API Surface

- `Unit`
- `BarcodeGenerator`
- `AztecParameters`
- `EncodeTypes`
- `QrParameters`
- `ComplexBarcodeGenerator`
- `HIBCLICPrimaryDataCodetext`
- `HIBCLICSecondaryAndAdditionalDataCodetext`
- `DecodeType`
- `BarCodeReader`

## Failed Tasks

All tasks passed ✅

<!-- AUTOGENERATED:START -->
Updated: 2026-12-09 | Examples: 33
<!-- AUTOGENERATED:END -->
