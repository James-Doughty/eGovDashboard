using Microsoft.Extensions.Options;
using Model.Iotp_Processor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjectLayer.IotpProcessor
{
    public class File : IFile
    {
        private IOptions<Model.Iotp_Processor.Configuration.PathSettings> pathSettings;
        private BusinessObjectLayer.Security.IEncryption encryption;
        public File(BusinessObjectLayer.Security.IEncryption encryption,
            IOptions<Model.Iotp_Processor.Configuration.PathSettings> pathSettings)
        {
            this.pathSettings = pathSettings;
            this.encryption = encryption;
        }

        public void checkDupTransaction_File(string IotpTransId)
        {
            if (System.IO.File.Exists(pathSettings.Value?.SQLQueue?.Path + IotpTransId + ".*"))
            {
                throw new IOTPException(ErrorCode.STO_DUP_TRANS_ID);
            }
            if (pathSettings.Value?.SQLQueue?.RemoteSQLQueue != null)
            {
                foreach (var path in pathSettings.Value.SQLQueue.RemoteSQLQueue)
                {
                    if (System.IO.File.Exists(path + IotpTransId + ".*"))
                    {
                        throw new IOTPException(ErrorCode.STO_DUP_TRANS_ID);
                    }
                }
            }
        }

        public bool storeTransaction_Queue(string IOTPTransId, string strEnc)
        {
            bool blnSuccess = false;
            int tries = 0;

            while (tries < 10 & blnSuccess == false)
            {
                try
                {
                    string NewFileName;
                    NewFileName = GenerateFileName(this.pathSettings.Value.SQLQueue.Path, IOTPTransId);

                    var fileOpen = new FileStream(this.pathSettings.Value.SQLQueue.Path + NewFileName, FileMode.Create, FileAccess.Write);

                    if (fileOpen.CanWrite)
                    {
                        var fileEncXMLPayLoad = new StreamWriter(fileOpen);
                        fileEncXMLPayLoad.Write(encryption.Encrypt(strEnc));
                        fileEncXMLPayLoad.Flush();
                        fileEncXMLPayLoad.Close();

                        blnSuccess = true;
                    }

                    fileOpen.Close();
                }
                catch
                {
                    tries = tries + 1;
                }
            }

            return blnSuccess;
        }

        public bool storeTransaction_FileIn(string strEnc)
        {
            bool blnSuccess = false;
            int tries = 0;

            while (tries < 10 & blnSuccess == false)
            {
                try
                {
                    string IOTPTransId = Guid.NewGuid().ToString();

                    string NewFileName;
                    NewFileName = GenerateFileName(this.pathSettings.Value.FileIn, IOTPTransId);

                    var fileOpen = new FileStream(this.pathSettings.Value.FileIn + NewFileName, FileMode.Create, FileAccess.Write);

                    if (fileOpen.CanWrite)
                    {
                        var fileEncXMLPayLoad = new StreamWriter(fileOpen);
                        fileEncXMLPayLoad.Write(encryption.Encrypt(strEnc));
                        fileEncXMLPayLoad.Flush();
                        fileEncXMLPayLoad.Close();

                        blnSuccess = true;
                    }

                    fileOpen.Close();
                }
                catch
                {
                    tries = tries + 1;
                }
            }

            return blnSuccess;
        }

        public bool storeTransaction_FileOut(string strEnc, string? IOTPTransId)
        {
            bool blnSuccess = false;
            int tries = 0;

            while (tries < 10 & blnSuccess == false)
            {
                try
                {
                    if (IOTPTransId == null)
                    {
                        IOTPTransId = Guid.NewGuid().ToString();
                    }

                    string NewFileName;
                    NewFileName = GenerateFileName(this.pathSettings.Value.FileOut, IOTPTransId);

                    var fileOpen = new FileStream(this.pathSettings.Value.FileOut + NewFileName, FileMode.Create, FileAccess.Write);

                    if (fileOpen.CanWrite)
                    {
                        var fileEncXMLPayLoad = new StreamWriter(fileOpen);
                        fileEncXMLPayLoad.Write(encryption.Encrypt(strEnc));
                        fileEncXMLPayLoad.Flush();
                        fileEncXMLPayLoad.Close();

                        blnSuccess = true;
                    }

                    fileOpen.Close();
                }
                catch
                {
                    tries = tries + 1;
                }
            }

            return blnSuccess;
        }

        private string GenerateFileName(string? directory, string? fileName)
        {
            var _fileName = fileName;
            if (_fileName == null)
            {
                _fileName = Guid.NewGuid().ToString();
            }

            if (directory != null)
            {
                var retry = 0;
                foreach (var files in Directory.GetFiles(directory, fileName + "*"))
                {
                    retry += 1;
                }

                if (retry > 0)
                {
                    _fileName += "." + retry + ".xml";
                }
            }
            return GetSafeFilename(_fileName);
        }

        private string GetSafeFilename(string fileName)
        {
            return String.Join("_", fileName.Split(Path.GetInvalidFileNameChars()));
        }


    }
}
