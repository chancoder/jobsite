using System;
using System.Text;
using System.IO;
using System.Xml;
using System.Collections;
using System.Security.Cryptography;

namespace JobSite.Web
{
    /// <summary>
    /// Summary description for Encryptor.
    /// </summary>
    public class Encryptor
    {
        #region Enumerator

        /// <summary>
        /// An Array of Character for All HexaDecimal Value
        /// </summary>
        public static char[] hexDigits = {'0', '1', '2', '3', '4', '5', '6', '7',
											 '8', '9', 'A', 'B', 'C', 'D', 'E', 'F'};

        #endregion

        /// <summary>
        /// A Constructor Class for Encryptor
        /// </summary>
        public Encryptor()
        {
        }

        /// <summary>
        /// This function is used to encrypt or decrypt the string by using MD5
        /// CryptoService and Triple DES CryptoService
        /// </summary>
        /// <param name="OriginalString">Original String that you want to encrypt or decrypt</param>
        /// <param name="Encrypt">Boolean value specifying whether current request should be encrypt or decrypt</param>
        /// <returns>Encrypted String or Decrypted string return depend on Input Encrypt Boolean Variable</returns>
        public static string EnDecryptString(string OriginalString, bool Encrypt)
        {
            string Key = null;
            string EncryptString = null;
            string DecryptString = null;
            byte[] HashKey = null;
            byte[] buff = null;
            MD5CryptoServiceProvider HashMD5 = null;
            TripleDESCryptoServiceProvider Des3 = null;
            if (OriginalString != null || OriginalString.Length != 0)
            {
                HashMD5 = new MD5CryptoServiceProvider();
                Key = "BinEnPassCoder";
                HashKey = HashMD5.ComputeHash(ASCIIEncoding.ASCII.GetBytes(Key));
                Des3 = new TripleDESCryptoServiceProvider();
                Des3.Key = HashKey;
                Des3.Mode = CipherMode.ECB;

                if (Encrypt)
                {
                    //CONVERT TO ARRAY BYTE
                    buff = ASCIIEncoding.ASCII.GetBytes(OriginalString);
                    //ENCRYPT
                    EncryptString = Convert.ToBase64String(Des3.CreateEncryptor().TransformFinalBlock(buff, 0, buff.Length));
                    string renString = BinToHex(EncryptString);
                    return renString;
                }
                else
                {
                    string sTmp = HexToStr(OriginalString);
                    buff = Convert.FromBase64String(sTmp);
                    DecryptString = ASCIIEncoding.ASCII.GetString(Des3.CreateDecryptor().TransformFinalBlock(buff, 0, buff.Length));
                    return DecryptString;
                }
            }
            else
            {
                return OriginalString;
            }
        }

        /// <summary>
        /// The function is used to convert Byte array of string in hexadecimal value of string
        /// </summary>
        /// <param name="bytes">A desire input that want to be converted into hexadecimal value</param>
        /// <returns>A Converted HexaDecimal String</returns>
        public static string ToHexString(byte[] bytes)
        {
            char[] chars = new char[bytes.Length * 2];
            for (int i = 0; i < bytes.Length; i++)
            {
                int b = bytes[i];
                chars[i * 2] = hexDigits[b >> 4];
                chars[i * 2 + 1] = hexDigits[b & 0xF];
            }
            return new string(chars);
        }

        /// <summary>
        /// The function is used to convert Binary to HexaDecimal String
        /// </summary>
        /// <param name="strVal">A binary value string input</param>
        /// <returns>Converted HexaDecimal Value as a string</returns>
        public static string BinToHex(string strVal)
        {
            StringBuilder strRetVal = new StringBuilder();
            int nLength = strVal.Length;
            for (int i = 0; i < nLength; i++)
            {
                string strTemp = Uri.HexEscape(strVal[i]);
                strRetVal.Append(strTemp.Substring(1));
            }
            return strRetVal.ToString();
        }


        /// <summary>
        /// The function is used to convert HexaDecimal value into String
        /// </summary>
        /// <param name="strHex">Input HexaDecimal string</param>
        /// <returns>Converted String Value of current input HexaDecimal Value</returns>
        public static string HexToStr(string strHex)
        {
            StringBuilder strRet = new StringBuilder();
            int nCount = strHex.Length / 2;
            int iIdx = 0;
            for (int i = 0; i < nCount; i++)
            {
                iIdx = 0;
                string strTemp = "%" + strHex.Substring(i * 2, 2);
                strRet.Append(Uri.HexUnescape(strTemp, ref iIdx));
            }
            return strRet.ToString();
        }
    }
    /// <summary>
    /// 
    /// </summary>
    public class Encryption64
    {
        private static byte[] key = { };
        private static byte[] IV = { 18, 52, 86, 120, 144, 171, 205, 239 };
        /// <summary>
        /// 
        /// </summary>
        /// <param name="stringToDecrypt"></param>
        /// <param name="sEncryptionKey"></param>
        /// <returns></returns>
        public static string Decrypt(string stringToDecrypt, string sEncryptionKey)
        {
            string strTemp = stringToDecrypt.Replace(" ", "+");
            stringToDecrypt = strTemp;
            byte[] inputByteArray = new byte[stringToDecrypt.Length];
            try
            {
                key = System.Text.Encoding.UTF8.GetBytes(sEncryptionKey.Substring(0, 8));
                DESCryptoServiceProvider des = new DESCryptoServiceProvider();
                inputByteArray = Convert.FromBase64String(stringToDecrypt);
                MemoryStream ms = new MemoryStream();
                CryptoStream cs = new CryptoStream(ms, des.CreateDecryptor(key, IV), CryptoStreamMode.Write);
                cs.Write(inputByteArray, 0, inputByteArray.Length);
                cs.FlushFinalBlock();
                System.Text.Encoding encoding = System.Text.Encoding.UTF8;
                return encoding.GetString(ms.ToArray());
            }
            catch (Exception e)
            {
                return e.Message;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="stringToEncrypt"></param>
        /// <param name="SEncryptionKey"></param>
        /// <returns></returns>
        public static string Encrypt(string stringToEncrypt, string SEncryptionKey)
        {
            try
            {
                key = System.Text.Encoding.UTF8.GetBytes(SEncryptionKey.Substring(0, 8));
                DESCryptoServiceProvider des = new DESCryptoServiceProvider();
                byte[] inputByteArray = Encoding.UTF8.GetBytes(stringToEncrypt);
                MemoryStream ms = new MemoryStream();
                CryptoStream cs = new CryptoStream(ms, des.CreateEncryptor(key, IV), CryptoStreamMode.Write);
                cs.Write(inputByteArray, 0, inputByteArray.Length);
                cs.FlushFinalBlock();
                return Convert.ToBase64String(ms.ToArray());
            }
            catch (Exception e)
            {
                return e.Message;
            }
        }
    }
}

