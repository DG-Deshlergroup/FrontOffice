using System;
using System.Data;
using System.Collections;
using System.IO;
using System.Xml;

namespace FrontOffice.Edi.Components
{
	/// <summary>
	/// Summary description for XmlAddTables.
	/// </summary>
	
    public class XmlAddTables
	{
		private static ArrayList tnodes;

		public XmlAddTables()
		{

		}

//------------------------------------------------------------------------------------------------
		
        public static void GroupXml(string path)
		{
			ArrayList groups = GetGroups(path);
			
            if(groups != null && groups.Count > 0)
			{
				ArrayList groupNames = new ArrayList();
				for(int i=0; i < groups.Count; i++)
					groupNames.Add("");
				
				XmlDataDocument xdd = new XmlDataDocument();
				xdd.Load(path);
				xdd.DataSet.EnforceConstraints = false;
				
				for(int i=0; i < xdd.ChildNodes.Count; i++)
					DataDocumentXml(xdd, xdd.ChildNodes[i], groups, groupNames);
							
				xdd.Save(path);
			}
		}
		
        
        
        private static void DataDocumentXml(XmlDataDocument xdd, XmlNode node, ArrayList groups, ArrayList groupNames)
		{
			int groupIndex    = GetGroupIndex(groups, node.Name);
			if(groupIndex >= 0)
				GroupNodes(xdd, node, groupIndex, groups, groupNames);
			
			if(node.HasChildNodes)
			{
				for(int i=0; i < node.ChildNodes.Count; i++)
					DataDocumentXml(xdd, node.ChildNodes[i], groups, groupNames);
			}
		}


//-------------------------------------------------------------------------------------------------

		private static int GetGroupIndex(ArrayList groups, string name)
		{
			for(int i = 0; i < groups.Count; i++)
			{
				ArrayList group = ((ArrayList) groups[i]);
				int index = group.IndexOf(name);
				if(index >= 0)
					return i;
			}
			return -1;
		}


		private static void GroupNodes(XmlDataDocument xdd, XmlNode node, int groupIndex, ArrayList groups, ArrayList groupNames)
		{
			ArrayList group = (ArrayList) groups[groupIndex];

			ArrayList childNodes = new ArrayList();
			childNodes.Add(node);
					
			BuildChildNodes(childNodes, node, group);
				
			string name = GetGroupName(groupIndex, node.ParentNode.Name, groupNames);
			XmlNode n = xdd.CreateNode(XmlNodeType.Element, name, string.Empty);
			
            node.ParentNode.InsertBefore(n, node);          // insert 'n' before 'node'
			foreach(XmlNode n1 in childNodes)
				n.AppendChild(n1);           // adds the specified node to the end of the list of child nodes 
		}


		private static void BuildChildNodes(ArrayList nodes, XmlNode node, ArrayList group)
		{
			int index = group.IndexOf(node.Name);
			if(index < group.Count - 1)		
			{
				XmlNode nextNode = node.NextSibling;
				if(nextNode != null)
				{
					int nextIndex = group.IndexOf(nextNode.Name);
					if(nextIndex >= 0 && nextIndex > index)
					{
						nodes.Add(nextNode);
						BuildChildNodes(nodes, nextNode, group);
					}
				}
			}
		}


		private static string GetGroupName(int groupIndex, string parentName, ArrayList groupNames)
		{	
			string groupName = (string) groupNames[groupIndex];
			if(groupName.Length == 0)
			{
				int count = 1;
				while(groupNames.IndexOf(string.Format("{0}_{1}", parentName, count)) >= 0)
					count++;
				groupName = string.Format("{0}_{1}", parentName, count);
				groupNames[groupIndex] = groupName;
			}
			return groupName;
		}

//----------------------------------------------------------------------------
		
        public static ArrayList GetGroups(string path)
		{
			if(!File.Exists(path))
				return null;
			
			tnodes = new ArrayList();
			GetAddTables(path);

			XmlDataDocument xdd = new XmlDataDocument();
			xdd.Load(path);
			
			for(int i=0; i < xdd.ChildNodes.Count; i++)
				ReadXmlDataDocument(xdd.ChildNodes[i]);
				
			return GetGroupsArray();
		}


		private static void GetAddTables(string path)
		{
			DataSet ds = new DataSet();
			ds.ReadXml(path);               // reads the XML schema & data into the dataset
                        
			foreach(DataTable dt in ds.Tables)
			{
				string tname = dt.TableName;
				if(dt.Columns.Count == 2 && tname + "_Text" == dt.Columns[0].ColumnName)
					tnodes.Add(new AddTable(tname));
			}
		}


		private static void ReadXmlDataDocument(XmlNode node)
		{
			if(IsAddTable(node.Name))
				AddCases(node);	
			
			if(node.HasChildNodes)
			{
				for(int i=0; i < node.ChildNodes.Count; i++)
					ReadXmlDataDocument(node.ChildNodes[i]);
			}
		}
		private static void AddCases(XmlNode node)
		{
			string prev    = null;
			string next    = null;
				
			if(node.PreviousSibling != null                // gets the node immediately preceding this node
				&& IsAddTable(node.PreviousSibling.Name))
				prev = node.PreviousSibling.Name;
								
			if(node.NextSibling != null                    // gets the node immediately following this node
				&& IsAddTable(node.NextSibling.Name))
				next = node.NextSibling.Name;
				
			GetAddTable(node.Name).AddCase(prev, next);	
		}
		private static bool IsAddTable(string name)
		{
			foreach(AddTable tbl in tnodes)
			{
				if(tbl.Nname == name)
					return true;
			}
			return false;
		}
		private static AddTable GetAddTable(string name)
		{
			foreach(AddTable tbl in tnodes)
			{
				if(tbl.Nname == name)
					return tbl;
			}
			return null;
		}
		private static ArrayList GetGroupsArray()
		{
			ArrayList groups = new ArrayList();
			foreach(AddTable tbl in tnodes)
			{
				if(groups.Count == 0)
					AddNewGroup(groups, tbl);
				else
				{
					if(tbl.PrevNodes.Count == 0 && tbl.NextNodes.Count == 0)
					{
						if(tbl.CountSame > 0)
							AddNewGroup(groups, tbl);
					}
					else
					{
						ArrayList group = GetGroup(groups, tbl);
						if(group != null)
							group.Add(tbl);
						else
							AddNewGroup(groups, tbl);
					}
				}
			}
			for(int i = 0; i < groups.Count; i++)
			{
				ArrayList group = (ArrayList) groups[i];
				for(int j = 0; j < group.Count; j++)
					group[j] = ((AddTable) group[j]).Nname;
			}
			return groups;										
		}

		private static void AddNewGroup(ArrayList groups, AddTable tbl)
		{
			ArrayList temp = new ArrayList();
			temp.Add(tbl);
			groups.Add(temp);
		}

		private static ArrayList GetGroup(ArrayList groups, AddTable tbl)
		{
			foreach(ArrayList group in groups)
			{
				foreach(AddTable addTbl in group)
				{
					foreach(string key in addTbl.PrevNodes.Keys)
					{
						if(key == tbl.Nname)
							return group;
					}
					foreach(string key in addTbl.NextNodes.Keys)
					{
						if(key == tbl.Nname)
							return group;
					}
				}
			}
			return null;
		}
	}


	public class AddTable
	{
		private string _nname;
		private Hashtable _prevNodes = new Hashtable();
		private Hashtable _nextNodes = new Hashtable();	
		private int _countNone  = 0;
		private int _countSame  = 0;

		public string Nname
		{
			get
			{
				return _nname;
			}
			set 
			{
				_nname = value;
			}
		}

		public int CountNone
		{
			get
			{
				return _countNone;
			}
			set 
			{
				_countNone = value;
			}
		}

		public int CountSame
		{
			get
			{
				return _countSame;
			}
			set 
			{
				_countSame = value;
			}
		}

		public Hashtable PrevNodes
		{
			get
			{
				return _prevNodes;
			}
		}

		public Hashtable NextNodes
		{
			get
			{
				return _nextNodes;
			}
		}

		public AddTable(string nname)
		{
			_nname = nname;
		}

		public void AddCase(string prev, string next)
		{
			if(prev == null && next == null)
				_countNone++;
			else
			{
				if(prev != null && prev != _nname)
					UpdateHashTable(_prevNodes, prev);
				
				if(next != null)
				{
					if(next == _nname)
						_countSame++;
					else
						UpdateHashTable(_nextNodes, next);
				}
			}
		}

		protected void UpdateHashTable(Hashtable hash, string node)
		{
			if(hash.Contains(node))
			{
				hash[node] = (int) hash[node] + 1;
			}
			else
			{
				hash.Add(node, 1);
			}
		}
	}
}
