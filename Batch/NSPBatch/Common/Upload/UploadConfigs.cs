using Common.STD.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace NSPBatch.Common.Upload
{
    public class UploadConfigs
    {
        private static List<UploadConfig> Configs;

        /* static UploadConfigs()
         {
             var xmlPath = CSTDStringUtil.GetApplicationResourcesPath + @"Upload\Upload.xml";
             //XDocument xdoc = XDocument.Load(XmlPath);
             XElement xelement = XElement.Load(xmlPath);
             Configs = xelement.Elements("UploadConfig")
                 .Select(lv1 => new UploadConfig
                 {
                     Name = lv1.Element("Name").Value,
                     StartRow = Int32.Parse(lv1.Element("StartRow").Value),
                     SheetNumber = Int32.Parse(lv1.Element("SheetNumber").Value),
                     TableName = lv1.Element("TableName").Value,
                     UploadType = lv1.Element("UploadType").Value,
                     Columns = lv1.Element("Columns").Elements("Column")
                     .Select(column => new Column {
                         Name = column.Element("Name").Value,
                         Position = Int32.Parse(column.Element("Position").Value)
                     }).ToList()
                 }).ToList();

         }*/

        public static UploadConfig GetUploadConfig(string name)
        {
            return Configs.Find(config => config.Name == name);
        }

        public static List<UploadConfig> GetAllUploadConfig()
        {
            return Configs;
        }

        public static UploadConfigH GetDbUploadConfig(string uploadId)
        {
            UploadConfigH uploadConfigH = CSTDMapper.Instance().QueryForObject<UploadConfigH>("UPLOAD_CONFIG.GetUploadConfigH", uploadId);
            IList<UploadConfigD> uploadConfigD = CSTDMapper.Instance().QueryForList<UploadConfigD>("UPLOAD_CONFIG.GetUploadConfigD", uploadId);
            uploadConfigH.ConfigDetail = uploadConfigD;

            return uploadConfigH;
        }


    }


    public class UploadConfig
    {
        public string Name { get; set; }
        public int StartRow { get; set; }

        public int SheetNumber { get; set; }
        public string UploadType { get; set; }
        public string TableName { get; set; }

        public List<Column> Columns { get; set; }

        public static UploadConfig GetUploadConfig(string configName)
        {
            var xmlPath = CSTDStringUtil.GetApplicationResourcesPath + @"Upload\" + configName + ".xml";
            XElement configElement = XElement.Load(xmlPath);
            UploadConfig config = new UploadConfig
            {
                Name = configElement.Element("Name").Value,
                StartRow = Int32.Parse(configElement.Element("StartRow").Value),
                SheetNumber = Int32.Parse(configElement.Element("SheetNumber").Value),
                TableName = configElement.Element("TableName").Value,
                UploadType = configElement.Element("UploadType").Value,
                Columns = configElement.Element("Columns").Elements("Column")
                    .Select(column => new Column
                    {
                        Name = column.Element("Name").Value,
                        Position = Int32.Parse(column.Element("Position").Value)
                    }).ToList()
            };

            return config;
        }


    }

    public class Column
    {
        public string Name { get; set; }
        public int Position { get; set; }
    }

    public class UploadConfigH
    {
        public string UploadId { get; set; }
        public string TableNm { get; set; }
        public string SheetNm { get; set; }
        public int StartRow { get; set; }
        public string UploadType { get; set; }
        public string MsgIdMandatory { get; set; }
        public string MsgIdLength { get; set; }
        public string MsgIdDateFormat { get; set; }
        public string MsgIdNumFormat { get; set; }
        public string MsgTextMandatory { get; set; }
        public string MsgTextLength { get; set; }
        public string MsgTextDateFormat { get; set; }
        public string MsgTextNumFormat { get; set; }
        public IList<UploadConfigD> ConfigDetail { get; set; }
    }

    public class UploadConfigD
    {
        public string UploadId { get; set; }
        public string ColumnNm { get; set; }
        public string ColumnDesc { get; set; }
        public int ColumnNo { get; set; }
        public string DataType { get; set; }
        public string DataMandatory { get; set; }
        public int DataLength { get; set; }
        public string DataFormat { get; set; }

    }
}