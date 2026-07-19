using Microsoft.Extensions.Configuration;
using ScreenShotService.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;

namespace ScreenShotService.Pages
{
    public class ProcessDetails
    {
        // public async Task<List<ProcessDeatil>> PrecessDetail()
        // {
        //     try {
        //         List<ProcessDeatil> processList = new List<ProcessDeatil>();
        //         //  var CurrentProcess = Process.GetCurrentProcess();
        //         //  processDetails.ProcessName= CurrentProcess.ProcessName;
        //         // processDetails.processStartTime = CurrentProcess.StartTime;
        //         //// = CurrentProcess.MachineName;
        //         //processDetails.processTotalTime = CurrentProcess.UserProcessorTime;

        //         var Processes = Process.GetProcesses();
        //         foreach (var process in Processes) {
        //             if (process.SessionId == 6 && process.BasePriority != 0)
        //             {
        //                 ProcessDeatil processDetails = new ProcessDeatil();
        //                 processDetails.ProcessName = process.ProcessName;
        //                 processDetails.processStartTime = process.StartTime;

        //                 processDetails.processTotalTime = process.UserProcessorTime;
        //                 processList.Add(processDetails);
        //             }
        //         }

        //         return processList;
        //     }catch(Exception ex)
        //     {
        //         throw;
        //     }
        //}
        private static ConcurrentDictionary<int, bool> _previousProcessIds = new ConcurrentDictionary<int, bool>();

        public static async Task GetProcessDetails(IConfiguration _configuration, ApiHelper _apihelper, string Token, int StaffId)
        {
            var processList = new List<ProcessDetail>();

            try
            {
                string UserName = Environment.UserName;
                var excludedProcesses = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                  {
                    "FileCoAuth", "hmsedge", "igfxEM", "ctfmon", "Lightshot", "LockApp", "devenv", "Cortana", "vsls-agent", "Ssms","ServiceHub.ThreadedWaitDialog","ServiceHub.IndexingService","iisexpresstray","ServiceHub.IdentityHost","ServiceHub.RoslynCodeAnalysisService","symsrvhost",
                   "VBCSCompiler","symsrvhost","msedgewebview2","SearchApp","RuntimeBroker","StartMenuExperienceHost","vncserverui","ServiceHub.Host.AnyCPU","ServiceHub.VSDetouredHost","WavesSvc64","SecurityHealthSystray",
                    "explorer","taskhostw","sihost","ServiceHub.DataWarehouseHost","ServiceHub.IntellicodeModelService","ServiceHub.Host.dotnet.x64"
                     };
                var currentProcesses = Process.GetProcesses()
                                              .GroupBy(p => p.ProcessName)
                                              .Select(g => g.First())
                                              .Where(p => p.SessionId != 0 && !excludedProcesses.Contains(p.ProcessName))
                                              .ToList();

                foreach (var process in currentProcesses)
                {


                    if (_previousProcessIds.TryAdd(process.Id, true))
                    {
                        var ProcessOwnerName = await GetProcessOwner(process.Id);
                        if (ProcessOwnerName == UserName)
                        {
                            var processDetails = new ProcessDetail
                            {
                                ProcessName = process.ProcessName,
                                Pid = process.Id,
                                StartTime = process.StartTime.ToString(),
                                TotalProcessorTime = process.TotalProcessorTime.ToString(),
                                StaffId = StaffId,
                                CreatedOn=DateTime.Now,
                                CreatedBy=StaffId,
                                
                            };

                            processList.Add(processDetails);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                throw;
            }
            if (processList.Count > 0)
            {
                var apiUrl = _configuration.GetSection("ApiUrl:ProcessDetailUrl").Value;
                await _apihelper.PublicCallApiAsyncPostAsync<ProcessDetail>(processList, apiUrl, Token);
            }
        }


        public static async Task<string> GetProcessOwner(int processId)
        {
            string query = "Select * From Win32_Process Where ProcessID = " + processId;
            ManagementObjectSearcher searcher = new ManagementObjectSearcher(query);
            ManagementObjectCollection processList = searcher.Get();

            foreach (ManagementObject obj in processList)
            {
                string[] argList = new string[] { string.Empty, string.Empty };
                int returnVal = Convert.ToInt32(obj.InvokeMethod("GetOwner", argList));
                if (returnVal == 0)
                {

                    return argList[0];
                }
            }

            return "NO User";
        }


    }
}
