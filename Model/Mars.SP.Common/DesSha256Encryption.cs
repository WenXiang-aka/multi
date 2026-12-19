/************************************************************************
 * 项目名称 :  Mars.SP.Common
 * 项目描述 :     
 * 类 名 称 :  DesSha256Encryption
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/10/14 19:31:02
 * 更新时间 :  2025/10/14 19:31:02
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.Common
{
    /// <summary>
    /// DES与SHA256混合加密工具类
    /// </summary>
    public static class DesSha256Encryption
    {
        /// <summary>
        /// 使用SHA256哈希结果作为DES密钥进行加密
        /// </summary>
        /// <param name="plainText">要加密的明文</param>
        /// <param name="password">密码（将用于生成SHA256哈希作为DES密钥）</param>
        /// <returns>Base64格式的加密结果</returns>
        public static string EncryptWithSha256Key(string plainText, string password)
        {
            if (string.IsNullOrEmpty(plainText))
                throw new ArgumentException("明文不能为空");
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("密码不能为空");

            try
            {
                // 使用SHA256从密码生成密钥
                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] key = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));

                    // 取前8字节作为DES密钥（DES需要8字节密钥）
                    byte[] desKey = new byte[8];
                    Array.Copy(key, 0, desKey, 0, 8);

                    // 使用DES加密
                    using (DESCryptoServiceProvider des = new DESCryptoServiceProvider())
                    {
                        des.Key = desKey;
                        // 使用零向量IV（实际项目中应使用随机IV）
                        des.IV = new byte[8];

                        using (MemoryStream memoryStream = new MemoryStream())
                        using (CryptoStream cryptoStream = new CryptoStream(memoryStream,
                            des.CreateEncryptor(), CryptoStreamMode.Write))
                        {
                            byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
                            cryptoStream.Write(plainBytes, 0, plainBytes.Length);
                            cryptoStream.FlushFinalBlock();

                            return Convert.ToBase64String(memoryStream.ToArray());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"加密过程中发生错误: {ex.Message}");
            }
        }

        /// <summary>
        /// 使用SHA256哈希结果作为DES密钥进行解密
        /// </summary>
        /// <param name="cipherText">要解密的密文（Base64格式）</param>
        /// <param name="password">密码（用于生成SHA256哈希作为DES密钥）</param>
        /// <returns>解密后的明文</returns>
        public static string DecryptWithSha256Key(string cipherText, string password)
        {
            if (string.IsNullOrEmpty(cipherText))
                throw new ArgumentException("密文不能为空");
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("密码不能为空");

            try
            {
                // 使用SHA256从密码生成密钥（与加密过程一致）
                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] key = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));

                    // 取前8字节作为DES密钥
                    byte[] desKey = new byte[8];
                    Array.Copy(key, 0, desKey, 0, 8);

                    // 使用DES解密
                    using (DESCryptoServiceProvider des = new DESCryptoServiceProvider())
                    {
                        des.Key = desKey;
                        des.IV = new byte[8]; // 与加密时使用的IV一致

                        byte[] cipherBytes = Convert.FromBase64String(cipherText);

                        using (MemoryStream memoryStream = new MemoryStream(cipherBytes))
                        using (CryptoStream cryptoStream = new CryptoStream(memoryStream,
                            des.CreateDecryptor(), CryptoStreamMode.Read))
                        using (StreamReader streamReader = new StreamReader(cryptoStream))
                        {
                            return streamReader.ReadToEnd();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"解密过程中发生错误: {ex.Message}");
            }
        }
    }
}