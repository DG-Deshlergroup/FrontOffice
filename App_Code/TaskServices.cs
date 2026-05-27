using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Win32.TaskScheduler;

/// <summary>
/// Summary description for TaskServices
/// </summary>
public class TaskServices
{
    public TaskServices()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public TaskCollection GetAllScheduledTasks()
    {
        TaskCollection objTaskCollection;
        using (TaskService ts = new TaskService())
        {
            //Gets List Of Tasks in a folder. For Root Folder use backslash
            TaskFolder taskFolder = ts.GetFolder(@"\");
            objTaskCollection = taskFolder.Tasks;
        }
        return objTaskCollection;
    }
}
