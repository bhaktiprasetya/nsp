using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Hosting;
using System.Xml.Linq;

namespace NSP.Common.Upload
{
    public class UploadConfigs
    {
        private static List<UploadConfig> Configs;

        static UploadConfigs()
        {
            var XmlPath = HostingEnvironment.MapPath("~/Configurations/Upload.xml");
            //XDocument xdoc = XDocument.Load(XmlPath);
            XElement xelement = XElement.Load(XmlPath);
            Configs = xelement.Elements("UploadConfig")
                .Select(lv1 => new UploadConfig
                {
                    Name = lv1.Element("Name").Value,
                    StartRow = Int32.Parse(lv1.Element("StartRow").Value),
                    SheetNumber = Int32.Parse(lv1.Element("SheetNumber").Value),
                    TableName = lv1.Element("TableName").Value,
                    UploadType = lv1.Element("UploadType").Value,
                    Columns = lv1.Element("Columns").Elements("Column")
                    .Select(column => new Column
                    {
                        Name = column.Element("Name").Value,
                        Position = Int32.Parse(column.Element("Position").Value)
                    }).ToList()
                }).ToList();
        }

        public static UploadConfig GetUploadConfig(string name)
        {
            return Configs.Find(config => config.Name == name);
        }

        public static List<UploadConfig> GetAllUploadConfig()
        {
            return Configs;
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

        public static UploadConfig getUploadConfig(string path)
        {
            UploadConfig Config = new UploadConfig();
            var XmlPath = HostingEnvironment.MapPath("~/Configurations/Upload/" + path);
            //XDocument xdoc = XDocument.Load(XmlPath);
            XElement ConfigElement = XElement.Load(XmlPath);
            //XElement ConfigElement = xelement.Element("UploadConfig");
            Config = new UploadConfig
            {
                Name = ConfigElement.Element("Name").Value,
                StartRow = Int32.Parse(ConfigElement.Element("StartRow").Value),
                SheetNumber = Int32.Parse(ConfigElement.Element("SheetNumber").Value),
                TableName = ConfigElement.Element("TableName").Value,
                UploadType = ConfigElement.Element("UploadType").Value,
                Columns = ConfigElement.Element("Columns").Elements("Column")
                    .Select(column => new Column
                    {
                        Name = column.Element("Name").Value,
                        Position = Int32.Parse(column.Element("Position").Value)
                    }).ToList()
            };

            return Config;
        }
    }

    public class Column
    {
        public string Name { get; set; }
        public int Position { get; set; }
    }
}