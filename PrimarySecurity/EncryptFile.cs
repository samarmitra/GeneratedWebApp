using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Security.Cryptography;

namespace PrimarySecurity
{

    public class EncryptFile
    {
        private static Random randObj = new Random();
        byte[] Medsuites_ba_key = { 13, 25, 22, 21, 12, 125, 48, 11, 10, 107, 109, 104, 85, 50, 97, 69, 46, 57, 126, 124, 115, 108, 99, 113 };

        public void ProcessEncryptionFile(string rawFileName, string EncryptFileName, string stringKey)
        {
            try
            {
                byte[] Medsuites_ba_iv = Convert.FromBase64String(stringKey);
                this.EncryptData(rawFileName, EncryptFileName, Medsuites_ba_key, Medsuites_ba_iv);
            } //End Try
            catch (Exception ex)
            {

            } //End Try  throw (exp);
        }

        public string GenerateKey()
        {
            string stringKey = string.Empty;
            try
            {
                byte[] Medsuites_ba_iv = new byte[8];
                randObj.NextBytes(Medsuites_ba_iv);

                for (int i = 0; i < Medsuites_ba_iv.Length; i++)
                {
                    Medsuites_ba_iv[i] = (byte)randObj.Next(1, 127);
                }
                stringKey = Convert.ToBase64String(Medsuites_ba_iv);
            } //End Try
            catch (Exception ex)
            {

            } //End Try  throw (exp);
            return stringKey;
        }

        public void ProcessDecryptFile(string rawFileName, string DecryptFileName, ref string stringKey)
        {
            Random randObj = new Random();
            try
            {
                byte[] Medsuites_ba_iv = Convert.FromBase64String(stringKey);
                this.DecryptData(rawFileName, DecryptFileName, Medsuites_ba_key, Medsuites_ba_iv);
            } //End Try
            catch (Exception ex)
            {

            } //End Try  throw (exp);
        }

        private void DecryptData(String inName, String outName, byte[] tdesKey, byte[] tdesIV)
        {
            try
            {
                //Create the file streams to handle the input and output files.
                FileStream fin = new FileStream(inName, FileMode.Open, FileAccess.Read);
                FileStream fout = new FileStream(outName, FileMode.OpenOrCreate, FileAccess.Write);
                fout.SetLength(0);

                //Create variables to help with read and write.
                byte[] bin = new byte[100]; //This is intermediate storage for the encryption.
                long rdlen = 0;              //This is the total number of bytes written.
                long totlen = fin.Length;    //This is the total length of the input file.
                int len;                     //This is the number of bytes to be written at a time.

                TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider();
                CryptoStream encStream = new CryptoStream(fout, tdes.CreateDecryptor(tdesKey, tdesIV), CryptoStreamMode.Write);

                // Console.WriteLine("Encrypting...");

                //Read from the input file, then encrypt and write to the output file.
                while (rdlen < totlen)
                {
                    len = fin.Read(bin, 0, 100);
                    encStream.Write(bin, 0, len);
                    rdlen = rdlen + len;
                    // Console.WriteLine("{0} bytes processed", rdlen);
                }
                
                encStream.Close();
                fin.Close();
                fout.Close();
                // File.Delete(inName);
            } //End Try
            catch (Exception ex)
            {

            } //End Try  throw (exp);
        }

        private void EncryptData(String inName, String outName, byte[] tdesKey, byte[] tdesIV)
        {
            try
            {
                //Create the file streams to handle the input and output files.
                FileStream fin = new FileStream(inName, FileMode.Open, FileAccess.Read);

                // FileStream fout = new FileStream(outName, FileMode.OpenOrCreate, FileAccess.Write);
                FileStream fout = new FileStream(outName, FileMode.OpenOrCreate, FileAccess.Write);
                fout.SetLength(0);

                //Create variables to help with read and write.
                byte[] bin = new byte[100]; //This is intermediate storage for the encryption.
                long rdlen = 0;              //This is the total number of bytes written.
                long totlen = fin.Length;    //This is the total length of the input file.
                int len;                     //This is the number of bytes to be written at a time.

                TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider();
                // CryptoStream encStream = new CryptoStream(fout, tdes.CreateEncryptor(tdesKey, tdesIV), CryptoStreamMode.Write);
                CryptoStream encStream = new CryptoStream(fout, tdes.CreateEncryptor(tdesKey, tdesIV), CryptoStreamMode.Write);


                //Console.WriteLine("Encrypting...");

                //Read from the input file, then encrypt and write to the output file.
                while (rdlen < totlen)
                {
                    len = fin.Read(bin, 0, 100);
                    encStream.Write(bin, 0, len);
                    rdlen = rdlen + len;
                    // Console.WriteLine("{0} bytes processed", rdlen);
                }

                encStream.Close();

                fout.Close();
                fin.Close();
                File.Delete(inName);
                //File.Replace(outName, inName, "11");
                

            } //End Try
            catch (Exception ex)
            {

            } //End Try  throw (exp);

        }


        public byte[] DownloadEncryptFile(string EncryptionKey, string folderpath, ref string filename)
        {
            string sourcepath = folderpath + filename;
            string destinationpath = folderpath + filename.Replace("_enc", "");
            ProcessDecryptFile(sourcepath, destinationpath, ref EncryptionKey);
            
              filename = filename.Replace("_enc", "");

              byte[] Buffer= GetFileintoByte(destinationpath);
              return Buffer;
           
            
            

        }

        public void FileEncrypt(string EncryptionKey, string folderpath, ref string filename)
        {
            string Sourcepath = folderpath + filename;
            string Destinationpath = folderpath + filename.Split('.')[0] + "_enc." + filename.Split('.')[1];
            ProcessEncryptionFile(Sourcepath, Destinationpath, EncryptionKey);
            filename = filename.Split('.')[0] + "_enc." + filename.Split('.')[1];
            



        }
        /// <summary>
        /// This function acepts two parameter doEncrypt and
        /// EncryptionKey if both true then encrypt file
        /// </summary>
        /// <param name="EncryptionKey"></param>
        /// <param name="folderpath"></param>
        /// <param name="filename"></param>
        public void FileEncrypt(string EncryptionKey, string folderpath, ref string filename,bool doEncrypt)
        {
            string Sourcepath = folderpath + filename;
            string Destinationpath = folderpath + filename.Split('.')[0] + "_enc." + filename.Split('.')[1];
            if (doEncrypt == true & !string.IsNullOrEmpty(EncryptionKey))
            {
                ProcessEncryptionFile(Sourcepath, Destinationpath, EncryptionKey);
                filename = filename.Split('.')[0] + "_enc." + filename.Split('.')[1];
            }




        }
        /// <summary>
        /// Read the decrypted file into a buffer and delete the file
        /// </summary>
        /// <param name="filepath"></param>
        /// <returns></returns>
        private byte[] GetFileintoByte(string filepath)
        {
            FileStream fs = new FileStream(filepath, FileMode.Open);
            long FileSize = fs.Length;
            byte[] Buffer = new byte[(int)FileSize];
            fs.Read(Buffer, 0, (int)FileSize);
            fs.Close();
            File.Delete(filepath);
            return Buffer;
        }
    }
}

