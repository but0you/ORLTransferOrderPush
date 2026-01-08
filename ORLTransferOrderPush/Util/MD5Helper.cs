using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ORLTransferOrderPush.Util
{
    public class MD5Helper
    {

        /// <summary>        /// MD5方式加密字符串的方法        /// </summary>        /// <param name="source">要进行加密的字符串</param>        /// <returns>加密后的字符串</returns>        public static string SignMD5Encrypt(string str)        {            try            {                MD5 md5 = new MD5CryptoServiceProvider();                byte[] result = md5.ComputeHash(Encoding.UTF8.GetBytes(str));
                StringBuilder sBuilder = new StringBuilder();
                
                for (int i = 0; i < result.Length; i++)
                {
                    sBuilder.Append(result[i].ToString("x2"));
                }
                
                return sBuilder.ToString();            }            catch (Exception ex)            {                throw new Exception("MD5方式加密字符串失败。错误信息：" + ex.Message);            }        }

        public static String Base64AndMD5(byte[] bytes)
        {
            MD5 md5 = new MD5CryptoServiceProvider();
            byte[] data = md5.ComputeHash(bytes);

            return Convert.ToBase64String(data);
        }
    }
}
