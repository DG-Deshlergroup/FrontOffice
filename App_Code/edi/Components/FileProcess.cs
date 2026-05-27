using System;
using System.IO;

namespace FrontOffice.Edi.Components
{
	/// <summary>
	/// Summary description for FileProcess.
	/// </summary>
	public class FileProcess
	{
		const int SizeBuff = 1024;

		public FileProcess()
		{
			//
			// TODO: Add constructor logic here
			//
		}

		public static bool Append(string fromFilePath, string toFilePath)
		{
			
			bool status = true;
			if(File.Exists(fromFilePath))
			{
				try
				{
					Stream inputStream = File.OpenRead(fromFilePath);
					if(File.Exists(toFilePath))
					{
						Stream outputStream = File.Open(toFilePath, FileMode.Append);
						byte[] buffer = new Byte[SizeBuff];
						int bytesRead;
						while ( (bytesRead = inputStream.Read(buffer,0,SizeBuff)) > 0 )
						{
							outputStream.Write(buffer,0,bytesRead);
						}
						outputStream.Close();
					}
					else
						status = false;
					inputStream.Close();
				}
				catch
				{
					status = false;
				}
			}
			else
				status = false;

			return status;
		}
	}
}
