using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// Base Class for Backend Calls
/// It handles:
/// - Api call for Spinwheel minigame
/// - Api call for ReelSpin result
/// - Encryption and Decryption of Data recieved
/// - Downloading config JSON File
///  Note:
/// Any additional Backend queries
///  * Needs to be handled by this extension of this class
///  * This methodolgy is due to limited time and basic server setup
/// </summary>
public class BackendHttpsCalls : MonoBehaviour
{
    private const string SpinWheelUrl = "https://gsn-slot-game-poc.herokuapp.com/getSpinWheel";
    private const string SymbolArrayUrl = "https://gsn-slot-game-poc.herokuapp.com/getSymbolArray";
    private const string SlotConfigUrl = "https://gsn-slot-game-poc.herokuapp.com/slotConfig";

    public static IEnumerator GetSpinWheel(Action<int> data)
     {
         var webRequest = new UnityWebRequest(SpinWheelUrl, "GET")
         {
             downloadHandler = new DownloadHandlerBuffer()
         };
         yield return webRequest.SendWebRequest();
         if (webRequest.isHttpError || webRequest.isNetworkError)
         {
             data (404);
         }
         else
         {
             data ((int) JObject.Parse(RsaDecrypt(webRequest.downloadHandler.text))["randomFinalAngle"]);
         }
    }

    public static IEnumerator GetSymbolArray(Action<List<string>> data)
    {
        var webRequest = new UnityWebRequest(SymbolArrayUrl, "GET")
        {
            downloadHandler = new DownloadHandlerBuffer()
        };

        yield return webRequest.SendWebRequest();
        if (webRequest.isHttpError || webRequest.isNetworkError)
        {
            data (null);
        }
        else
        {
            data( JArray.FromObject(JObject.Parse(RsaDecrypt(webRequest.downloadHandler.text))["symbols"]).ToObject<List<string>>());
        }
    }

    public static IEnumerator GetSlotConfig(Action<Dictionary<string, PayTableInfo>,List<string>> data)
    {
        var webRequest = new UnityWebRequest(SlotConfigUrl, "GET")
        {
            downloadHandler = new DownloadHandlerBuffer()
        };
        yield return webRequest.SendWebRequest();
        if (webRequest.isHttpError || webRequest.isNetworkError)
        {
            data (null, null);
        }
        else
        {
            var betAmount = JArray.FromObject(JObject.Parse(webRequest.downloadHandler.text)["jsonFile"]["BetAmount"])
                .ToObject<List<string>>();
            var jToken = JObject.Parse(webRequest.downloadHandler.text)["jsonFile"]["PayTableInfo"];
            var payTableInfo = JsonConvert.DeserializeObject<Dictionary<string, PayTableInfo>>(jToken.ToString());
            data(payTableInfo,betAmount );
        }
    }
    #region PRIVATE KEY DECRYPTION
    private static string RsaDecrypt(string data)
    {
        var plaintext = Convert.FromBase64String(data);
        var rsa = GetRsaPrivateProviderFromPemFile();
        var encryptedData = rsa.Decrypt(plaintext, false);
        rsa.Dispose();
        return Encoding.ASCII.GetString(encryptedData, 0, encryptedData.Length);
    }
    private static RSACryptoServiceProvider GetRsaPrivateProviderFromPemFile()
    {
        var key = "-----BEGIN RSA PRIVATE KEY----- MIIEowIBAAKCAQEAqG+/x909aErXrvBBvw7YWHm4qbk8x8ynprkHkADkFATzvjK1 9g4dvGEvszEaRH9dFLnbgyJswFcHhgOpJSgf8xmkJdQLxPzHFkDzrlq8X7zsef4I MeXEAx4/tio+Fwv6mAw6Vu2D85ubWVFoBTZiZ5a6l6rjgm8u8YX2DtVCJM7msEge h8bgY72thVfaNlNn080B04hklU+eFMY3yZ6+R/E5LsEZnck4DHG5fGGCBQEYu6/v FQsMz8vDxrohLYrRYpGhmQbK0wlxbNJfldpjQSYcL2XeueGQP3ggdeb1iwl2R1hx DgSen7AO/jNG3PGvXLDWlb+4ScKKTy2Du4iapQIDAQABAoIBAQCJfr907XsFOaMb IPDqf7nHb4V4tseQ6dUpWf18Zd3JIcm+xzKWayuG7Wa8xiaFJ9rZ4mX4hA92axSv JynaNQjvr0y5vIDnCtmRpu/Esjj3hgccBmy2HrOFQBoOICmTMqobmE+/Sh/eqnWD 0dox9xUZLoee61bQ0OXnLs2PijJ2TEQXRzQ+neCyC5vQEsE7WazDKNM7VotB8eIZ 1QM1Liwqd42ZLVrOsrGOemYNdV8cmpz/TmCw5OPvIORRr3QHhxPNDOe5HY+qvr/h MkotZRdBEPJzoNzjBNCTAdN/wRgfDlrmY8s+umd+nshK1qqVY2OxgbuAmprdrCgT NIxo7Xr5AoGBANQh2/af3G/evb5gpOOy0a1qdE3e9Dr3PXc5sVYOLk/u46bZETHt Oork/noGfs8dssdScjtcLl47FtveQCcf/T81cY4b7WMUiC4g1r8oNlxZQx1+6Vq5 sOL/8V/wnkPIDEh2BhzC75cyioj0rs2VDEc+lT1EYs5IwMACpO3R1NQnAoGBAMtE qpiFtAZ1zOe6T6w/GjawfFKCHgMzB46cQ+9IdAN2Rd/QR7FFlz2fwD/Lz9K8J3Ha 9coooyjaVlo75MPmDOsr2Vs6ikj0XY1y7J0W9vOrH3kN74CL30+LcmSszp1C1Ct4 Jn+T9AduV3BN84DZzq5ohVQS8aanxGgUmdBywt5TAoGATExxZV9SVhpzfMoeBJgI uqsTcf7DMYJD5WIm2qD3H2D5GMXyXVbKO7LppNI5Qh2YdAC/fYJGWzY9no9t26Sx 3c5HLan11DFKWe0N0GuSQd0JOs6u+CbZ7IvKMYvGIPMPF/D7edTTgDp5gZEgXmlB pU5pN0QllbStP2K0F6XlOvkCgYBdlxUxOsaD/vNEcr1CYp+QNLxZRP3KnVFKcVq6 LtLz0R4lCgIodhFH12kuNopOzkEfJCDtXr6ZDcaar18Kb77c/QiL/60yIAl/Gj4l qjA0S0MneqoetsgwGNWn0wUi1WVZSm33acj/Lufllo6aci6+kPNqnXpUMIS3I10a 4+wjbwKBgCLO4GIxlV/8KqomtyqGfAA9ZSquDTu95RjIRWpU5aImb8KJ763tzfnc Zi+sf3QIReMlemzkt/Tw6wpCf0sT5dZzXiIiYXA59jXT6lkDf0WXCV2IRTm57dzq tGDOE9hX6vSsf+Mo9FJPu6Rdi9YKNUkAFXW8mGdEyB5M8h1Dydz+ -----END RSA PRIVATE KEY-----";
        const string pemFilePrivateKeyHeader = "-----BEGIN RSA PRIVATE KEY-----";
        const string pemFilePrivateKeyFooter = "-----END RSA PRIVATE KEY-----";
        var sb = new StringBuilder(key.Trim());
        sb.Replace(pemFilePrivateKeyHeader, ""); //remove headers/footers, if present
        sb.Replace(pemFilePrivateKeyFooter, "");

        var privateKeyString = sb.ToString().Trim(); //get string after removing leading/trailing whitespace

        // ---------  Set up stream to decode the asn.1 encoded RSA private key  ------
        var mem = new MemoryStream(Convert.FromBase64String(privateKeyString));
        var binaryReader = new BinaryReader(mem); //wrap Memory Stream with BinaryReader for easy reading
        try
        {
            var twoBytes = binaryReader.ReadUInt16();
            if (twoBytes == 0x8130) //data read as little endian order (actual data order for Sequence is 30 81)
                binaryReader.ReadByte(); //advance 1 byte
            else if (twoBytes == 0x8230)
                binaryReader.ReadInt16(); //advance 2 bytes
            else
                return null;

            twoBytes = binaryReader.ReadUInt16();
            if (twoBytes != 0x0102) //version number
                return null;
            var bt = binaryReader.ReadByte();
            if (bt != 0x00)
                return null;


            //------  all private key components are Integer sequences ----
            var elems = GetIntegerSize(binaryReader);
            var modulus = binaryReader.ReadBytes(elems);

            elems = GetIntegerSize(binaryReader);
            var e = binaryReader.ReadBytes(elems);

            elems = GetIntegerSize(binaryReader);
            var d = binaryReader.ReadBytes(elems);

            elems = GetIntegerSize(binaryReader);
            var p = binaryReader.ReadBytes(elems);

            elems = GetIntegerSize(binaryReader);
            var q = binaryReader.ReadBytes(elems);

            elems = GetIntegerSize(binaryReader);
            var dp = binaryReader.ReadBytes(elems);

            elems = GetIntegerSize(binaryReader);
            var dq = binaryReader.ReadBytes(elems);

            elems = GetIntegerSize(binaryReader);
            var iq = binaryReader.ReadBytes(elems);

            // ------- create RSACryptoServiceProvider instance and initialize with public key -----
            var rsa = new RSACryptoServiceProvider();
            var rsaParameters = new RSAParameters
            {
                Modulus = modulus,
                Exponent = e,
                D = d,
                P = p,
                Q = q,
                DP = dp,
                DQ = dq,
                InverseQ = iq
            };
            rsa.ImportParameters(rsaParameters);
            return rsa;
        }
        catch (Exception)
        {
            return null;
        }
        finally
        {
            binaryReader.Close();
        }
    }

    //private static RSACryptoServiceProvider GetRsaPrivateProviderFromPemFile()
    //{
    //    var key = "-----BEGIN RSA PRIVATE KEY----- MIIEowIBAAKCAQEAqG+/x909aErX
    //    const string pemFilePrivateKeyHeader = "-----BEGIN RSA PRIVATE KEY-----";
    //    const string pemFilePrivateKeyFooter = "-----END RSA PRIVATE KEY-----";
    //    var sb = new StringBuilder( File.ReadAllText(pemFile).Trim());
    //    sb.Replace(pemFilePrivateKeyHeader, ""); //remove headers/footers, if present
    //    sb.Replace(pemFilePrivateKeyFooter, "");
        
    //    var privateKeyString = sb.ToString().Trim(); //get string after removing leading/trailing whitespace
        
    //    // ---------  Set up stream to decode the asn.1 encoded RSA private key  ------
    //    var mem = new MemoryStream(Convert.FromBase64String(privateKeyString));
    //    var binaryReader = new BinaryReader(mem); //wrap Memory Stream with BinaryReader for easy reading
    //    try
    //    {
    //        var twoBytes = binaryReader.ReadUInt16();
    //        if (twoBytes == 0x8130) //data read as little endian order (actual data order for Sequence is 30 81)
    //            binaryReader.ReadByte(); //advance 1 byte
    //        else if (twoBytes == 0x8230)
    //            binaryReader.ReadInt16(); //advance 2 bytes
    //        else
    //            return null;
    
    //        twoBytes = binaryReader.ReadUInt16();
    //        if (twoBytes != 0x0102) //version number
    //            return null;
    //        var bt = binaryReader.ReadByte();
    //        if (bt != 0x00)
    //            return null;
    
    
    //        //------  all private key components are Integer sequences ----
    //        var elems = GetIntegerSize(binaryReader);
    //        var modulus = binaryReader.ReadBytes(elems);
    
    //        elems = GetIntegerSize(binaryReader);
    //        var e = binaryReader.ReadBytes(elems);
    
    //        elems = GetIntegerSize(binaryReader);
    //        var d = binaryReader.ReadBytes(elems);
    
    //        elems = GetIntegerSize(binaryReader);
    //        var p = binaryReader.ReadBytes(elems);
    
    //        elems = GetIntegerSize(binaryReader);
    //        var q = binaryReader.ReadBytes(elems);
    
    //        elems = GetIntegerSize(binaryReader);
    //        var dp = binaryReader.ReadBytes(elems);
    
    //        elems = GetIntegerSize(binaryReader);
    //        var dq = binaryReader.ReadBytes(elems);
    
    //        elems = GetIntegerSize(binaryReader);
    //        var iq = binaryReader.ReadBytes(elems);

    //        // ------- create RSACryptoServiceProvider instance and initialize with public key -----
    //        var rsa = new RSACryptoServiceProvider();
    //        var rsaParameters = new RSAParameters
    //        {
    //            Modulus = modulus,
    //            Exponent = e,
    //            D = d,
    //            P = p,
    //            Q = q,
    //            DP = dp,
    //            DQ = dq,
    //            InverseQ = iq
    //        };
    //        rsa.ImportParameters(rsaParameters);
    //        return rsa;
    //    }
    //    catch (Exception)
    //    {
    //        return null;
    //    }
    //    finally
    //    {
    //        binaryReader.Close();
    //    }
    //}
    private static int GetIntegerSize(BinaryReader binaryReader)
    {
        int count;
        var bt = binaryReader.ReadByte();
        if (bt != 0x02) //expect integer
            return 0;
        bt = binaryReader.ReadByte();
    
        if (bt == 0x81)
        {
            count = binaryReader.ReadByte(); // data size in next byte
        }
        else if (bt == 0x82)
        {
            var highByte = binaryReader.ReadByte();
            var lowByte = binaryReader.ReadByte();
            byte[] modInt = {lowByte, highByte, 0x00, 0x00};
            count = BitConverter.ToInt32(modInt, 0);
        }
        else
        {
            count = bt; // we already have the data size
        }
    
    
        while (binaryReader.ReadByte() == 0x00)
            //remove high order zeros in data
            count -= 1;
        binaryReader.BaseStream.Seek(-1, SeekOrigin.Current); //last ReadByte wasn't a removed zero, so back up a byte
        return count;
    }
    #endregion
    
     #region PUBLIC KEY ENCRYPTION
    //For future use
    // private static string RsaEncrypt(string data)
    // {
    //     var plaintext = Encoding.UTF8.GetBytes(data);
    //     var rsa = GetRsaPublicProviderFromPemFile(Application.streamingAssetsPath + "/public.pem");
    //     var encryptedData = rsa.Encrypt(plaintext, false);
    //     rsa.Dispose();
    //     return Convert.ToBase64String(encryptedData);
    // }
    // private static RSACryptoServiceProvider GetRsaPublicProviderFromPemFile(string pemFile)
    // {
    //     var instr = File.ReadAllText(pemFile).Trim();
    //     
    //     const string pemHeader = "-----BEGIN PUBLIC KEY-----";
    //     const string pemFooter = "-----END PUBLIC KEY-----";
    //     var pemString = instr.Trim();
    //     if (!pemString.StartsWith(pemHeader) || !pemString.EndsWith(pemFooter))
    //         return null;
    //     var sb = new StringBuilder(pemString);
    //     sb.Replace(pemHeader, ""); //remove headers/footers, if present
    //     sb.Replace(pemFooter, "");
    //
    //     var pubString = sb.ToString().Trim(); //get string after removing leading/trailing whitespace
    //
    //     var x509Key =  Convert.FromBase64String(pubString);
    //      // encoded OID sequence for  PKCS #1 rsaEncryption szOID_RSA_RSA = "1.2.840.113549.1.1.1"
    //     byte[] seqOid = {0x30, 0x0D, 0x06, 0x09, 0x2A, 0x86, 0x48, 0x86, 0xF7, 0x0D, 0x01, 0x01, 0x01, 0x05, 0x00};
    //     // ---------  Set up stream to read the asn.1 encoded SubjectPublicKeyInfo blob  ------
    //     using (var mem = new MemoryStream(x509Key))
    //     {
    //         using (var binaryReader = new BinaryReader(mem)) //wrap Memory Stream with BinaryReader for easy reading
    //         {
    //             try
    //             {
    //                 var twoBytes = binaryReader.ReadUInt16();
    //                 switch (twoBytes)
    //                 {
    //                     case 0x8130:
    //                         binaryReader.ReadByte(); //advance 1 byte
    //                         break;
    //                     case 0x8230:
    //                         binaryReader.ReadInt16(); //advance 2 bytes
    //                         break;
    //                     default:
    //                         return null;
    //                 }
    //
    //                 var seq = binaryReader.ReadBytes(15);
    //                 if (seq.Length != seqOid.Length)
    //                     return null;
    //                 var i = 0;
    //                 foreach (var c in seq)
    //                 {
    //                     if (c != seqOid[i])
    //                         return null;
    //                     i++;
    //                 }
    //                 
    //                 twoBytes = binaryReader.ReadUInt16();
    //                 if (twoBytes == 0x8103
    //                 ) //data read as little endian order (actual data order for Bit String is 03 81)
    //                     binaryReader.ReadByte(); //advance 1 byte
    //                 else if (twoBytes == 0x8203)
    //                     binaryReader.ReadInt16(); //advance 2 bytes
    //                 else
    //                     return null;
    //
    //                 var bt = binaryReader.ReadByte();
    //                 if (bt != 0x00) //expect null byte next
    //                     return null;
    //
    //                 twoBytes = binaryReader.ReadUInt16();
    //                 if (twoBytes == 0x8130
    //                 ) //data read as little endian order (actual data order for Sequence is 30 81)
    //                     binaryReader.ReadByte(); //advance 1 byte
    //                 else if (twoBytes == 0x8230)
    //                     binaryReader.ReadInt16(); //advance 2 bytes
    //                 else
    //                     return null;
    //
    //                 twoBytes = binaryReader.ReadUInt16();
    //                 byte lowByte;
    //                 byte highByte = 0x00;
    //
    //                 if (twoBytes == 0x8102
    //                 ) //data read as little endian order (actual data order for Integer is 02 81)
    //                 {
    //                     lowByte = binaryReader.ReadByte(); // read next bytes which is bytes in modulus
    //                 }
    //                 else if (twoBytes == 0x8202)
    //                 {
    //                     highByte = binaryReader.ReadByte(); //advance 2 bytes
    //                     lowByte = binaryReader.ReadByte();
    //                 }
    //                 else
    //                 {
    //                     return null;
    //                 }
    //
    //                 byte[] modInt = {lowByte, highByte, 0x00, 0x00}; //reverse byte order since asn.1 key uses big endian order
    //                 var modSize = BitConverter.ToInt32(modInt, 0);
    //
    //                 var firstByte = binaryReader.ReadByte();
    //                 binaryReader.BaseStream.Seek(-1, SeekOrigin.Current);
    //
    //                 if (firstByte == 0x00)
    //                 {
    //                     //if first byte (highest order) of modulus is zero, don't include it
    //                     binaryReader.ReadByte(); //skip this null byte
    //                     modSize -= 1; //reduce modulus buffer size by 1
    //                 }
    //
    //                 var modulus = binaryReader.ReadBytes(modSize); //read the modulus bytes
    //
    //                 if (binaryReader.ReadByte() != 0x02) //expect an Integer for the exponent data
    //                     return null;
    //                 int expBytes =
    //                     binaryReader
    //                         .ReadByte(); // should only need one byte for actual exponent data (for all useful values)
    //                 var exponent = binaryReader.ReadBytes(expBytes);
    //
    //                 // We don't really need to print anything but if we insist to...
    //                 //showBytes("\nExponent", exponent);
    //                 //showBytes("\nModulus", modulus);
    //
    //                 // ------- create RSACryptoServiceProvider instance and initialize with public key -----
    //                 var rsa = new RSACryptoServiceProvider();
    //                 var rsaKeyInfo = new RSAParameters
    //                 {
    //                     Modulus = modulus,
    //                     Exponent = exponent
    //                 };
    //                 rsa.ImportParameters(rsaKeyInfo);
    //                 return rsa;
    //             }
    //             catch (Exception)
    //             {
    //                 return null;
    //             }
    //         }
    //     }
    // }
    #endregion
}

public class PayTableInfo
{
    [JsonProperty("Rules")]
    public List<int> Rules { get; set; }
    [JsonProperty("SubstituteForWild")]
    public bool SubstituteForWild { get; set; }
}