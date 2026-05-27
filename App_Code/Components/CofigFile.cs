using System;
using System.Xml;

namespace FrontOffice.Components
{
	/// <summary>
	/// Summary description for CofigFile.
	/// </summary>
	public class ConfigFile
	{
		string _path;
		XmlDocument oDoc;
		
		public ConfigFile(string ConfigFile)
		{
			_path = ConfigFile;
			oDoc  = new XmlDocument();
			oDoc.Load(_path);
		}

		public void AddConfigSection(string SectionName, string HandlerClass)
		{
			XmlNode rootNode = oDoc.GetElementsByTagName("configuration").Item(0);
			XmlNode oNode    = oDoc.DocumentElement["configSections"];

			if(oNode == null)
			{
				oNode = oDoc.CreateElement("configSections");
				if(rootNode.ChildNodes.Count > 0)
				{
					XmlNode oFirstChild = rootNode.FirstChild;
					rootNode.InsertBefore(oNode, oFirstChild);
				}
				else
					rootNode.AppendChild(oNode);
			}
			
			XmlNode oSubNode = oDoc.CreateElement("section");
			oSubNode.Attributes.Append(oDoc.CreateAttribute("name")).Value = SectionName;
			oSubNode.Attributes.Append(oDoc.CreateAttribute("type")).Value = HandlerClass;
								
			oNode.AppendChild(oSubNode);

			oNode = oDoc.DocumentElement[SectionName];
			if(oNode == null)
			{
				oNode = oDoc.CreateElement(SectionName);
				rootNode.AppendChild(oNode);
			}
		
			oDoc.Save(_path);
		}

		public bool ConfigSectionExists(string SectionName)
		{
			if(oDoc.DocumentElement[SectionName] != null)
				return true;
			return false;
		}	

		public void SetConfigAttribute(string SectionName, string AttributeName, string val)
		{
			XmlNode oNode      = oDoc.DocumentElement[SectionName];
			XmlAttribute oAttr = oNode.Attributes[AttributeName];
			if(oAttr == null)
			{
				oAttr = oDoc.CreateAttribute(AttributeName);
				oNode.Attributes.Append(oAttr);
			}
			oAttr.Value = val;
			oDoc.Save(_path);
		}

		public void SetAppSetting(string SettingName, string val)
		{
			XmlNode oSettingNode = GetAppSettingNode(SettingName, true);
			oSettingNode.Attributes["value"].Value = val;
			oDoc.Save(_path);
		}

		private XmlNode AddAppSetting(string SettingName)
		{
			XmlNode oNode = oDoc.DocumentElement["appSettings"];

			XmlAttribute oKey = oDoc.CreateAttribute("key");
			oKey.Value = SettingName;

			XmlAttribute oValue = oDoc.CreateAttribute("value");
			oValue.Value = "";

			XmlNode oChild = oDoc.CreateElement("add");
			oChild.Attributes.Append(oKey);
			oChild.Attributes.Append(oValue);

			oNode.AppendChild(oChild);
			return oChild;
		}

		private XmlNode GetAppSettingNode(string SettingName, bool CreateIfNotFound)
		{
            if (oDoc.DocumentElement["appSettings"] != null)
            {
                foreach (XmlNode oChild in oDoc.DocumentElement["appSettings"].ChildNodes)
                {
                    if (oChild.Attributes != null && oChild.Attributes["key"].Value == SettingName)
                        return oChild;
                }
            }																									 
			if (CreateIfNotFound)
				return AddAppSetting(SettingName);
			return null;
		}

		public string GetAppSetting(string SettingName)
		{
			XmlNode oSettingNode = GetAppSettingNode(SettingName, false);
			if(oSettingNode == null)
				return "";
			else
				return oSettingNode.Attributes["value"].Value;
		}

		public string GetConfigAttribute(string SectionName, string AttributeName)
		{																																																						
			XmlNode oNode	   = oDoc.DocumentElement[SectionName];
			XmlAttribute oAttr = oNode.Attributes[AttributeName];
			if(oAttr == null)
			{
				oAttr = oDoc.CreateAttribute(AttributeName);
				oNode.Attributes.Append(oAttr);
				oDoc.Save(_path);
			}
			return oAttr.Value;
		}
	}
}
